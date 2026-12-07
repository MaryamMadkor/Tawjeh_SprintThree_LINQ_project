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
        public Product(int id, string name, int catId, decimal price)
        {
            Id = id; Name = name; CategoryId = catId; Price = price;
        }
    }
}
