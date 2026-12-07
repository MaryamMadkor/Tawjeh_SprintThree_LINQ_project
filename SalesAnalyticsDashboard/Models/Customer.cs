using System;
using System.Collections.Generic;
using System.Text;

namespace SalesAnalyticsDashboard.Models
{
    internal class Customer
    {
        public int Id { get; init; }
        public string Name { get; set; } = "unknown";
        public string Email { get; set; } = string.Empty;
        public Customer(string name, string email)
        {
            Name = name; Email = email;
        }
    }
}
