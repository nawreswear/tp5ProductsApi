using MassTransit;
using OrdersAPI.Data;
using Shared.Models;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;

namespace OrdersAPI.Consumer
{
    public class ProductCreatedConsumer : IConsumer<ProductCreated>
    {
        private readonly OrdersAPIContext _context;
        private readonly ILogger<ProductCreatedConsumer> _logger;

        public ProductCreatedConsumer(OrdersAPIContext context, ILogger<ProductCreatedConsumer> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task Consume(ConsumeContext<ProductCreated> context)
        {
            try
            {
                _logger.LogInformation("📥 Message reçu : {@Message}", context.Message);

                var message = context.Message;

                var newProduct = new Product
                {
                    ProductId = message.ProductId,
                    Name = message.Name,
                    StockQte = message.StockQte,
                    Price = message.Price
                };

                _context.Products.Add(newProduct);
                await _context.SaveChangesAsync();

                _logger.LogInformation("✅ Produit ajouté avec succès : {Id}", newProduct.ProductId);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "❌ ERREUR lors de la consommation du message !");
                throw;
            }
        }
    }
}
