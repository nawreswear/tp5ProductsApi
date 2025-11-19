using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace OrdersAPI
{
    public class Product
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)] // ou Identity selon besoin
        public int ProductId { get; set; }
        public string Name { get; set; } = string.Empty;
        public int StockQte { get; set; }
        public decimal Price { get; set; }
    }
}
