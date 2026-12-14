using SalesAnalyticsDashboard.Models;
using SalesAnalyticsDashboard.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace SalesAnalyticsDashboard.Services
{
    internal class ProductQueryService
    {
        // products side of the dashboard: filtering (All, MaxBy, MinBy), top sellers (GroupBy + Join) and set stuff (DistinctBy, Except)
        // same style as SalesQueryService.. it takes the lists in as Funcs and keeps them as IEnumerable so the queries are deferred until used
        private readonly IEnumerable<Product> products;
        private readonly IEnumerable<Category> categories;
        private readonly IEnumerable<Sale> sales;
        public ProductQueryService(Func<IReadOnlyCollection<Product>> productslist,
            Func<IReadOnlyCollection<Category>> categorieslist,
            Func<IReadOnlyCollection<Sale>> salelist)
        {
            products = productslist();
            categories = categorieslist();
            sales = salelist();
        }
        // All: true only if EVERY product passes (an empty list also gives true.. hmmmm)
        public bool AllPricesValid() => products.All(p => p.Price > 0);
        public IEnumerable<Product> GetProductsByCategory(int catId)
        {
            if (catId <= 0) { OutputHandler.Error("Invalid Input."); return Enumerable.Empty<Product>(); }
            if (!categories.Any(c => c.Id == catId)) { OutputHandler.Error($"Category {catId} does not exist."); return Enumerable.Empty<Product>(); }
            return products.Where(p => p.CategoryId == catId).OrderBy(p => p.Name).ToList();
        }
        public IEnumerable<Product> SearchProductsByName(string keyword)
        {
            return products.Where(p => p.Name.Contains(keyword, StringComparison.OrdinalIgnoreCase)).OrderBy(p => p.Name).ToList();
        }
        public Product? GetMostExpensiveProduct() => products.MaxBy(p => p.Price);
        public Product? GetCheapestProduct() => products.MinBy(p => p.Price);
        public IEnumerable<Product> GetProductsNeverSold()
        {
            // HashSet so Contains is fast.. and so the sales are not walked again for every product
            var soldIds = sales.Select(s => s.ProductId).Distinct().ToHashSet();
            return products.Where(p => !soldIds.Contains(p.Id)).ToList();
        }
        public IEnumerable<ProductSalesSummary> GetTopSellingProducts(int count, bool byRevenue = false)
        {
            if (count <= 0) { OutputHandler.Error("Invalid Input."); return Enumerable.Empty<ProductSalesSummary>(); }
            // group the sales by product first, then join the groups with the product to get the name and price
            var summaries = sales
                .GroupBy(s => s.ProductId)
                .Join(products, g => g.Key, p => p.Id,
                    (g, p) => new ProductSalesSummary(p.Id, p.Name, g.Sum(s => s.Quantity), g.Sum(s => s.Quantity) * p.Price));
            var ordered = byRevenue
                ? summaries.OrderByDescending(x => x.Revenue).ThenBy(x => x.ProductId)
                : summaries.OrderByDescending(x => x.UnitsSold).ThenByDescending(x => x.Revenue);
            return ordered.Take(count).ToList();
        }
    }
}
