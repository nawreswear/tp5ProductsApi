using MassTransit;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProductsAPI.Data;
using Shared.Models;
using System.Threading.Tasks;

namespace ProductsAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductsController : ControllerBase
    {
        private readonly ProductsAPIContext _context;
        private readonly IPublishEndpoint _publish;

        public ProductsController(ProductsAPIContext context, IPublishEndpoint publish)
        {
            _context = context;
            _publish = publish;
        }



        [HttpGet]
        public async Task<IActionResult> GetProducts()
        {
            var products = await _context.Products.ToListAsync();
            return Ok(products);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetProduct(int id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product == null) return NotFound();
            return Ok(product);
        }



        [HttpPost]
        public async Task<IActionResult> PostProduct(Product product)
        {
            _context.Products.Add(product);
            await _context.SaveChangesAsync();

            // --- Publish event ---
            var eventMessage = new ProductCreated
            {
                ProductId = product.ProductId,
                Name = product.Name,
                StockQte = product.StockQte,
                Price = product.Price
            };

            await _publish.Publish(eventMessage);

            return Ok(new { message = "Product created & event published" });
        }

    }

}
