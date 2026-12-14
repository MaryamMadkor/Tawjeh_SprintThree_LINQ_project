using SalesAnalyticsDashboard.Models;
using SalesAnalyticsDashboard.UI;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection.Metadata.Ecma335;
using System.Text;

namespace SalesAnalyticsDashboard.Services
{
    internal class SalesQueryService
    {
        // here this should be able to do filtering based on a variable given (customer, product, category... date of sales ranges maybe)
        // it should also be able to give ordered lists of the sales depending on different variables.. use a predicate..? maybe (sales above an amount, products above a certain price)
        // paging too.. for sales.. 
        // lookup certain values of sales..
        // it needs to see sales as a list, it needs to see products and customers.. maybe a readonly list for each? 
        // it doesn't include or care about persistance so lets give it up for now..
        private readonly IEnumerable<Sale> sales;
        private readonly IEnumerable<Product> products;
        private readonly IEnumerable<Customer> customers;
        private readonly IEnumerable<Category> categories;
        public SalesQueryService(Func<IReadOnlyCollection<Sale>> salelist,
            Func<IReadOnlyCollection<Product>> productslist,
            Func<IReadOnlyCollection<Customer>> customerlist,
            Func<IReadOnlyCollection<Category>> categorieslist)
        {
            sales = salelist();
            products = productslist();
            customers = customerlist();
            categories = categorieslist();
        }
        public IEnumerable<Sale> GetSalesByCutomer(int custId)
        {
            if (custId < 0) { OutputHandler.Error("Invalid Input"); return Enumerable.Empty<Sale>(); }
            var cust = customers.FirstOrDefault(s => s.Id == custId);
            if (cust == null) { OutputHandler.Error($"Customer {custId} does not exist."); return Enumerable.Empty<Sale>(); }
            return sales.Where(s => s.CustomerId == cust.Id)
                        .OrderBy(s => s.SaleDate)
                        .ToList();

        }
        public IEnumerable<Sale> GetSalesByProduct(int prodId)
        {
            if(prodId < 0) { OutputHandler.Error("Invalid Input."); return Enumerable.Empty<Sale>(); }
            var prod = products.FirstOrDefault(s => s.Id == prodId);
            if(prod == null) { OutputHandler.Error($"Product {prodId} does not exist"); return Enumerable.Empty<Sale>(); }
            return sales.Where(s => s.ProductId == prodId)
                        .OrderBy(s => s.SaleDate)
                        .ToList(); 
        }
        public IEnumerable<Sale> GetSalesByCategory(int catId)
        {
            if (catId < 0) { OutputHandler.Error("Invalid Input."); return Enumerable.Empty<Sale>(); }
            var cat = categories.FirstOrDefault(s => s.Id == catId);
            if (cat == null) { OutputHandler.Error($"Category {catId} does not exist."); return Enumerable.Empty<Sale>(); }
            var prodIds = products.Where(p => p.CategoryId ==  catId).Select(p => p.Id);
            return sales.Where(s => prodIds.Contains(s.ProductId)).ToList();
        }
        public IEnumerable<Sale> GetSalesByDateRange(DateTime startDate, DateTime endDate)
        {
            if (startDate > endDate)
            {
                OutputHandler.Error("Start date must be before end date.");
                return Enumerable.Empty<Sale>();
            }
            return sales.Where(s => s.SaleDate >= startDate && s.SaleDate <= endDate).ToList();
        }
        public IEnumerable<Sale> GetSalesRelativeToQuantity(int quantity, bool? greaterTlessFequalN = true)
        {
            if(quantity <= 0) { OutputHandler.Error("Invalid Input."); return Enumerable.Empty<Sale>(); }
            if(greaterTlessFequalN == null) return sales.Where(s => s.Quantity == quantity);
            return greaterTlessFequalN switch
            {
                null  => sales.Where(s => s.Quantity == quantity).ToList(),
                true  => sales.Where(s => s.Quantity >  quantity).ToList(),
                false => sales.Where(s => s.Quantity <  quantity).ToList(),
            };
        }
        public IEnumerable<Sale> GetSalesAboveAmount(decimal amount)
        {
            if (amount < 0) { OutputHandler.Error("Invalid Input."); return Enumerable.Empty<Sale>(); }
            return sales
                .Join(products, s => s.ProductId, p => p.Id, (s, p) => new { Sale = s, LineTotal = s.Quantity * p.Price })
                .Where(x => x.LineTotal > amount)
                .Select(x => x.Sale)
                .ToList();
        }
        public IEnumerable<Sale> GetSalesRelativeToProductPrice(decimal price, bool? greaterTlessFequalNull = true)
        {
            if(price <= 0) { OutputHandler.Error("Invalid Input."); return Enumerable.Empty<Sale>(); }
            var prodIdSet = greaterTlessFequalNull switch
            {
                null => products.Where(p => p.Price == price).Select(p => p.Id).ToHashSet(), // to protect against everytime called reenumeration..
                true => products.Where(p => p.Price > price).Select(p => p.Id).ToHashSet(),
                false => products.Where(p => p.Price < price).Select(p => p.Id).ToHashSet(),
            };
            return sales.Where(s => prodIdSet.Contains(s.ProductId)).ToList();
        }
        public Sale? GetHighestValueSale()
        {
            // join each sale with its product out in the form of (Sale, LineTotal),
            // then we return the one with the largest value line total..
            return sales
                .Join(
                    products,
                    s => s.ProductId,
                    product => product.Id,
                    (sale, product) => new
                    {
                        Sale = sale,
                        LineTotal = sale.Quantity * product.Price
                    })
                .MaxBy(x => x.LineTotal)
                ?.Sale;
        }
        public Sale? GetLowestValueSale()
        {
            return sales
                .Join(products,
                      s => s.ProductId,
                      p => p.Id,
                      (s, p) => new { Sale = s, LineTotal = s.Quantity * p.Price })
                .MinBy(x => x.LineTotal)
                ?.Sale;
        }
        public IEnumerable<Sale> GetSalesOrderedByDate() => sales.OrderBy(s => s.SaleDate).ToList();
        public IEnumerable<Sale> GetSalesOrderedByAmount() => sales.OrderBy(s => s.Quantity).ToList();
        public IEnumerable<Sale> GetSalesOrderedByboth() => sales.OrderBy(s => s.SaleDate).ThenBy(s => s.Quantity).ToList();
        public IEnumerable<Sale> GetSalesOrderedByRevenue()
        {
            // biggest first, and the Id is only there so that equal revenues always come out in the same order
            return sales
                .Join(products, s => s.ProductId, p => p.Id, (s, p) => new { Sale = s, LineTotal = s.Quantity * p.Price })
                .OrderByDescending(x => x.LineTotal)
                .ThenBy(x => x.Sale.Id)
                .Select(x => x.Sale)
                .ToList();
        }
        public int GetTotalPageCount(int pageSize)
        {
            if (pageSize <= 0) return 0;
            return (int)Math.Ceiling(sales.Count() / (double)pageSize);
        }
        public ResultPage<Sale> GetPage(int pageIndex, int pageSize)
        {
            // pages start from 1.. page 0 or less is not a page
            if (pageIndex < 1) { OutputHandler.Error("Invalid input."); return new ResultPage<Sale>(null, null, null); }
            var totalpages = GetTotalPageCount(pageSize);
            if (pageIndex > totalpages)
            {
                OutputHandler.Error($"Page {pageIndex} exceeds total pages ({totalpages}).");
                return new ResultPage<Sale>(null, null, null);
            }
            var resultItems = sales
                .OrderBy(s => s.SaleDate)
                .ThenBy(s => s.Id)
                .Skip((pageIndex - 1) * pageSize)
                .Take(pageSize)
                .ToList();
            return new ResultPage<Sale>(resultItems, (totalpages - pageIndex), pageSize);
        }
        /*
         so a summary of each function needed in each service:
                - filters: get by customer, product, category, product price, data range, quantity
                - order: by date, by quantity, by both
                - paging.. 
         */
    }
}
