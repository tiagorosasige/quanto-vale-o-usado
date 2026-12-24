using App.Models;
using Microsoft.AspNetCore.Antiforgery;
using Microsoft.AspNetCore.Mvc;

namespace App.Controllers
{
    public class AvaliacaoController : Controller
    {
        private readonly ModoDoApp _modo;
        private readonly IRepositorio _dados;
        private readonly IAntiforgery _antifalsificacao;

        public AvaliacaoController(ModoDoApp modo, IRepositorio dados, IAntiforgery antifalsificacao)
        {
            _modo = modo;
            _dados = dados;
            _antifalsificacao = antifalsificacao;
        }

        [HttpGet("/")]
        public IActionResult Index(string? salva, string? modelo, string? aviso)
        {
            // O que vem do endereço só vale no formato de id do app.
            var atual = Identificador.Valido(salva) ? _dados.Obter(salva!) : null;
            if (!Identificador.Valido(modelo)) modelo = null;
            var mensagem = atual != null ? "Avaliação guardada."
                : aviso == "incluido" ? "Modelo incluído."
                : aviso == "repetido" ? "Já existe um modelo com esse nome."
                : aviso == "cheio" ? $"A lista já tem {Limites.MaximoDeModelos} modelos, que é o máximo."
                : null;

            return View(new AvaliacaoPagina(
                _modo.DadosDeExemplo, _dados.Modelos(), atual?.ModeloId ?? modelo, atual, _dados.Ultimas(5), mensagem));
        }

        // A tela pede a conta a cada toque. Não grava nada.
        [HttpGet("/conta")]
        public IActionResult CalcularConta(string aparelho, List<string> defeitos)
        {
            if (!Identificador.Valido(aparelho) || defeitos.Count > Defeito.Todos.Count) return BadRequest();

            // Só o modelo escolhido é lido no banco.
            var escolhido = _dados.ObterModelo(aparelho);
            if (escolhido == null) return BadRequest();

            var conta = Conta.Calcular(escolhido, Defeito.Marcados(defeitos));

            return Json(new
            {
                partida = Dinheiro.Formatar(conta.Partida),
                descontos = Defeito.Todos.ToDictionary(
                    d => d.Id, d => "− " + Dinheiro.Formatar(d.Desconto(escolhido.ValorBase))),
                limite = conta.Limite > 0 ? "+ " + Dinheiro.Formatar(conta.Limite) : null,
                arredondamento = conta.Arredondamento > 0 ? "− " + Dinheiro.Formatar(conta.Arredondamento) : null,
                total = Dinheiro.Formatar(conta.Total),
            });
        }

        [HttpGet("/clientes")]
        public IActionResult Clientes(string? q)
        {
            q = q?.Trim();
            if (q == null || q.Length < 2) return Json(Array.Empty<object>());
            if (q.Length > Limites.MaximoDaBusca) q = q[..Limites.MaximoDaBusca].Trim();

            var achados = _dados.BuscarClientes(q);
            // Nomes iguais precisam aparecer diferentes na lista
            var repetidos = achados.GroupBy(c => c.Nome).Where(g => g.Count() > 1).Select(g => g.Key).ToHashSet();

            return Json(achados.Select(c => new
            {
                id = c.Id,
                nome = repetidos.Contains(c.Nome)
                    ? $"{c.Nome} ({(string.IsNullOrEmpty(c.Codigo) ? c.Id[^4..] : c.Codigo)})"
                    : c.Nome,
            }));
        }

        [HttpPost("/")]
        public async Task<IActionResult> Guardar(string aparelho, List<string> defeitos, string clienteId, string chave)
        {
            if (!await PedidoValido()) return BadRequest();

            // Tudo o que a tela manda é id no mesmo formato; os defeitos são no máximo os da lista.
            if (!Identificador.Valido(aparelho) || !Identificador.Valido(clienteId) || !Identificador.Valido(chave)
                || defeitos.Count > Defeito.Todos.Count)
                return BadRequest();

            var modelo = _dados.ObterModelo(aparelho);
            var cliente = _dados.ObterCliente(clienteId);
            if (modelo == null || cliente == null) return BadRequest();

            var marcados = Defeito.Marcados(defeitos);
            var ids = marcados.Select(d => d.Id).ToList();

            // Mesma tela e mesmo conteúdo: mesmo id, então o clique repetido conta uma vez só.
            var id = Identificador.De(chave, cliente.Id, modelo.Id, string.Join(",", ids));

            // Nome do cliente e valor saem do servidor, não da tela.
            _dados.Guardar(new Avaliacao(
                id, chave, DateTime.UtcNow, cliente.Id, cliente.Nome, modelo.Id, modelo.Nome, modelo.ValorBase,
                ids, marcados.Select(d => d.Nome).ToList(), Conta.Calcular(modelo, marcados).Total));

            // Volta com a avaliação na tela, para poder imprimir.
            return RedirectToAction(nameof(Index), new { salva = id });
        }

        [HttpPost("/modelos")]
        public async Task<IActionResult> IncluirModelo(string? nome, int valor)
        {
            if (!await PedidoValido()) return BadRequest();

            nome = string.Join(' ', (nome ?? "").Split(' ', StringSplitOptions.RemoveEmptyEntries));
            if (nome.Length == 0 || nome.Length > 80 || valor < 10 || valor > 100_000) return BadRequest();

            var id = Identificador.De("modelo", nome.ToLowerInvariant());
            if (_dados.QuantosModelos() >= Limites.MaximoDeModelos)
                return RedirectToAction(nameof(Index), new { aviso = "cheio" });

            var incluiu = _dados.IncluirModelo(new Aparelho(id, nome, valor));

            return RedirectToAction(nameof(Index), new { modelo = id, aviso = incluiu ? "incluido" : "repetido" });
        }

        // O modo de exemplo não usa cookie (a prévia do VS Code não manda). Fora dele, o token é exigido.
        private async Task<bool> PedidoValido() =>
            _modo.DadosDeExemplo || await _antifalsificacao.IsRequestValidAsync(HttpContext);

        [Route("/erro")]
        public IActionResult Erro() => Content("Algo deu errado. Volte ao início e tente de novo.", "text/plain; charset=utf-8");
    }
}
