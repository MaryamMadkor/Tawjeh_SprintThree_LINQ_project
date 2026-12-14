using SalesAnalyticsDashboard.Models;
using SalesAnalyticsDashboard.Practice;
using SalesAnalyticsDashboard.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace SalesAnalyticsDashboard.UI
{
    internal class DashboardMenu
    {
        private readonly SalesQueryService _salesS;
        private readonly ProductQueryService _prodS;
        private readonly CustomerQueryService _custS;
        private readonly GroupingService _groupS;
        private readonly JoinService _joinS;
        private readonly AnalyticsService _analyticsS;
        public DashboardMenu(SalesQueryService salesS, ProductQueryService prodS, CustomerQueryService custS,
            GroupingService groupS, JoinService joinS, AnalyticsService analyticsS)
        {
            _salesS = salesS; _prodS = prodS; _custS = custS;
            _groupS = groupS; _joinS = joinS; _analyticsS = analyticsS;
        }

        public void Run()
        {
            while (true)
            {
                OutputHandler.Header("Sales Analytics Dashboard");
                OutputHandler.Line("1. Sales\n2. Products\n3. Customers\n4. Group Reports\n5. Joined Reports\n6. Analytics & Sorted Reports\n7. LINQ Practice (days 29-39)\n0. Exit");
                switch (InputHandler.ReadInt("> "))
                {
                    case 1: SalesMenu(); break;
                    case 2: ProductMenu(); break;
                    case 3: CustomerMenu(); break;
                    case 4: GroupMenu(); break;
                    case 5: JoinMenu(); break;
                    case 6: AnalyticsMenu(); break;
                    case 7: PracticeRunner.RunMenu(); break;
                    case 0: OutputHandler.Notify("Goodbye."); return;
                    default: OutputHandler.Warn("Unknown option."); break;
                }
            }
        }

        // ---------------- sales ----------------
        private void SalesMenu()
        {
            while (true)
            {
                OutputHandler.Header("Sales");
                OutputHandler.Line("1. By Customer Id\n2. By Product Id\n3. By Category Id\n4. By Date Range\n5. By Quantity\n6. Above A Revenue Amount\n7. Highest & Lowest Value Sale\n8. Browse Pages\n0. Back");
                switch (InputHandler.ReadInt("> "))
                {
                    case 1: PrintSales(_salesS.GetSalesByCutomer(InputHandler.ReadInt("Customer Id: "))); break;
                    case 2: PrintSales(_salesS.GetSalesByProduct(InputHandler.ReadInt("Product Id: "))); break;
                    case 3: PrintSales(_salesS.GetSalesByCategory(InputHandler.ReadInt("Category Id: "))); break;
                    case 4:
                        var fromDate = InputHandler.ReadDate("From (yyyy-mm-dd): ");
                        var toDate = InputHandler.ReadDate("To (yyyy-mm-dd): ");
                        PrintSales(_salesS.GetSalesByDateRange(fromDate, toDate));
                        break;
                    case 5: SalesByQuantity(); break;
                    case 6: PrintSales(_salesS.GetSalesAboveAmount((decimal)InputHandler.ReadDouble("Amount: "))); break;
                    case 7:
                        OutputHandler.Notify("Highest value sale:");
                        PrintSales(AsList(_salesS.GetHighestValueSale()));
                        OutputHandler.Notify("Lowest value sale:");
                        PrintSales(AsList(_salesS.GetLowestValueSale()));
                        break;
                    case 8: BrowsePages(); break;
                    case 0: return;
                    default: OutputHandler.Warn("Unknown option."); break;
                }
            }
        }
        private void SalesByQuantity()
        {
            int quantity = InputHandler.ReadInt("Quantity: ");
            OutputHandler.Line("  1. Greater than   2. Less than   3. Equal to");
            bool? mode = InputHandler.ReadIntInRange("> ", 1, 3) switch
            {
                1 => true,
                2 => false,
                _ => null
            };
            PrintSales(_salesS.GetSalesRelativeToQuantity(quantity, mode));
        }
        private void BrowsePages()
        {
            int pageSize = InputHandler.ReadIntInRange("Page size (1-50): ", 1, 50);
            OutputHandler.Notify($"{_salesS.GetTotalPageCount(pageSize)} page(s) in total.");
            while (true)
            {
                int page = InputHandler.ReadInt("Page number (0 to stop): ");
                if (page == 0) return;
                var result = _salesS.GetPage(page, pageSize);
                if (result.Values == null) continue; // the service already printed the error
                OutputHandler.Header($"Page {page} - {result.remainingPages} page(s) left");
                PrintSales(result.Values);
            }
        }

        // ---------------- products ----------------
        private void ProductMenu()
        {
            while (true)
            {
                OutputHandler.Header("Products");
                OutputHandler.Line("1. By Category Id\n2. Search By Name (empty = all)\n3. Most Expensive & Cheapest\n4. Are All Prices Valid?\n5. Top Selling (units)\n6. Top Selling (revenue)\n7. Never Sold\n0. Back");
                switch (InputHandler.ReadInt("> "))
                {
                    case 1: PrintProducts(_prodS.GetProductsByCategory(InputHandler.ReadInt("Category Id: "))); break;
                    case 2: PrintProducts(_prodS.SearchProductsByName(InputHandler.ReadString("Keyword: "))); break;
                    case 3:
                        var priciest = _prodS.GetMostExpensiveProduct();
                        var cheapest = _prodS.GetCheapestProduct();
                        var pair = new List<Product>();
                        if (priciest != null) pair.Add(priciest);
                        if (cheapest != null) pair.Add(cheapest);
                        PrintProducts(pair);
                        break;
                    case 4:
                        if (_prodS.AllPricesValid()) OutputHandler.Success("Every product has a price above 0.");
                        else OutputHandler.Warn("Some product has an invalid price.");
                        break;
                    case 5: PrintTopProducts(_prodS.GetTopSellingProducts(InputHandler.ReadIntInRange("How many (1-30): ", 1, 30))); break;
                    case 6: PrintTopProducts(_prodS.GetTopSellingProducts(InputHandler.ReadIntInRange("How many (1-30): ", 1, 30), true)); break;
                    case 7: PrintProducts(_prodS.GetProductsNeverSold()); break;
                    case 0: return;
                    default: OutputHandler.Warn("Unknown option."); break;
                }
            }
        }

        // ---------------- customers ----------------
        private void CustomerMenu()
        {
            while (true)
            {
                OutputHandler.Header("Customers");
                OutputHandler.Line("1. Search By Name (empty = all)\n2. With Purchases\n3. Never Purchased\n4. Find By Email\n5. Compare Two Years\n0. Back");
                switch (InputHandler.ReadInt("> "))
                {
                    case 1: PrintCustomers(_custS.GetCustomersByNameLike(InputHandler.ReadString("Keyword: "))); break;
                    case 2: PrintCustomers(_custS.GetCustomersWithPurchases()); break;
                    case 3: PrintCustomers(_joinS.GetCustomersWithoutSales()); break;
                    case 4:
                        var found = _custS.GetCustomerByEmail(InputHandler.ReadString("Email: "));
                        if (found == null) OutputHandler.Warn("No customer with this email.");
                        else PrintCustomers(new List<Customer> { found });
                        break;
                    case 5: CompareYears(); break;
                    case 0: return;
                    default: OutputHandler.Warn("Unknown option."); break;
                }
            }
        }
        private void CompareYears()
        {
            int y1 = InputHandler.ReadInt("First year: ");
            int y2 = InputHandler.ReadInt("Second year: ");
            OutputHandler.Notify($"Bought in both {y1} and {y2}:");
            PrintCustomers(_custS.GetCustomersWhoBoughtInBothYears(y1, y2));
            OutputHandler.Notify($"Bought in {y1} but not in {y2}:");
            PrintCustomers(_custS.GetCustomersLostBetween(y1, y2));
            OutputHandler.Notify($"Bought in either year:");
            PrintCustomers(_custS.GetCustomersWhoBoughtInEitherYear(y1, y2));
        }

        // ---------------- grouping ----------------
        private void GroupMenu()
        {
            while (true)
            {
                OutputHandler.Header("Group Reports");
                OutputHandler.Line("1. Revenue By Category\n2. Revenue Per Customer\n3. Sales Count Per Customer\n4. Revenue By Customer And Year\n5. Revenue By Month\n6. One Customer's Sales (lookup)\n0. Back");
                switch (InputHandler.ReadInt("> "))
                {
                    case 1:
                        var cats = new List<string[]>();
                        foreach (var c in _groupS.GetRevenueByCategory())
                            cats.Add(new[] { c.CategoryName, c.SalesCount.ToString(), c.Revenue.ToString("N2") });
                        OutputHandler.Table(new[] { "Category", "Sales", "Revenue" }, cats);
                        break;
                    case 2: PrintCustomerSummaries(_groupS.GetRevenuePerCustomer()); break;
                    case 3: PrintCustomerSummaries(_groupS.GetSalesCountPerCustomer()); break;
                    case 4:
                        var cy = new List<string[]>();
                        foreach (var x in _groupS.GetRevenueByCustomerAndYear())
                            cy.Add(new[] { x.CustomerName, x.Year.ToString(), x.SalesCount.ToString(), x.Revenue.ToString("N2") });
                        OutputHandler.Table(new[] { "Customer", "Year", "Sales", "Revenue" }, cy);
                        break;
                    case 5:
                        var months = new List<string[]>();
                        foreach (var m in _groupS.GetRevenueByMonth())
                            months.Add(new[] { $"{m.Year}-{m.Month:00}", m.Revenue.ToString("N2") });
                        OutputHandler.Table(new[] { "Month", "Revenue" }, months);
                        break;
                    case 6:
                        // the lookup is built again on every call.. fine for now
                        var lookup = _groupS.GetSalesLookupByCustomer();
                        PrintDetails(lookup[InputHandler.ReadInt("Customer Id: ")]);
                        break;
                    case 0: return;
                    default: OutputHandler.Warn("Unknown option."); break;
                }
            }
        }

        // ---------------- joins ----------------
        private void JoinMenu()
        {
            while (true)
            {
                OutputHandler.Header("Joined Reports");
                OutputHandler.Line("1. Full Report (sale + customer + product + category)\n2. Each Customer With Sales Count & Revenue (GroupJoin)\n3. Customers Left Join Sales\n4. Customers Without Sales\n0. Back");
                switch (InputHandler.ReadInt("> "))
                {
                    case 1: PrintDetails(_joinS.GetSaleDetails().Take(InputHandler.ReadIntInRange("How many rows (1-200): ", 1, 200))); break;
                    case 2: PrintCustomerSummaries(_joinS.GetCustomerSalesSummaries()); break;
                    case 3:
                        var rows = new List<string[]>();
                        foreach (var r in _joinS.GetCustomerSaleRowsLeftJoin().Take(InputHandler.ReadIntInRange("How many rows (1-200): ", 1, 200)))
                            rows.Add(new[] { r.CustomerName, r.SaleId == null ? "-" : r.SaleId.ToString() });
                        OutputHandler.Table(new[] { "Customer", "Sale Id" }, rows);
                        break;
                    case 4: PrintCustomers(_joinS.GetCustomersWithoutSales()); break;
                    case 0: return;
                    default: OutputHandler.Warn("Unknown option."); break;
                }
            }
        }

        // ---------------- analytics ----------------
        private void AnalyticsMenu()
        {
            while (true)
            {
                OutputHandler.Header("Analytics & Sorted Reports");
                OutputHandler.Line("1. Summary\n2. Revenue By Year\n3. Sorted Report\n4. Sorted Report In Pages\n0. Back");
                switch (InputHandler.ReadInt("> "))
                {
                    case 1: ShowSummary(); break;
                    case 2:
                        var years = new List<string[]>();
                        foreach (var y in _analyticsS.GetRevenueByYear())
                            years.Add(new[] { y.Year.ToString(), y.Revenue.ToString("N2") });
                        OutputHandler.Table(new[] { "Year", "Revenue" }, years);
                        break;
                    case 3:
                        var sortBy = AskSortBy();
                        PrintDetails(_analyticsS.GetSortedReport(sortBy).Take(InputHandler.ReadIntInRange("How many rows (1-200): ", 1, 200)));
                        break;
                    case 4: ReportPages(); break;
                    case 0: return;
                    default: OutputHandler.Warn("Unknown option."); break;
                }
            }
        }
        private void ShowSummary()
        {
            var s = _analyticsS.GetSummary();
            if (s.SalesCount == 0) { OutputHandler.Warn("No sales to summarize."); return; }
            OutputHandler.KeyValue(new List<(string Key, string Value)>
            {
                ("Sales", s.SalesCount.ToString()),
                ("Units Sold", s.UnitsSold.ToString()),
                ("Total Revenue", s.TotalRevenue.ToString("N2")),
                ("Average Order Value", s.AverageOrderValue.ToString("N2")),
                ("Highest Sale", s.HighestSale.ToString("N2")),
                ("Lowest Sale", s.LowestSale.ToString("N2")),
                ("Revenue After Bulk Discount", s.DiscountedRevenue.ToString("N2")),
            });
        }
        private string AskSortBy()
        {
            OutputHandler.Line("  1. Revenue   2. Quantity   3. Date");
            return InputHandler.ReadIntInRange("> ", 1, 3) switch
            {
                1 => "revenue",
                2 => "quantity",
                _ => "date"
            };
        }
        private void ReportPages()
        {
            var sortBy = AskSortBy();
            int pageSize = InputHandler.ReadIntInRange("Page size (1-50): ", 1, 50);
            while (true)
            {
                int page = InputHandler.ReadInt("Page number (0 to stop): ");
                if (page == 0) return;
                var result = _analyticsS.GetReportPage(sortBy, page, pageSize);
                if (result.Values == null) continue;
                OutputHandler.Header($"Page {page} - {result.remainingPages} page(s) left");
                PrintDetails(result.Values);
            }
        }
        // helpers... maybe should be in ui output handler? not now
        private static List<Sale> AsList(Sale? sale)
        {
            var list = new List<Sale>();
            if (sale != null) list.Add(sale);
            return list;
        }
        private void PrintSales(IEnumerable<Sale> sales)
        {
            var rows = new List<string[]>();
            foreach (var s in sales)
                rows.Add(new[] { s.Id.ToString(), s.CustomerId.ToString(), s.ProductId.ToString(), s.Quantity.ToString(), s.SaleDate.ToString("yyyy-MM-dd") });
            OutputHandler.Table(new[] { "Id", "CustomerId", "ProductId", "Qty", "Date" }, rows);
            if (rows.Count > 0) OutputHandler.Notify($"{rows.Count} sale(s).");
        }
        private void PrintDetails(IEnumerable<SaleDetail> details)
        {
            var rows = new List<string[]>();
            foreach (var d in details)
                rows.Add(new[] { d.SaleId.ToString(), d.CustomerName, d.ProductName, d.CategoryName, d.Quantity.ToString(), d.UnitPrice.ToString("N2"), d.Total.ToString("N2"), d.SaleDate.ToString("yyyy-MM-dd") });
            OutputHandler.Table(new[] { "Sale", "Customer", "Product", "Category", "Qty", "Price", "Total", "Date" }, rows);
            if (rows.Count > 0) OutputHandler.Notify($"{rows.Count} row(s).");
        }
        private void PrintProducts(IEnumerable<Product> products)
        {
            var rows = new List<string[]>();
            foreach (var p in products)
                rows.Add(new[] { p.Id.ToString(), p.Name, p.CategoryId.ToString(), p.Price.ToString("N2") });
            OutputHandler.Table(new[] { "Id", "Name", "Category", "Price" }, rows);
        }
        private void PrintTopProducts(IEnumerable<ProductSalesSummary> products)
        {
            var rows = new List<string[]>();
            foreach (var p in products)
                rows.Add(new[] { p.ProductId.ToString(), p.ProductName, p.UnitsSold.ToString(), p.Revenue.ToString("N2") });
            OutputHandler.Table(new[] { "Id", "Product", "Units Sold", "Revenue" }, rows);
        }
        private void PrintCustomers(IEnumerable<Customer> customers)
        {
            var rows = new List<string[]>();
            foreach (var c in customers)
                rows.Add(new[] { c.Id.ToString(), c.Name, c.Email });
            OutputHandler.Table(new[] { "Id", "Name", "Email" }, rows);
        }
        private void PrintCustomerSummaries(IEnumerable<CustomerSalesSummary> summaries)
        {
            var rows = new List<string[]>();
            foreach (var s in summaries)
                rows.Add(new[] { s.CustomerId.ToString(), s.CustomerName, s.SalesCount.ToString(), s.Revenue.ToString("N2") });
            OutputHandler.Table(new[] { "Id", "Customer", "Sales", "Revenue" }, rows);
        }
    }
}
