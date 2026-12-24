namespace App.Models
{
    public interface IRepositorio
    {
        /// <summary>Os modelos da lista, por nome, até Limites.MaximoDeModelos.</summary>
        IReadOnlyList<Aparelho> Modelos();
        /// <summary>Um modelo, pelo id.</summary>
        Aparelho? ObterModelo(string id);
        /// <summary>Quantos modelos a lista tem, contados até Limites.MaximoDeModelos.</summary>
        int QuantosModelos();
        /// <returns>false se já existe modelo com esse nome.</returns>
        bool IncluirModelo(Aparelho modelo);
        IReadOnlyList<ClienteDoCadastro> BuscarClientes(string trecho);
        ClienteDoCadastro? ObterCliente(string id);
        /// <summary>Guardar de novo o mesmo id não cria outra avaliação.</summary>
        void Guardar(Avaliacao avaliacao);
        Avaliacao? Obter(string id);
        IReadOnlyList<Avaliacao> Ultimas(int quantas);
    }

    public record ClienteDoCadastro(string Id, string Nome, string? Codigo = null);

    /// <summary>
    /// Modo de exemplo: tudo na memória, some quando o app reinicia. Não toca no banco.
    /// </summary>
    public class RepositorioEmMemoria : IRepositorio
    {
        private readonly object _trava = new();

        private readonly List<Aparelho> _modelos = new[]
        {
            ("iPhone 13 128 GB", 2100m),
            ("Galaxy S22 128 GB", 1400m),
            ("Galaxy A54 128 GB", 900m),
            ("Redmi Note 12 128 GB", 600m),
        }.Select(m => new Aparelho(Identificador.De("modelo", m.Item1.ToLowerInvariant()), m.Item1, m.Item2)).ToList();

        private readonly List<ClienteDoCadastro> _clientes = new[] { "Ana Exemplo", "Bruno Exemplo", "Carla Exemplo", "Cliente de Teste" }
            .Select(n => new ClienteDoCadastro(Identificador.De("cliente", n), n)).ToList();

        private readonly List<Avaliacao> _avaliacoes = new();

        public IReadOnlyList<Aparelho> Modelos()
        {
            lock (_trava) return _modelos.OrderBy(m => m.Nome).Take(Limites.MaximoDeModelos).ToList();
        }

        public Aparelho? ObterModelo(string id)
        {
            lock (_trava) return _modelos.FirstOrDefault(m => m.Id == id);
        }

        public int QuantosModelos()
        {
            lock (_trava) return Math.Min(_modelos.Count, Limites.MaximoDeModelos);
        }

        public bool IncluirModelo(Aparelho modelo)
        {
            lock (_trava)
            {
                if (_modelos.Any(m => m.Id == modelo.Id)) return false;
                _modelos.Add(modelo);
                return true;
            }
        }

        public IReadOnlyList<ClienteDoCadastro> BuscarClientes(string trecho) =>
            _clientes.Where(c => c.Nome.Contains(trecho, StringComparison.OrdinalIgnoreCase)).Take(Limites.MaximoDeClientes).ToList();

        public ClienteDoCadastro? ObterCliente(string id) => _clientes.FirstOrDefault(c => c.Id == id);

        public void Guardar(Avaliacao avaliacao)
        {
            lock (_trava)
            {
                if (_avaliacoes.All(a => a.Id != avaliacao.Id)) _avaliacoes.Add(avaliacao);
            }
        }

        public Avaliacao? Obter(string id)
        {
            lock (_trava) return _avaliacoes.FirstOrDefault(a => a.Id == id);
        }

        public IReadOnlyList<Avaliacao> Ultimas(int quantas)
        {
            lock (_trava) return _avaliacoes.OrderByDescending(a => a.Data).Take(quantas).ToList();
        }
    }
}
