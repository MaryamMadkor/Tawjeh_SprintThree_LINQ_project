using SalesAnalyticsDashboard.Data;
using SalesAnalyticsDashboard.Models;
using SalesAnalyticsDashboard.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace SalesAnalyticsDashboard.Practice
{
    // days 36-37: Join, GroupJoin, left outer join
    internal static class JoiningPractice
    {
        public static void Run()
        {
            OutputHandler.Header("Days 36-37 - Joining");
            var sales = SeedData.GetSales();
            var products = SeedData.GetProducts();
            var customers = SeedData.GetCustomers();
            var categories = SeedData.GetCategories();

            // P1: sales + customers (inner join.. a sale without a matching customer would just disappear)
            var withCustomers = sales.Join(customers, s => s.CustomerId, c => c.Id, (s, c) => new { s.Id, c.Name }).ToList();
            OutputHandler.Line($"P1: {withCustomers.Count} rows, first -> sale #{withCustomers[0].Id} by {withCustomers[0].Name}");

            // P2: sales + products
            var withProducts = sales.Join(products, s => s.ProductId, p => p.Id, (s, p) => new { s.Id, p.Name, Total = s.Quantity * p.Price }).ToList();
            OutputHandler.Line($"P2: first -> sale #{withProducts[0].Id} of {withProducts[0].Name} = {withProducts[0].Total:N2}");

            // P3: all three together (the report)
            var report = sales
                .Join(customers, s => s.CustomerId, c => c.Id, (s, c) => new { Sale = s, Customer = c })
                .Join(products, x => x.Sale.ProductId, p => p.Id, (x, p) => new { x.Sale, x.Customer, Product = p })
                .Take(2);
            foreach (var r in report) OutputHandler.Line($"P3: #{r.Sale.Id} {r.Customer.Name} bought {r.Sale.Quantity} x {r.Product.Name}");

            // P4: GroupJoin.. each customer with ALL of his sales as a collection
            var salesPerCustomer = customers.GroupJoin(sales, c => c.Id, s => s.CustomerId, (c, cs) => new { c.Name, Count = cs.Count() });
            OutputHandler.Line($"P4: {string.Join(", ", salesPerCustomer.Take(3).Select(x => $"{x.Name}({x.Count})"))}");

            // P5: left outer join = GroupJoin + DefaultIfEmpty (+ SelectMany to flatten again)
            var leftJoin = customers
                .GroupJoin(sales, c => c.Id, s => s.CustomerId, (c, cs) => new { Customer = c, Sales = cs })
                .SelectMany(x => x.Sales.DefaultIfEmpty(), (x, s) => new { x.Customer.Name, SaleId = s?.Id })
                .ToList();
            OutputHandler.Line($"P5: left join gives {leftJoin.Count} rows");

            // P6: customers without sales (the null ones from the left join)
            var neverBought = leftJoin.Where(x => x.SaleId == null).Select(x => x.Name).ToList();
            OutputHandler.Line($"P6: never bought -> {string.Join(", ", neverBought)}");

            // P7: inner join vs left join.. same data, different row count
            var inner = customers.Join(sales, c => c.Id, s => s.CustomerId, (c, s) => c.Name).Count();
            OutputHandler.Line($"P7: inner join rows = {inner}, left join rows = {leftJoin.Count}.. the difference is the customers with no sales");

            // P8: GroupJoin on products and categories (how many products in each category)
            var perCategory = categories.GroupJoin(products, c => c.Id, p => p.CategoryId, (c, ps) => $"{c.Name}({ps.Count()})");
            OutputHandler.Line($"P8: {string.Join(", ", perCategory.Take(4))}");
        }
    }
}
