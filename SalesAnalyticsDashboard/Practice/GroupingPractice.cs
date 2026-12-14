using SalesAnalyticsDashboard.Data;
using SalesAnalyticsDashboard.Models;
using SalesAnalyticsDashboard.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace SalesAnalyticsDashboard.Practice
{
    // days 34-35: GroupBy, composite keys, per group aggregates, ToLookup
    internal static class GroupingPractice
    {
        public static void Run()
        {
            OutputHandler.Header("Days 34-35 - Grouping");
            var sales = SeedData.GetSales();
            var products = SeedData.GetProducts();
            var customers = SeedData.GetCustomers();
            var prices = products.ToDictionary(p => p.Id, p => p.Price);
            var categoryOf = products.ToDictionary(p => p.Id, p => p.CategoryId);

            // P1: group the sales by category (a sale has no category so we look it up through the product)
            var byCategory = sales.GroupBy(s => categoryOf[s.ProductId]);
            foreach (var g in byCategory.OrderBy(x => x.Key).Take(3))
                OutputHandler.Line($"P1: category {g.Key} -> {g.Count()} sales");

            // P2: composite key.. customer AND year together
            var byCustomerYear = sales.GroupBy(s => new { s.CustomerId, s.SaleDate.Year });
            OutputHandler.Line($"P2: {byCustomerYear.Count()} groups of (customer, year)");

            // P3: revenue per category
            var revenue = sales.GroupBy(s => categoryOf[s.ProductId])
                               .Select(g => new { Category = g.Key, Revenue = g.Sum(s => s.Quantity * prices[s.ProductId]) })
                               .OrderByDescending(x => x.Revenue)
                               .Take(3);
            foreach (var r in revenue) OutputHandler.Line($"P3: category {r.Category} -> {r.Revenue:N2}");

            // P4: number of sales per customer, busiest first
            var perCustomer = sales.GroupBy(s => s.CustomerId)
                                   .Select(g => new { Customer = g.Key, Count = g.Count() })
                                   .OrderByDescending(x => x.Count)
                                   .Take(3);
            OutputHandler.Line($"P4: busiest customers -> {string.Join(", ", perCustomer.Select(x => $"#{x.Customer}({x.Count})"))}");

            // P5: GroupBy vs ToLookup on a small list.. GroupBy is deferred, ToLookup is a snapshot
            var words = new List<string> { "apple", "avocado", "banana" };
            var groups = words.GroupBy(w => w[0]);
            var lookup = words.ToLookup(w => w[0]);
            words.Add("apricot");
            OutputHandler.Line($"P5: after adding apricot -> GroupBy sees {groups.First().Count()} items under 'a', ToLookup still has {lookup['a'].Count()}");
            OutputHandler.Line($"P5: lookup of a missing key gives an empty sequence, count = {lookup['z'].Count()}");

            // P6: group by month text
            var byMonth = sales.GroupBy(s => s.SaleDate.ToString("yyyy-MM")).Select(g => new { Month = g.Key, Count = g.Count() }).Take(3);
            OutputHandler.Line($"P6: first months -> {string.Join(", ", byMonth.Select(x => $"{x.Month}({x.Count})"))}");

            // P7: the group with the most sales (MaxBy on the groups themselves)
            var biggest = sales.GroupBy(s => s.ProductId).MaxBy(g => g.Count());
            OutputHandler.Line($"P7: most sold product id (by number of sales) -> {biggest?.Key} with {biggest?.Count()} sales");

            // P8: grouping needs data.. customers without sales never become a group
            var groupedCustomers = sales.Select(s => s.CustomerId).Distinct().Count();
            OutputHandler.Line($"P8: {groupedCustomers} of {customers.Count} customers appear in a group");
        }
    }
}
