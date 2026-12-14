using SalesAnalyticsDashboard.Models;
using SalesAnalyticsDashboard.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace SalesAnalyticsDashboard.Services
{
    internal class AnalyticsService
    {
        // totals, average, min / max, a custom Aggregate, sorted reports and paging of the joined report
        private readonly JoinService joinService;
        public AnalyticsService(JoinService join)
        {
            joinService = join;
        }
        public DashboardSummary GetSummary()
        {
            var details = joinService.GetSaleDetails().ToList();
            if (!details.Any()) return new DashboardSummary(0, 0, 0m, 0m, 0m, 0m, 0m);

            var discounted = details.Aggregate(0m, (acc, d) => acc + (d.Quantity >= 5 ? d.Total * 0.9m : d.Total));

            return new DashboardSummary(
                details.Count,
                details.Sum(d => d.Quantity),
                details.Sum(d => d.Total),
                details.Average(d => d.Total),
                details.Max(d => d.Total),
                details.Min(d => d.Total),
                discounted);
        }
        public IEnumerable<(int Year, decimal Revenue)> GetRevenueByYear()
        {
            return joinService.GetSaleDetails()
                .GroupBy(d => d.SaleDate.Year)
                .OrderBy(g => g.Key)
                .Select(g => (Year: g.Key, Revenue: g.Sum(d => d.Total)))
                .ToList();
        }
        // sortBy: "revenue", "quantity" or "date"..
        public IEnumerable<SaleDetail> GetSortedReport(string sortBy)
        {
            var details = joinService.GetSaleDetails();
            return sortBy switch
            {
                "revenue" => details.OrderByDescending(d => d.Total).ThenBy(d => d.SaleId).ToList(),
                "quantity" => details.OrderByDescending(d => d.Quantity).ThenByDescending(d => d.Total).ThenBy(d => d.SaleId).ToList(),
                "date" => details.OrderBy(d => d.SaleDate).ThenBy(d => d.SaleId).ToList(),
                _ => details.OrderBy(d => d.SaleId).ToList()
            };
        }
        public ResultPage<SaleDetail> GetReportPage(string sortBy, int pageIndex, int pageSize)
        {
            if (pageIndex < 1 || pageSize <= 0) { OutputHandler.Error("Invalid input."); return new ResultPage<SaleDetail>(null, null, null); }
            var sorted = GetSortedReport(sortBy).ToList();
            var totalpages = (int)Math.Ceiling(sorted.Count / (double)pageSize);
            if (pageIndex > totalpages)
            {
                OutputHandler.Error($"Page {pageIndex} exceeds total pages ({totalpages}).");
                return new ResultPage<SaleDetail>(null, null, null);
            }
            var items = sorted.Skip((pageIndex - 1) * pageSize).Take(pageSize).ToList();
            return new ResultPage<SaleDetail>(items, totalpages - pageIndex, pageSize);
        }
    }
}
