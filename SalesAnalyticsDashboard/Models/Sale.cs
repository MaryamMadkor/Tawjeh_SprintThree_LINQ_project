using System;
using System.Collections.Generic;
using System.Text;

namespace SalesAnalyticsDashboard.Models
{
    internal class Sale
    {
        public int Id { get; init; }
        public int CustomerId { get; init; }
        public int ProductId { get; init; }
        public int Quantity { get; set; }
        public DateTime SaleDate { get; set; } = DateTime.Now;
        public Sale(int id, int cusId, int proId, int quantity, DateTime date)
        {
            Id = id;  CustomerId = cusId; ProductId = proId; Quantity = quantity; SaleDate = date;
        }
    }
}
