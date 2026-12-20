using System;
using System.Collections.Generic;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace StockApi.Models
{
    public class Pedido
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string? Id { get; set; }

        [BsonElement("data_pedido")]
        public DateTime DataPedido { get; set; } = DateTime.UtcNow;
        
        [BsonElement("status")]
        public string Status { get; set; } = "Concluído";

        [BsonElement("itens_comprados")]
        public List<ItemPedido> ItensComprados { get; set; } = new List<ItemPedido>();
    }
}