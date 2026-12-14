using SalesAnalyticsDashboard.Data;
using SalesAnalyticsDashboard.Models;
using SalesAnalyticsDashboard.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace SalesAnalyticsDashboard.Practice
{
    // day 38: Sum, Count, Average, Min, Max, MinBy, MaxBy, Aggregate + the set operators
    internal static class AggregationPractice
    {
        public static void Run()
        {
            OutputHandler.Header("Day 38 - Aggregation and Set Operations");
            var sales = SeedData.GetSales();
            var products = SeedData.GetProducts();
            var customers = SeedData.GetCustomers();
            var prices = products.ToDictionary(p => p.Id, p => p.Price);
            // revenue of every sale, kept as a list so it is not calculated again and again
            var revenues = sales.Select(s => s.Quantity * prices[s.ProductId]).ToList();

            // P1: total revenue, number of sales, average order value
            OutputHandler.Line($"P1: total {revenues.Sum():N2} | sales {revenues.Count} | average order {revenues.Average():N2}");

            // P2: Min / Max give the VALUE, MinBy / MaxBy give the ITEM that has it
            OutputHandler.Line($"P2: biggest sale value {revenues.Max():N2}, smallest {revenues.Min():N2}");
            var priciest = products.MaxBy(p => p.Price);
            var cheapest = products.MinBy(p => p.Price);
            OutputHandler.Line($"P2: most expensive product {priciest?.Name}, cheapest {cheapest?.Name}");

            // P3: Aggregate.. our own calculation: 10% off every sale of 5 units or more
            var discounted = sales.Aggregate(0m, (acc, s) => acc + (s.Quantity >= 5 ? s.Quantity * prices[s.ProductId] * 0.9m : s.Quantity * prices[s.ProductId]));
            OutputHandler.Line($"P3: revenue after bulk discount {discounted:N2}");

            // P4: Aggregate on text.. build one line from a list
            var names = customers.Take(3).Aggregate("", (acc, c) => acc == "" ? c.Name : acc + " / " + c.Name);
            OutputHandler.Line($"P4: {names}");

            // P5: empty sequences.. Sum is 0, Average and Max throw, the nullable versions give null
            var empty = new List<decimal>();
            OutputHandler.Line($"P5: Sum of empty = {empty.Sum()}");
            try { empty.Average(); }
            catch (InvalidOperationException ex) { OutputHandler.Line($"P5: Average of empty threw -> {ex.Message}"); }
            var emptyNullable = new List<int?>();
            OutputHandler.Line($"P5: Average of an empty nullable list = {(emptyNullable.Average() == null ? "null" : "a value")}");

            // P6: set operators on customers who bought in 2024 and in 2025
            var in2024 = sales.Where(s => s.SaleDate.Year == 2024).Select(s => s.CustomerId).ToHashSet();
            var in2025 = sales.Where(s => s.SaleDate.Year == 2025).Select(s => s.CustomerId).ToHashSet();
            OutputHandler.Line($"P6: both years {string.Join(",", in2024.Intersect(in2025))} | only 2024 {string.Join(",", in2024.Except(in2025))} | only 2025 {string.Join(",", in2025.Except(in2024))}");

            // P7: Union vs Concat.. Union removes duplicates, Concat just glues the lists together
            OutputHandler.Line($"P7: Union count {in2024.Union(in2025).Count()}, Concat count {in2024.Concat(in2025).Count()}");

            // P8: Distinct / DistinctBy
            OutputHandler.Line($"P8: distinct customers in sales {sales.Select(s => s.CustomerId).Distinct().Count()} | one product per category {products.DistinctBy(p => p.CategoryId).Count()}");
        }
    }
}
