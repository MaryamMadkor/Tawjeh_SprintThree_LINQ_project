using SalesAnalyticsDashboard.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace SalesAnalyticsDashboard.Data
{
    internal class InMemoryData<T> 
    {
        public List<Sale> Sales { get; set; } = new();
        public List<Category> Categories { get; set; } = new();
        public List<Product> Products { get; set; } = new();
        public List<Customer> Customers { get; set; } = new();
        // normal CRUD
        // we don't need to delete for now its just statistics.. and we don't need to add.. it should just take data from SeedData file maybe and then just presents them for the services as is
        // so just read for now?
        // then it should have a constructor that takes in the dataSeed?...probably
        public InMemoryData(List<Sale> sales, List<Category> categories, List<Product> products, List<Customer> customers)
        {
            Sales = sales; 
            Categories = categories;
            Products = products;
            Customers = customers;
        }
        public IReadOnlyCollection<Sale> GetSales() => Sales;
        public IReadOnlyCollection<Category> GetCategories() => Categories;
        public IReadOnlyCollection<Product> GetProducts() => Products;
        public IReadOnlyCollection<Customer> GetCustomers() => Customers;

    }
}
