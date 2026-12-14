using SalesAnalyticsDashboard.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace SalesAnalyticsDashboard.Services
{
    internal class GroupingService
    {
        // GroupBy reports: by category, customer, customer + year (composite key), month.. and a ToLookup
        // all of them start from the joined sale details
        private readonly JoinService joinService;
        public GroupingService(JoinService join)
        {
            joinService = join;
        }
        public IEnumerable<CategoryRevenue> GetRevenueByCategory()
        {
            return joinService.GetSaleDetails()
                .GroupBy(d => d.CategoryName)
                .Select(g => new CategoryRevenue(g.Key, g.Count(), g.Sum(d => d.Total)))
                .OrderByDescending(c => c.Revenue)
                .ToList();
        }
        public IEnumerable<CustomerSalesSummary> GetRevenuePerCustomer()
        {
            // customers without sales are not here.. a group only exists if it has at least one item
            return joinService.GetSaleDetails()
                .GroupBy(d => d.CustomerId)
                .Select(g => new CustomerSalesSummary(g.Key, g.First().CustomerName, g.Count(), g.Sum(d => d.Total)))
                .OrderByDescending(c => c.Revenue)
                .ToList();
        }
        public IEnumerable<CustomerSalesSummary> GetSalesCountPerCustomer()
        {
            // same data just sorted by how many sales instead of revenue
            return GetRevenuePerCustomer().OrderByDescending(c => c.SalesCount).ThenBy(c => c.CustomerName).ToList();
        }
        public IEnumerable<CustomerYearRevenue> GetRevenueByCustomerAndYear()
        {
            return joinService.GetSaleDetails()
                .GroupBy(d => new { d.CustomerId, d.SaleDate.Year }) // like a composite key
                .Select(g => new CustomerYearRevenue(g.First().CustomerName, g.Key.Year, g.Count(), g.Sum(d => d.Total)))
                .OrderBy(x => x.CustomerName)
                .ThenBy(x => x.Year)
                .ToList();
        }
        public IEnumerable<PeriodRevenue> GetRevenueByMonth()
        {
            return joinService.GetSaleDetails()
                .GroupBy(d => new { d.SaleDate.Year, d.SaleDate.Month })
                .Select(g => new PeriodRevenue(g.Key.Year, g.Key.Month, g.Sum(d => d.Total)))
                .OrderBy(x => x.Year)
                .ThenBy(x => x.Month)
                .ToList();
        }
        public ILookup<int, SaleDetail> GetSalesLookupByCustomer()
        {
            return joinService.GetSaleDetails().ToLookup(d => d.CustomerId);
        }
    }
}
