using SalesAnalyticsDashboard.Data;
using SalesAnalyticsDashboard.Models;
using SalesAnalyticsDashboard.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace SalesAnalyticsDashboard.Practice
{
    // days 31-32: Select, SelectMany, anonymous types, records, OrderBy / ThenBy
    internal static class ProjectionPractice
    {
        // a small record just for this practice
        private record ProductLine(string Name, decimal Price);
        private record SaleSummary(int Id, int Quantity, string Date);

        public static void Run()
        {
            OutputHandler.Header("Days 31-32 - Projection and Ordering");
            var sales = SeedData.GetSales();
            var products = SeedData.GetProducts();
            var customers = SeedData.GetCustomers();
            var categories = SeedData.GetCategories();

            // P1: project into a record (the dto idea.. only the fields we want to show)
            var summaries = sales.Select(s => new SaleSummary(s.Id, s.Quantity, s.SaleDate.ToString("yyyy-MM-dd"))).Take(3);
            foreach (var s in summaries) OutputHandler.Line($"P1: {s}");

            // P2: SelectMany flattens.. every category has a list of products, we want ONE list of all the products
            var withProducts = categories.Select(c => new { c.Name, Products = products.Where(p => p.CategoryId == c.Id).ToList() }).ToList();
            var flat = withProducts.SelectMany(c => c.Products).ToList();
            OutputHandler.Line($"P2: {withProducts.Count} categories flattened into {flat.Count} products");

            // P3: SelectMany with a result selector (category name + product name for each one)
            var pairs = withProducts.SelectMany(c => c.Products, (c, p) => $"{c.Name}: {p.Name}").Take(3);
            OutputHandler.Line($"P3: {string.Join(" | ", pairs)}");

            // P4: anonymous type.. a shape for one report only, no class needed
            var domains = customers.Select(c => new { c.Name, Domain = c.Email.Split('@')[1] }).Take(2);
            foreach (var d in domains) OutputHandler.Line($"P4: {d.Name} -> {d.Domain}");

            // P5: OrderBy then ThenBy (date first, and for the same date the bigger quantity first)
            var ordered = sales.OrderBy(s => s.SaleDate.Year).ThenByDescending(s => s.Quantity).Take(3);
            OutputHandler.Line($"P5: year then quantity desc -> {string.Join(", ", ordered.Select(s => $"#{s.Id}(q{s.Quantity})"))}");

            // P6: top products report by price (a projection AFTER the ordering and Take)
            var top = products.OrderByDescending(p => p.Price).Take(3).Select(p => new ProductLine(p.Name, p.Price));
            foreach (var p in top) OutputHandler.Line($"P6: {p.Name} - {p.Price:N2}");

            // P7: Select with the index
            var numbered = products.Select((p, i) => $"{i + 1}. {p.Name}").Take(3);
            OutputHandler.Line($"P7: {string.Join(" | ", numbered)}");

            // P8: SelectMany on text.. words of every name
            var words = customers.Take(2).SelectMany(c => c.Name.Split(' ')).ToList();
            OutputHandler.Line($"P8: words -> {string.Join(", ", words)}");
        }
    }
}
