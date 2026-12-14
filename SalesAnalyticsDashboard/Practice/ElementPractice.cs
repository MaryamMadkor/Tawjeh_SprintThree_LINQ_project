using SalesAnalyticsDashboard.Data;
using SalesAnalyticsDashboard.Models;
using SalesAnalyticsDashboard.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace SalesAnalyticsDashboard.Practice
{
    // day 33: First / Single (+ Default versions), conversions, Skip / Take
    internal static class ElementPractice
    {
        public static void Run()
        {
            OutputHandler.Header("Day 33 - Element, Conversion and Paging");
            var sales = SeedData.GetSales();
            var products = SeedData.GetProducts();
            var customers = SeedData.GetCustomers();

            // P1: First gives the first match.. FirstOrDefault gives null (default) instead of throwing when nothing matches
            var firstOf14 = sales.First(s => s.CustomerId == 14);
            var missing = sales.FirstOrDefault(s => s.CustomerId == 99);
            OutputHandler.Line($"P1: first sale of customer 14 = #{firstOf14.Id} | customer 99 -> {(missing == null ? "null" : "found")}");

            // P2: First throws if there is no match
            try { customers.First(c => c.Id == 99); }
            catch (InvalidOperationException ex) { OutputHandler.Line($"P2: First threw -> {ex.Message}"); }

            // P3: Single wants EXACTLY one.. customer 14 has one sale, customer 1 has many
            var only = sales.Single(s => s.CustomerId == 14);
            OutputHandler.Line($"P3: the single sale of customer 14 = #{only.Id}");
            try { sales.Single(s => s.CustomerId == 1); }
            catch (InvalidOperationException ex) { OutputHandler.Line($"P3: Single threw for customer 1 -> {ex.Message}"); }

            // P4: SingleOrDefault.. null for none, but it STILL throws for more than one
            var none = sales.SingleOrDefault(s => s.Id == 12345);
            OutputHandler.Line($"P4: SingleOrDefault with no match -> {(none == null ? "null" : "found")}");

            // P5: DefaultIfEmpty.. an empty sequence becomes one default item (null here), or the item we give it
            var noSales = sales.Where(s => s.CustomerId == 99).DefaultIfEmpty().Count();
            OutputHandler.Line($"P5: DefaultIfEmpty on an empty result gives {noSales} item (the null one)");

            // P6: conversions
            var array = products.Take(3).ToArray();
            var byId = products.ToDictionary(p => p.Id);
            var customerIds = sales.Select(s => s.CustomerId).ToHashSet();
            var lookup = sales.ToLookup(s => s.CustomerId);
            OutputHandler.Line($"P6: array {array.Length} | dictionary {byId.Count} | distinct buyers {customerIds.Count} | customer 1 has {lookup[1].Count()} sales | customer 99 has {lookup[99].Count()}");

            // P7: ToDictionary with a key that is not unique throws
            try { sales.ToDictionary(s => s.CustomerId); }
            catch (ArgumentException ex) { OutputHandler.Line($"P7: duplicate key -> {ex.Message}"); }

            // P8: paging with Skip + Take.. ordered first, or the pages are not reliable
            var page2 = sales.OrderBy(s => s.SaleDate).ThenBy(s => s.Id).Skip(10).Take(10).ToList();
            OutputHandler.Line($"P8: page 2 (size 10) -> sale ids {string.Join(", ", page2.Select(s => s.Id))}");

            // P9: empty collections
            var emptySales = new List<Sale>();
            OutputHandler.Line($"P9: empty list -> Skip/Take count {emptySales.Skip(5).Take(5).Count()}, FirstOrDefault null? {emptySales.FirstOrDefault() == null}");
            try { emptySales.Select(s => s.Quantity).Max(); }
            catch (InvalidOperationException ex) { OutputHandler.Line($"P9: Max on empty threw -> {ex.Message}"); }
        }
    }
}
