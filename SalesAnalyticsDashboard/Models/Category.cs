using System;
using System.Collections.Generic;
using System.Text;

namespace SalesAnalyticsDashboard
{
    internal class Category
    {
        public int Id { get; init; }
        public string Name { get; set; } = "not specified";
        public Category(string name)
        {
            Name = name;
        }
    }
}
