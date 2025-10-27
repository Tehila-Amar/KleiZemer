using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Entities
{
    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public decimal Price { get; set; }
        public string Description { get; set; } = null!;
        public int CategoryId { get; set; }
        public int? ManufacturerId { get; set; }
        public string? ImagePath { get; set; }
        public int? ProductStatusId { get; set; }
        public ProductStatus? ProductStatus { get; set; }
        public Category? Category { get; set; }
        public Manufacturer? Manufacturer { get; set; }
        //public int StockQuantity { get; set; }

        //public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
    }
}
