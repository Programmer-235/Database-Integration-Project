using MongoDB.Driver;
using TarefasApi.Models;

var builder = WebApplication.CreateBuilder(args);

// Libera requisições vindas do seu arquivo HTML/JS local (CORS)
builder.Services.AddCors(options =>
{
    options.AddPolicy("PermitirFrontEnd", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

// Lê o appsettings.json e registra a collection do MongoDB
var mongoSettings = builder.Configuration.GetSection("MongoDbSettings");
var client = new MongoClient(mongoSettings["ConnectionString"]);
var database = client.GetDatabase(mongoSettings["DatabaseName"]);
var tarefasCollection = database.GetCollection<Tarefa>(mongoSettings["CollectionName"]);

builder.Services.AddSingleton(tarefasCollection);

var app = builder.Build();

app.UseCors("PermitirFrontEnd");

// 1. GET: Buscar todas as tarefas no Atlas
app.MapGet("/api/tarefas", async (IMongoCollection<Tarefa> collection) =>
{
    var tarefas = await collection.Find(_ => true).ToListAsync();
    return Results.Ok(tarefas);
});

// 2. POST: Inserir uma nova tarefa
app.MapPost("/api/tarefas", async (Tarefa novaTarefa, IMongoCollection<Tarefa> collection) =>
{
    novaTarefa.Id = null;
    novaTarefa.DataCriacao = DateTime.UtcNow;
    await collection.InsertOneAsync(novaTarefa);
    return Results.Created($"/api/tarefas/{novaTarefa.Id}", novaTarefa);
});

// 3. PUT: Alternar estado (concluída / pendente)
app.MapPut("/api/tarefas/{id}", async (string id, IMongoCollection<Tarefa> collection) =>
{
    var tarefa = await collection.Find(t => t.Id == id).FirstOrDefaultAsync();
    if (tarefa is null) return Results.NotFound();

    var atualizacao = Builders<Tarefa>.Update.Set(t => t.Concluida, !tarefa.Concluida);
    await collection.UpdateOneAsync(t => t.Id == id, atualizacao);
    return Results.NoContent();
});

// 4. DELETE: Excluir tarefa definitivamente
app.MapDelete("/api/tarefas/{id}", async (string id, IMongoCollection<Tarefa> collection) =>
{
    var resultado = await collection.DeleteOneAsync(t => t.Id == id);
    return resultado.DeletedCount > 0 ? Results.NoContent() : Results.NotFound();
});

app.Run();