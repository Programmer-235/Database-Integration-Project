using MongoDB.Driver;

var builder = WebApplication.CreateBuilder(args);

// Configuração do MongoDB
var mongoConnectionString = builder.Configuration.GetSection("MongoDbSettings:ConnectionString").Value;
builder.Services.AddSingleton<IMongoClient>(new MongoClient(mongoConnectionString));

builder.Services.AddControllers();

// Configuração do CORS (Crucial para o funcionamento do Frontend)
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll",
        policy => policy.AllowAnyOrigin()
                        .AllowAnyMethod()
                        .AllowAnyHeader());
});

var app = builder.Build();

app.UseCors("AllowAll");
app.UseAuthorization();
app.MapControllers();
app.Run();