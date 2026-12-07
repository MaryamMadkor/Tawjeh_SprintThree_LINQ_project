using System;
using System.Collections.Generic;
using System.Text;

namespace SalesAnalyticsDashboard.Models
{
    internal class Category
    {
        public int Id { get; init; }
        public string Name { get; set; } = "not specified";
        public Category(int id, string name)
        {
            Id = id;
            Name = name;
        }
    }
}
