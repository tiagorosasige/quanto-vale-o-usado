using System.Globalization;
using System.Security.Cryptography;
using System.Text;

namespace App.Models
{
    public record Aparelho(string Id, string Nome, decimal ValorBase);

    public record Defeito(string Id, string Nome, int Percentual)
    {
        public decimal Desconto(decimal valorBase) => valorBase * Percentual / 100m;

        public static readonly IReadOnlyList<Defeito> Todos = new List<Defeito>
        {
            new("tela", "Tela trincada", 30),
            new("tampa", "Vidro traseiro quebrado", 12),
            new("camera", "Câmera com defeito", 15),
            new("botoes", "Botões laterais", 6),
            new("conector", "Conector de carga", 8),
            new("bateria", "Bateria ruim", 10),
        };

        public static List<Defeito> Marcados(IEnumerable<string> ids) =>
            Todos.Where(d => ids.Contains(d.Id)).ToList();
    }

    /// <summary>
    /// Partida - descontos + devolvido pelo limite - arredondamento = total.
    /// </summary>
    public record Conta(decimal Partida, decimal Limite, decimal Arredondamento, decimal Total)
    {
        public const int PercentualMaximo = 80;

        public static Conta Calcular(Aparelho aparelho, IEnumerable<Defeito> defeitos)
        {
            var soma = defeitos.Sum(d => d.Desconto(aparelho.ValorBase));
            var abatido = Math.Min(soma, aparelho.ValorBase * PercentualMaximo / 100m);
            var exato = aparelho.ValorBase - abatido;
            var total = Math.Floor(exato / 10m) * 10m; // para baixo, de 10 em 10 reais
            return new Conta(aparelho.ValorBase, soma - abatido, exato - total, total);
        }
    }

    public static class Dinheiro
    {
        private static readonly CultureInfo Brasil = CultureInfo.GetCultureInfo("pt-BR");

        public static string Formatar(decimal valor) => valor.ToString("C", Brasil);
    }

    /// <summary>
    /// As datas são gravadas em UTC (padrão do MongoDB) e mostradas no horário de Brasília.
    /// </summary>
    public static class Brasilia
    {
        private static readonly TimeZoneInfo Fuso = TimeZoneInfo.FindSystemTimeZoneById(
            OperatingSystem.IsWindows() ? "E. South America Standard Time" : "America/Sao_Paulo");

        public static DateTime Converter(DateTime utc) =>
            TimeZoneInfo.ConvertTimeFromUtc(DateTime.SpecifyKind(utc, DateTimeKind.Utc), Fuso);

        public static DateTime Agora => Converter(DateTime.UtcNow);
    }

    /// <param name="Data">Em UTC.</param>
    /// <param name="Chave">Identifica a tela que guardou; serve para o clique repetido.</param>
    public record Avaliacao(
        string Id, string Chave, DateTime Data, string ClienteId, string Cliente,
        string ModeloId, string Modelo, decimal ValorPartida,
        IReadOnlyList<string> DefeitoIds, IReadOnlyList<string> Defeitos, decimal Valor);

    public static class Identificador
    {
        /// <summary>
        /// O mesmo conteúdo dá o mesmo id (24 letras, o formato do MongoDB), e o banco não aceita id repetido.
        /// </summary>
        public static string De(params string[] partes)
        {
            var hash = SHA256.HashData(Encoding.UTF8.GetBytes(string.Join("|", partes)));
            return Convert.ToHexString(hash, 0, 12).ToLowerInvariant();
        }
    }

    public record ModoDoApp(bool DadosDeExemplo);

    public record AvaliacaoPagina(
        bool DadosDeExemplo, IReadOnlyList<Aparelho> Aparelhos, string? ModeloEscolhido,
        Avaliacao? Atual, IReadOnlyList<Avaliacao> Ultimas, string? Aviso);
}
