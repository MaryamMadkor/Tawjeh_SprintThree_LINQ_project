using System;
using System.Collections.Generic;
using System.Text;

namespace SalesAnalyticsDashboard.Models
{
    internal class Product
    {
        public int Id { get; init; }
        public string Name { get; set; } = "Not Specified";
        public int CategoryId { get; set; }
        public decimal Price { get; set; }
        public Product(string name, int catId, decimal price)
        {
            Name = name; CategoryId = catId; Price = price;
        }
    }
}
