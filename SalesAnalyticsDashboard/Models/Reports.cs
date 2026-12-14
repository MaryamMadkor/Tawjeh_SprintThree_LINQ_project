using System;
using System.Collections.Generic;
using System.Text;

namespace SalesAnalyticsDashboard.Models
{
    // these are just the shapes of the reports (dto's).. the sprint said records are fine for this
    // one joined row = one sale with the customer, product and category names already attached
    internal record SaleDetail(
        int SaleId,
        int CustomerId,
        string CustomerName,
        string ProductName,
        string CategoryName,
        int Quantity,
        decimal UnitPrice,
        decimal Total,
        DateTime SaleDate);

    internal record ProductSalesSummary(int ProductId, string ProductName, int UnitsSold, decimal Revenue);

    internal record CustomerSalesSummary(int CustomerId, string CustomerName, int SalesCount, decimal Revenue);

    internal record CategoryRevenue(string CategoryName, int SalesCount, decimal Revenue);

    internal record CustomerYearRevenue(string CustomerName, int Year, int SalesCount, decimal Revenue);

    internal record PeriodRevenue(int Year, int Month, decimal Revenue);

    // SaleId is nullable on purpose.. a customer with no sales still gets a row in a left join (with null)
    internal record CustomerSaleRow(string CustomerName, int? SaleId);

    internal record DashboardSummary(
        int SalesCount,
        int UnitsSold,
        decimal TotalRevenue,
        decimal AverageOrderValue,
        decimal HighestSale,
        decimal LowestSale,
        decimal DiscountedRevenue);
}
