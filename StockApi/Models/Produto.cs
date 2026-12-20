using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace StockApi.Models
{
    public class Produto
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string? Id { get; set; }

        [BsonElement("nome")]
        public string Nome { get; set; } = null!;

        [BsonElement("preco")]
        public double Preco { get; set; }

        [BsonElement("quantidade_atual")]
        public int QuantidadeAtual { get; set; }
    }
}