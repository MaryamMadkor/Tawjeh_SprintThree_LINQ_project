using SalesAnalyticsDashboard.Data;
using SalesAnalyticsDashboard.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace SalesAnalyticsDashboard.Practice
{
    // day 29: deferred vs immediate execution, multiple enumeration, captured variables
    internal static class ExecutionPractice
    {
        public static void Run()
        {
            OutputHandler.Header("Day 29 - Execution Concepts");
            var numbers = new List<int> { 1, 2, 3, 4, 5 };

            // P1: a query is only a recipe.. nothing ran when this line finished
            var bigNumbers = numbers.Where(n => n > 3);
            OutputHandler.Line("P1: query created, nothing ran yet.");

            // P2: change the source AFTER creating the query.. the query sees the change because it runs only now (deferred)
            numbers.Add(10);
            OutputHandler.Line($"P2: after adding 10 -> {string.Join(", ", bigNumbers)}");

            // P3: ToList runs the query RIGHT NOW (immediate) so it is a snapshot, later changes don't reach it
            var snapshot = numbers.Where(n => n > 3).ToList();
            numbers.Add(20);
            OutputHandler.Line($"P3: snapshot -> {string.Join(", ", snapshot)} | live query -> {string.Join(", ", bigNumbers)}");

            // P4: multiple enumeration.. every Count() / First() runs the whole query again from the start
            int calls = 0;
            var noisy = numbers.Where(n => { calls++; return n > 3; });
            var count = noisy.Count();
            var first = noisy.First();
            OutputHandler.Line($"P4: Count={count}, First={first}, the predicate ran {calls} times (it would be {numbers.Count} with one ToList)");

            // P5: captured variable.. the lambda captures the variable itself, NOT its value at that moment
            int threshold = 3;
            var aboveThreshold = numbers.Where(n => n > threshold);
            var frozen = aboveThreshold.ToList();
            threshold = 10;
            OutputHandler.Line($"P5: live -> {string.Join(", ", aboveThreshold)} | frozen before the change -> {string.Join(", ", frozen)}");

            // P6: query syntax and method syntax are the same thing, the compiler turns the first into the second
            var q1 = from n in numbers where n % 2 == 0 orderby n descending select n;
            var q2 = numbers.Where(n => n % 2 == 0).OrderByDescending(n => n);
            OutputHandler.Line($"P6: query syntax -> {string.Join(", ", q1)} | method syntax -> {string.Join(", ", q2)}");

            // P7: IEnumerable vs IQueryable (just the idea).. IQueryable keeps the query as an expression tree
            // that a provider (like ef core) can translate to sql.. IEnumerable just runs delegates in memory
            IQueryable<int> queryable = numbers.AsQueryable().Where(n => n > 3);
            OutputHandler.Line($"P7: the queryable holds an expression: {queryable.Expression}");

            // P8: same deferred idea on the real data
            var sales = SeedData.GetSales();
            var sales2025 = sales.Where(s => s.SaleDate.Year == 2025);
            var before = sales2025.Count();
            sales.Add(new Models.Sale(999, 1, 1, 1, new DateTime(2025, 12, 31)));
            OutputHandler.Line($"P8: 2025 sales before adding one = {before}, after = {sales2025.Count()}");
        }
    }
}
