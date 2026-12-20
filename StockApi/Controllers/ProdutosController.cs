using StockApi.Models;
using Microsoft.AspNetCore.Mvc;
using MongoDB.Driver;

namespace StockApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProdutosController : ControllerBase
    {
        private readonly IMongoCollection<Produto> _produtosCollection;

        public ProdutosController(IMongoClient mongoClient)
        {
            var database = mongoClient.GetDatabase("StockDB");
            _produtosCollection = database.GetCollection<Produto>("Produtos");
        }

        [HttpGet]
        public async Task<List<Produto>> Get() =>
            await _produtosCollection.Find(_ => true).ToListAsync();
        
        [HttpPost]
        public async Task<IActionResult> Post(Produto novoProduto)
        {
            await _produtosCollection.InsertOneAsync(novoProduto);
            return CreatedAtAction(nameof(Get), new { id = novoProduto.Id }, novoProduto);
        }
    }
}