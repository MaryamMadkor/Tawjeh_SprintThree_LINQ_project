using SalesAnalyticsDashboard.Data;
using SalesAnalyticsDashboard.Services;
using SalesAnalyticsDashboard.UI;

// data first.. everything else only reads from it
var data = new InMemoryData(SeedData.GetSales(), SeedData.GetCategories(), SeedData.GetProducts(), SeedData.GetCustomers());

// services.. each one gets the lists it needs through the data's getters
var salesService = new SalesQueryService(data.GetSales, data.GetProducts, data.GetCustomers, data.GetCategories);
var productService = new ProductQueryService(data.GetProducts, data.GetCategories, data.GetSales);
var customerService = new CustomerQueryService(data.GetCustomers, data.GetSales, data.GetProducts);
var joinService = new JoinService(data.GetSales, data.GetProducts, data.GetCustomers, data.GetCategories);
// grouping and analytics start from the joined details so they need the join service
var groupingService = new GroupingService(joinService);
var analyticsService = new AnalyticsService(joinService);

var menu = new DashboardMenu(salesService, productService, customerService, groupingService, joinService, analyticsService);
menu.Run();
