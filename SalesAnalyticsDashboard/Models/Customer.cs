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
        public Customer(int id, string name, string email)
        {
            Id = id; Name = name; Email = email;
        }
    }
}
