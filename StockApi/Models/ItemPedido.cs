using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace StockApi.Models
{
    public class ItemPedido
    {
        [BsonRepresentation(BsonType.ObjectId)]
        [BsonElement("produto_id")]
        public string ProdutoId { get; set; } = null!;

        [BsonElement("quantidade_comprada")]
        public int QuantidadeComprada { get; set; }

        [BsonElement("preco_unitario_compra")]
        public double PrecoUnitario { get; set; }
    }
}