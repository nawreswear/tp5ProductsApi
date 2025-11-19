using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.Models
{
    public class ProductCreated
    {
        public int ProductId { get; set; }
        public string Name { get; set; } = string.Empty;
        public int StockQte { get; set; }
        public decimal Price { get; set; }
    }
}

