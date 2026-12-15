using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace TarefasApi.Models;

public class Tarefa
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string? Id { get; set; }

    [BsonElement("titulo")]
    public string Titulo { get; set; } = string.Empty;

    [BsonElement("concluida")]
    public bool Concluida { get; set; } = false;

    [BsonElement("data_criacao")]
    public DateTime DataCriacao { get; set; } = DateTime.UtcNow;
}