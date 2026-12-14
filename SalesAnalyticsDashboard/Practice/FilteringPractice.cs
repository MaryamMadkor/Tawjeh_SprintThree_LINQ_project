using SalesAnalyticsDashboard.Data;
using SalesAnalyticsDashboard.Models;
using SalesAnalyticsDashboard.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace SalesAnalyticsDashboard.Practice
{
    // day 30: Where, Any, All, Contains, OfType
    internal static class FilteringPractice
    {
        public static void Run()
        {
            OutputHandler.Header("Day 30 - Filtering and Quantifiers");
            var sales = SeedData.GetSales();
            var products = SeedData.GetProducts();
            var customers = SeedData.GetCustomers();
            var prices = products.ToDictionary(p => p.Id, p => p.Price);

            // P1: sales above an amount (revenue = quantity * price)
            var above1000 = sales.Where(s => s.Quantity * prices[s.ProductId] > 1000).ToList();
            OutputHandler.Line($"P1: sales worth more than 1000 -> {above1000.Count}");

            // P2: customers with at least one purchase
            var buyers = customers.Where(c => sales.Any(s => s.CustomerId == c.Id)).ToList();
            OutputHandler.Line($"P2: customers with a purchase -> {buyers.Count} of {customers.Count}");

            // P3: All.. every product has a valid price?
            OutputHandler.Line($"P3: all prices valid -> {products.All(p => p.Price > 0)}");

            // P4: sales of one customer
            var ofCustomer1 = sales.Where(s => s.CustomerId == 1).ToList();
            OutputHandler.Line($"P4: customer 1 has {ofCustomer1.Count} sales");

            // P5: OfType.. keeps only the items of that type (a mixed list)
            var mixed = new List<object> { 1, "two", 3.0, "four", 5, new Customer(99, "Test", "test@example.com") };
            OutputHandler.Line($"P5: strings -> {string.Join(", ", mixed.OfType<string>())} | ints -> {string.Join(", ", mixed.OfType<int>())} | customers -> {mixed.OfType<Customer>().Count()}");

            // P6: Contains with a list of ids
            var vipIds = new List<int> { 1, 2, 3 };
            var vipSales = sales.Where(s => vipIds.Contains(s.CustomerId)).Count();
            OutputHandler.Line($"P6: sales of customers 1,2,3 -> {vipSales} | is customer id 99 in the customers? {customers.Select(c => c.Id).Contains(99)}");

            // P7: Any / All on an empty list.. All gives true for empty (nothing breaks the rule), Any gives false
            var empty = new List<int>();
            OutputHandler.Line($"P7: empty list -> All(n > 5) = {empty.All(n => n > 5)}, Any(n > 5) = {empty.Any(n => n > 5)}");

            // P8: two filters together
            var bigBulk = sales.Where(s => s.Quantity >= 2 && s.SaleDate.Year == 2025).Count();
            OutputHandler.Line($"P8: sales in 2025 with quantity 2 or more -> {bigBulk}");
        }
    }
}
