using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using MongoDB.Driver;
using VendaERP.Core;
using VendaERP.Core.Models;

namespace App.Models
{
    /// <summary>
    /// Banco do ERP. Modelos e avaliações ficam na coleção própria; o cadastro de pessoas é só lido.
    /// Grava direto na coleção porque o Add do MongoRepository não grava.
    /// </summary>
    public class RepositorioErp : IRepositorio
    {
        private const string Colecao = "AvaliacaoUsado";
        private const string TipoModelo = "modelo";
        private const string TipoAvaliacao = "avaliacao";

        private readonly DBAccess _db;

        public RepositorioErp(DBAccess db) => _db = db;

        private IMongoCollection<DocModelo> ColecaoModelos => _db.GetCollection<DocModelo>(Colecao);
        private IMongoCollection<DocAvaliacao> ColecaoAvaliacoes => _db.GetCollection<DocAvaliacao>(Colecao);

        // A inclusão respeita o mesmo teto, então a lista nunca é cortada.
        public IReadOnlyList<Aparelho> Modelos() =>
            ColecaoModelos.Find(m => m.Tipo == TipoModelo).SortBy(m => m.Nome).Limit(Limites.MaximoDeModelos).ToList()
                .Select(m => new Aparelho(m.Id, m.Nome, m.ValorPartida)).ToList();

        public Aparelho? ObterModelo(string id)
        {
            if (!Identificador.Valido(id)) return null;

            var modelo = ColecaoModelos.Find(m => m.Id == id && m.Tipo == TipoModelo).FirstOrDefault();
            return modelo == null ? null : new Aparelho(modelo.Id, modelo.Nome, modelo.ValorPartida);
        }

        // Contagem feita no banco, e só até o teto.
        public int QuantosModelos() =>
            (int)ColecaoModelos.CountDocuments(m => m.Tipo == TipoModelo, new CountOptions { Limit = Limites.MaximoDeModelos });

        public bool IncluirModelo(Aparelho modelo) => Inserir(ColecaoModelos, new DocModelo
        {
            Id = modelo.Id,
            Tipo = TipoModelo,
            Nome = modelo.Nome,
            ValorPartida = modelo.ValorBase,
        });

        public IReadOnlyList<ClienteDoCadastro> BuscarClientes(string trecho)
        {
            // O BuscaTexto limita o tamanho do texto digitado e trata os caracteres especiais.
            return Clientes(BuscaTexto.Filtro<DtoPessoa>(trecho, p => p.NomeFantasia), Limites.MaximoDeClientes);
        }

        public ClienteDoCadastro? ObterCliente(string id) =>
            ObjectId.TryParse(id, out _)
                ? Clientes(Builders<DtoPessoa>.Filter.Eq(p => p.Id, id), 1).FirstOrDefault()
                : null;

        // Só leitura, e só os campos que a tela usa
        private List<ClienteDoCadastro> Clientes(FilterDefinition<DtoPessoa> filtro, int limite) =>
            _db._repositoryPessoa.Collection
                .Find(Builders<DtoPessoa>.Filter.Eq(p => p.Cliente, true) & filtro)
                .SortBy(p => p.NomeFantasia)
                .Limit(limite)
                .Project(p => new { p.Id, p.NomeFantasia, p.Codigo })
                .ToList()
                .Select(p => new ClienteDoCadastro(p.Id, p.NomeFantasia, p.Codigo))
                .ToList();

        public void Guardar(Avaliacao a) => Inserir(ColecaoAvaliacoes, new DocAvaliacao
        {
            Id = a.Id,
            Tipo = TipoAvaliacao,
            Chave = a.Chave,
            Data = a.Data,
            ClienteID = a.ClienteId,
            Cliente = a.Cliente,
            ModeloID = a.ModeloId,
            Modelo = a.Modelo,
            ValorPartida = a.ValorPartida,
            DefeitoIds = a.DefeitoIds.ToList(),
            Defeitos = a.Defeitos.ToList(),
            Valor = a.Valor,
        });

        public Avaliacao? Obter(string id)
        {
            if (!ObjectId.TryParse(id, out _)) return null;

            var avaliacao = ColecaoAvaliacoes.Find(a => a.Id == id && a.Tipo == TipoAvaliacao).FirstOrDefault();
            return avaliacao == null ? null : Converter(avaliacao);
        }

        public IReadOnlyList<Avaliacao> Ultimas(int quantas) =>
            ColecaoAvaliacoes.Find(a => a.Tipo == TipoAvaliacao)
                .SortByDescending(a => a.Data).Limit(quantas).ToList()
                .Select(Converter).ToList();

        private static Avaliacao Converter(DocAvaliacao a) => new(
            a.Id, a.Chave, a.Data, a.ClienteID, a.Cliente, a.ModeloID, a.Modelo,
            a.ValorPartida, a.DefeitoIds, a.Defeitos, a.Valor);

        /// <returns>false se o id já existia.</returns>
        private static bool Inserir<T>(IMongoCollection<T> colecao, T documento)
        {
            try
            {
                colecao.InsertOne(documento);
                return true;
            }
            catch (MongoWriteException e) when (e.WriteError.Category == ServerErrorCategory.DuplicateKey)
            {
                return false;
            }
        }

        private class DocModelo : Entity
        {
            public string Tipo { get; set; } = "";
            public string Nome { get; set; } = "";

            [BsonRepresentation(BsonType.Decimal128)]
            public decimal ValorPartida { get; set; }
        }

        private class DocAvaliacao : Entity
        {
            public string Tipo { get; set; } = "";
            public string Chave { get; set; } = "";

            [BsonDateTimeOptions(Kind = DateTimeKind.Utc)]
            public DateTime Data { get; set; }

            public string ClienteID { get; set; } = "";
            public string Cliente { get; set; } = "";
            public string ModeloID { get; set; } = "";
            public string Modelo { get; set; } = "";

            [BsonRepresentation(BsonType.Decimal128)]
            public decimal ValorPartida { get; set; }

            public List<string> DefeitoIds { get; set; } = new();
            public List<string> Defeitos { get; set; } = new();

            [BsonRepresentation(BsonType.Decimal128)]
            public decimal Valor { get; set; }
        }
    }
}
