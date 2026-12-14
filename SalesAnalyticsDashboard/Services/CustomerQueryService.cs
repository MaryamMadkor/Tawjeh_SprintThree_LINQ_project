using SalesAnalyticsDashboard.Models;
using SalesAnalyticsDashboard.UI;
using System;
using System.Collections.Generic;
using System.Text;

namespace SalesAnalyticsDashboard.Services
{
    internal class CustomerQueryService
    {
        private IEnumerable<Customer> _customerList;
        private IEnumerable<Sale> _saleList;
        private IEnumerable<Product> _productList;
        public CustomerQueryService(Func<IReadOnlyCollection<Customer>> customerlist, Func<IReadOnlyCollection<Sale>> salelist, Func<IReadOnlyCollection<Product>> productlist)
        {
            _customerList = customerlist();
            _saleList = salelist();
            _productList = productlist();
        }

        // filter
        public IEnumerable<Customer> GetCustomersByNameLike(string nameLike)
        {
            if(nameLike == null) { OutputHandler.Error("Invalid in"); return Enumerable.Empty<Customer>(); }
            return _customerList.Where(c => c.Name.Contains(nameLike, StringComparison.OrdinalIgnoreCase)).ToList();

        }
        // Any stops at the first match so its cheaper than Count() > 0
        // not efficient though.. it walks the sales again for every customer.. fine for 125 sales
        public IEnumerable<Customer> GetCustomersWithPurchases()
        {
            return _customerList.Where(c => _saleList.Any(s => s.CustomerId == c.Id)).ToList();
        }
        public Customer? GetCustomerById(int id) => _customerList.SingleOrDefault(c => c.Id == id);
        public Customer? GetCustomerByEmail(string email)
        {
            return _customerList.FirstOrDefault(c => c.Email.Equals(email, StringComparison.OrdinalIgnoreCase));
        }
        public bool EmailExists(string email) => _customerList.Select(c => c.Email.ToLower()).Contains(email.ToLower()); 
        // Intersect
        public IEnumerable<Customer> GetCustomersWhoBoughtInBothYears(int year1, int year2)
        {
            // ToHashSet here on purpose.. an Intersect left as is would run again for every customer in IdsToCustomers (multiple enumeration)
            var ids = GetBuyerIds(year1).Intersect(GetBuyerIds(year2)).ToHashSet();
            return IdsToCustomers(ids);
        }
        // Except: bought in the first year but not in the second
        public IEnumerable<Customer> GetCustomersLostBetween(int fromYear, int toYear)
        {
            var ids = GetBuyerIds(fromYear).Except(GetBuyerIds(toYear)).ToHashSet();
            return IdsToCustomers(ids);
        }
        // Union: bought in either year, no duplicates
        public IEnumerable<Customer> GetCustomersWhoBoughtInEitherYear(int year1, int year2)
        {
            var ids = GetBuyerIds(year1).Union(GetBuyerIds(year2)).ToHashSet();
            return IdsToCustomers(ids);
        }
        public IEnumerable<Customer> GetCustomersOrderedByName() => _customerList.OrderBy(c => c.Name).ToList();
        public IEnumerable<Customer> GetCustomersOrderedByTotalSalePrice()
        {
            var customers = from sale in _saleList
                      join customer in _customerList
                        on sale.CustomerId equals customer.Id
                      join product in _productList
                        on sale.ProductId equals product.Id
                      orderby product.Price * sale.Quantity
                      select customer;
            return customers; // do the grouping in the front end.. @$#
        }
        public IEnumerable<Customer> GetCustomersRevenue()
        {
            // 
            return _customerList;
        }
        public int GetTotalPageCount(int pageSize)
        {
            if (pageSize <= 0) return 0;
            return (int)Math.Ceiling(_customerList.Count() / (double)pageSize);
        }
        public ResultPage<Customer> GetPage(int pageIndex, int pageSize)
        {
            if (pageIndex < 0) { OutputHandler.Error("Invalid input."); return new ResultPage<Customer>(null, null, null); }
            var totalpages = GetTotalPageCount(pageSize);
            if (pageIndex > totalpages)
            {
                OutputHandler.Error($"Page {pageIndex} exceeds total pages ({totalpages}).");
                return new ResultPage<Customer>(null, null, null);
            }
            var resultItems = _customerList
                .OrderBy(s => s.Name)
                .Skip((pageIndex - 1) * pageSize)
                .Take(pageSize)
                .ToList();
            return new ResultPage<Customer>(resultItems, (totalpages - pageIndex), pageSize);
        }
        private HashSet<int> GetBuyerIds(int year)
        {
            return _saleList.Where(s => s.SaleDate.Year == year).Select(s => s.CustomerId).ToHashSet();
        }
        private IEnumerable<Customer> IdsToCustomers(HashSet<int> ids)
        {
            return _customerList.Where(c => ids.Contains(c.Id)).ToList();
        }
    }
}
