using System;

namespace Stockify.Models
{
    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Sku { get; set; } = string.Empty;
        public string Category { get; set; } = "General";
        public decimal PurchasePrice { get; set; }
        public decimal SalePrice { get; set; }
        public int Quantity { get; set; }
        public int MinStockLevel { get; set; } = 5;
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}