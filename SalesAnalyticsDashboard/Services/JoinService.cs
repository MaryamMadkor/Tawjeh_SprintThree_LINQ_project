using SalesAnalyticsDashboard.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace SalesAnalyticsDashboard.Services
{
    internal class JoinService
    {
        private readonly IEnumerable<Sale> sales;
        private readonly IEnumerable<Product> products;
        private readonly IEnumerable<Customer> customers;
        private readonly IEnumerable<Category> categories;
        public JoinService(Func<IReadOnlyCollection<Sale>> salelist,
            Func<IReadOnlyCollection<Product>> productslist,
            Func<IReadOnlyCollection<Customer>> customerlist,
            Func<IReadOnlyCollection<Category>> categorieslist)
        {
            sales = salelist();
            products = productslist();
            customers = customerlist();
            categories = categorieslist();
        }
        // sale + customer + product + category in one row.. 3 inner joins
        // NOT ToList on purpose .. it should stay deferred.. when i want to use it more than once i could call ToList
        public IEnumerable<SaleDetail> GetSaleDetails()
        {
            return sales
                .Join(customers, s => s.CustomerId, c => c.Id, (s, c) => new { Sale = s, Customer = c })
                .Join(products, x => x.Sale.ProductId, p => p.Id, (x, p) => new { x.Sale, x.Customer, Product = p })
                .Join(categories, x => x.Product.CategoryId, cat => cat.Id,
                    (x, cat) => new SaleDetail(
                        x.Sale.Id,
                        x.Customer.Id,
                        x.Customer.Name,
                        x.Product.Name,
                        cat.Name,
                        x.Sale.Quantity,
                        x.Product.Price,
                        x.Sale.Quantity * x.Product.Price,
                        x.Sale.SaleDate));
        }
        public IEnumerable<CustomerSalesSummary> GetCustomerSalesSummaries()
        {
            // dictionary so the price lookup is quick..
            var prices = products.ToDictionary(p => p.Id, p => p.Price);
            return customers
                .GroupJoin(sales, c => c.Id, s => s.CustomerId,
                    (c, cs) => new CustomerSalesSummary(c.Id, c.Name, cs.Count(), cs.Sum(s => s.Quantity * prices[s.ProductId])))
                .OrderByDescending(x => x.Revenue)
                .ToList();
        }
        // inner join = only customers that have sales.. left join = every customer.. and a null sale when there is none
        public IEnumerable<CustomerSaleRow> GetCustomerSaleRowsLeftJoin()
        {
            return customers
                .GroupJoin(sales, c => c.Id, s => s.CustomerId, (c, cs) => new { Customer = c, Sales = cs })
                .SelectMany(x => x.Sales.DefaultIfEmpty(), (x, s) => new CustomerSaleRow(x.Customer.Name, s?.Id))
                .ToList();
        }
        // same left join but we keep only the rows where the sale is null
        public IEnumerable<Customer> GetCustomersWithoutSales()
        {
            return customers
                .GroupJoin(sales, c => c.Id, s => s.CustomerId, (c, cs) => new { Customer = c, Sales = cs })
                .SelectMany(x => x.Sales.DefaultIfEmpty(), (x, s) => new { x.Customer, Sale = s })
                .Where(x => x.Sale == null)
                .Select(x => x.Customer)
                .ToList();
        }
    }
}
