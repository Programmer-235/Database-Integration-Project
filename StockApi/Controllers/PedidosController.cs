using StockApi.Models;
using Microsoft.AspNetCore.Mvc;
using MongoDB.Driver;
using System.Threading.Tasks;

namespace StockApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PedidosController : ControllerBase
    {
        private readonly IMongoCollection<Pedido> _pedidosCollection;
        private readonly IMongoCollection<Produto> _produtosCollection;

        public PedidosController(IMongoClient mongoClient)
        {
            var database = mongoClient.GetDatabase("StockDB");
            _pedidosCollection = database.GetCollection<Pedido>("Pedidos");
            _produtosCollection = database.GetCollection<Produto>("Produtos");
        }

        [HttpPost]
        public async Task<IActionResult> Post(Pedido novoPedido)
        {
            // Mecanismo de validação e baixa de estoque
            foreach (var item in novoPedido.ItensComprados)
            {
                var produto = await _produtosCollection.Find(p => p.Id == item.ProdutoId).FirstOrDefaultAsync();
                if (produto == null || produto.QuantidadeAtual < item.QuantidadeComprada)
                {
                    return BadRequest($"Estoque insuficiente ou produto inválido para o ID {item.ProdutoId}");
                }

                // Reduz o número requerido do estoque
                var update = Builders<Produto>.Update.Inc(p => p.QuantidadeAtual, -item.QuantidadeComprada);
                await _produtosCollection.UpdateOneAsync(p => p.Id == item.ProdutoId, update);
            }

            await _pedidosCollection.InsertOneAsync(novoPedido);
            return Ok(novoPedido);
        }
    }
}