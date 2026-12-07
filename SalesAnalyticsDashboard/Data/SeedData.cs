using SalesAnalyticsDashboard.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace SalesAnalyticsDashboard.Data
{
    internal static class SeedData
    {
        public static List<Category> GetCategories() => new()
    {
        new Category(1, "Electronics"),
        new Category(2, "Books"),
        new Category(3, "Clothing"),
        new Category(4, "Home & Kitchen"),
        new Category(5, "Sports & Outdoors"),
        new Category(6, "Toys & Games"),
        new Category(7, "Beauty & Personal Care"),
        new Category(8, "Automotive"),
    };

        public static List<Product> GetProducts() => new()
    {
        // Electronics (CategoryId = 1)
        new Product(1,  "Wireless Noise-Cancelling Headphones", 1, 299.99m),
        new Product(2,  "4K Ultra HD Smart TV 55\"",           1, 749.00m),
        new Product(3,  "Mechanical Keyboard RGB",             1, 129.50m),
        new Product(4,  "USB-C Hub 7-in-1",                    1, 39.99m),
        new Product(5,  "Bluetooth Portable Speaker",          1, 89.95m),

        // Books (CategoryId = 2)
        new Product(6,  "Clean Code",                          2, 42.50m),
        new Product(7,  "The Pragmatic Programmer",            2, 38.75m),
        new Product(8,  "Designing Data-Intensive Applications", 2, 54.99m),
        new Product(9,  "C# in Depth, 4th Edition",            2, 49.99m),

        // Clothing (CategoryId = 3)
        new Product(10, "Men's Classic Denim Jacket",          3, 79.99m),
        new Product(11, "Women's Running Shoes",               3, 119.00m),
        new Product(12, "Cotton Crew-Neck T-Shirt (3-pack)",   3, 24.99m),
        new Product(13, "Waterproof Hiking Boots",             3, 159.95m),

        // Home & Kitchen (CategoryId = 4)
        new Product(14, "Stainless Steel Cookware Set",        4, 189.00m),
        new Product(15, "Espresso Coffee Machine",             4, 349.00m),
        new Product(16, "Ceramic Dinner Plate Set (6pc)",      4, 64.50m),
        new Product(17, "Memory Foam Pillow (2-pack)",         4, 49.99m),

        // Sports & Outdoors (CategoryId = 5)
        new Product(18, "Yoga Mat Non-Slip",                   5, 34.99m),
        new Product(19, "Adjustable Dumbbell Set 20kg",        5, 129.00m),
        new Product(20, "Camping Tent 4-Person",               5, 219.00m),
        new Product(21, "Insulated Water Bottle 1L",           5, 29.95m),

        // Toys & Games (CategoryId = 6)
        new Product(22, "LEGO Classic Bricks 500pcs",          6, 59.99m),
        new Product(23, "Strategy Board Game: Catan",          6, 44.99m),
        new Product(24, "Remote Control Racing Car",           6, 69.99m),

        // Beauty & Personal Care (CategoryId = 7)
        new Product(25, "Vitamin C Facial Serum",              7, 34.50m),
        new Product(26, "Electric Toothbrush Rechargeable",    7, 79.99m),
        new Product(27, "Hair Dryer Ionic 2200W",              7, 99.00m),

        // Automotive (CategoryId = 8)
        new Product(28, "Dash Cam 1080p Front & Rear",         8, 149.99m),
        new Product(29, "Portable Tire Inflator",              8, 59.99m),
        new Product(30, "Car Phone Mount Magnetic",            8, 19.99m),
    };

        public static List<Customer> GetCustomers() => new()
    {
        new Customer(1,  "Ahmed Al-Farsi",      "ahmed.alfarsi@example.com"),
        new Customer(2,  "Sara Khalil",         "sara.khalil@example.com"),
        new Customer(3,  "Mohammed Hassan",     "mohammed.hassan@example.com"),
        new Customer(4,  "Layla Mahmoud",       "layla.mahmoud@example.com"),
        new Customer(5,  "Omar Ibrahim",        "omar.ibrahim@example.com"),
        new Customer(6,  "Fatima Noor",         "fatima.noor@example.com"),
        new Customer(7,  "Youssef Karim",       "youssef.karim@example.com"),
        new Customer(8,  "Nour Abdelrahman",    "nour.abdelrahman@example.com"),
        new Customer(9,  "Khaled Samir",        "khaled.samir@example.com"),
        new Customer(10, "Mariam Adel",         "mariam.adel@example.com"),
        new Customer(11, "Tariq Ziyad",         "tariq.ziyad@example.com"),
        new Customer(12, "Hana Farouk",         "hana.farouk@example.com"),
        new Customer(13, "Bilal Nasser",        "bilal.nasser@example.com"),
        new Customer(14, "Rania Saleh",         "rania.saleh@example.com"),

        // Customers 15–17 have NEVER purchased — needed for left-outer-join demos
        new Customer(15, "Samir Qasim",         "samir.qasim@example.com"),
        new Customer(16, "Dina Waleed",         "dina.waleed@example.com"),
        new Customer(17, "Jamal Hadi",          "jamal.hadi@example.com"),
    };

        /// <summary>
        /// 60+ sales spanning Jan 2024 → Dec 2025.
        /// Designed so that:
        ///   - Customer 1, 2, 3 are high-value repeat buyers
        ///   - Customer 14 has a single sale (edge case for Single/First demos)
        ///   - Some products (6, 14, 2, 15) sell well; others (30, 28) sell rarely
        ///   - Quantity varies 1–5, occasionally 10 (bulk order)
        ///   - Multiple years/months → enables grouping by year/month
        ///   - SaleDate is explicit and deterministic (no Random() so results are reproducible)
        /// </summary>
        public static List<Sale> GetSales() => new()
    {
        // ── 2024 Q1 ─────────────────────────────────────────────────────────
        new Sale(1,  1,  1,  1, new DateTime(2024, 1, 5)),
        new Sale(2,  1,  6,  2, new DateTime(2024, 1, 7)),
        new Sale(3,  2,  2,  1, new DateTime(2024, 1, 12)),
        new Sale(4,  3,  14, 1, new DateTime(2024, 1, 15)),
        new Sale(5,  4,  10, 2, new DateTime(2024, 1, 20)),
        new Sale(6,  5,  19, 1, new DateTime(2024, 1, 22)),
        new Sale(7,  6,  7,  1, new DateTime(2024, 1, 28)),
        new Sale(8,  2,  11, 1, new DateTime(2024, 2, 2)),
        new Sale(9,  7,  23, 1, new DateTime(2024, 2, 5)),
        new Sale(10, 1,  15, 1, new DateTime(2024, 2, 10)),
        new Sale(11, 8,  25, 2, new DateTime(2024, 2, 14)),
        new Sale(12, 3,  18, 1, new DateTime(2024, 2, 18)),
        new Sale(13, 9,  3,  1, new DateTime(2024, 2, 22)),
        new Sale(14, 4,  16, 1, new DateTime(2024, 3, 1)),
        new Sale(15, 2,  8,  1, new DateTime(2024, 3, 5)),
        new Sale(16, 10, 27, 1, new DateTime(2024, 3, 9)),
        new Sale(17, 1,  2,  1, new DateTime(2024, 3, 15)),
        new Sale(18, 5,  22, 1, new DateTime(2024, 3, 20)),
        new Sale(19, 6,  9,  1, new DateTime(2024, 3, 25)),
        new Sale(20, 3,  20, 1, new DateTime(2024, 3, 30)),

        // ── 2024 Q2 ─────────────────────────────────────────────────────────
        new Sale(21, 2,  14, 1, new DateTime(2024, 4, 3)),
        new Sale(22, 7,  5,  2, new DateTime(2024, 4, 8)),
        new Sale(23, 1,  19, 1, new DateTime(2024, 4, 12)),
        new Sale(24, 8,  12, 3, new DateTime(2024, 4, 18)),
        new Sale(25, 4,  24, 1, new DateTime(2024, 4, 22)),
        new Sale(26, 9,  6,  1, new DateTime(2024, 4, 28)),
        new Sale(27, 2,  2,  1, new DateTime(2024, 5, 4)),
        new Sale(28, 5,  17, 2, new DateTime(2024, 5, 9)),
        new Sale(29, 10, 30, 1, new DateTime(2024, 5, 14)),
        new Sale(30, 1,  1,  1, new DateTime(2024, 5, 20)),
        new Sale(31, 3,  11, 1, new DateTime(2024, 5, 25)),
        new Sale(32, 6,  21, 1, new DateTime(2024, 6, 2)),
        new Sale(33, 2,  15, 1, new DateTime(2024, 6, 7)),
        new Sale(34, 7,  4,  2, new DateTime(2024, 6, 12)),
        new Sale(35, 8,  26, 1, new DateTime(2024, 6, 18)),
        new Sale(36, 1,  14, 1, new DateTime(2024, 6, 24)),
        new Sale(37, 4,  13, 1, new DateTime(2024, 6, 29)),

        // ── 2024 Q3 ─────────────────────────────────────────────────────────
        new Sale(38, 3,  2,  1, new DateTime(2024, 7, 5)),
        new Sale(39, 5,  8,  1, new DateTime(2024, 7, 11)),
        new Sale(40, 9,  23, 1, new DateTime(2024, 7, 16)),
        new Sale(41, 2,  19, 1, new DateTime(2024, 7, 21)),
        new Sale(42, 10, 29, 2, new DateTime(2024, 7, 27)),
        new Sale(43, 1,  3,  1, new DateTime(2024, 8, 3)),
        new Sale(44, 6,  16, 1, new DateTime(2024, 8, 9)),
        new Sale(45, 7,  1,  1, new DateTime(2024, 8, 14)),
        new Sale(46, 8,  18, 1, new DateTime(2024, 8, 20)),
        new Sale(47, 4,  15, 1, new DateTime(2024, 8, 26)),
        new Sale(48, 2,  9,  1, new DateTime(2024, 9, 1)),
        new Sale(49, 3,  21, 2, new DateTime(2024, 9, 7)),
        new Sale(50, 5,  10, 1, new DateTime(2024, 9, 13)),
        new Sale(51, 1,  14, 1, new DateTime(2024, 9, 19)),
        new Sale(52, 9,  6,  1, new DateTime(2024, 9, 25)),

        // ── 2024 Q4 (holiday spike) ─────────────────────────────────────────
        new Sale(53, 2,  2,  1, new DateTime(2024, 10, 4)),
        new Sale(54, 6,  11, 1, new DateTime(2024, 10, 10)),
        new Sale(55, 7,  25, 2, new DateTime(2024, 10, 16)),
        new Sale(56, 1,  15, 1, new DateTime(2024, 10, 22)),
        new Sale(57, 3,  19, 1, new DateTime(2024, 10, 28)),
        new Sale(58, 8,  12, 4, new DateTime(2024, 11, 3)),
        new Sale(59, 10, 3,  1, new DateTime(2024, 11, 9)),
        new Sale(60, 2,  14, 1, new DateTime(2024, 11, 15)),
        new Sale(61, 5,  7,  1, new DateTime(2024, 11, 21)),
        new Sale(62, 4,  16, 2, new DateTime(2024, 11, 27)),
        new Sale(63, 1,  2,  1, new DateTime(2024, 12, 2)),
        new Sale(64, 9,  22, 1, new DateTime(2024, 12, 8)),
        new Sale(65, 2,  10, 3, new DateTime(2024, 12, 14)),
        new Sale(66, 6,  18, 1, new DateTime(2024, 12, 20)),
        new Sale(67, 7,  4,  1, new DateTime(2024, 12, 24)),

        // ── 2025 Q1 ─────────────────────────────────────────────────────────
        new Sale(68, 1,  15, 1, new DateTime(2025, 1, 6)),
        new Sale(69, 3,  2,  1, new DateTime(2025, 1, 11)),
        new Sale(70, 2,  6,  2, new DateTime(2025, 1, 17)),
        new Sale(71, 8,  23, 1, new DateTime(2025, 1, 23)),
        new Sale(72, 5,  12, 3, new DateTime(2025, 1, 29)),
        new Sale(73, 10, 28, 1, new DateTime(2025, 2, 4)),
        new Sale(74, 7,  14, 1, new DateTime(2025, 2, 10)),
        new Sale(75, 1,  19, 1, new DateTime(2025, 2, 16)),
        new Sale(76, 4,  8,  1, new DateTime(2025, 2, 22)),
        new Sale(77, 9,  24, 1, new DateTime(2025, 2, 28)),
        new Sale(78, 2,  2,  1, new DateTime(2025, 3, 6)),
        new Sale(79, 6,  11, 2, new DateTime(2025, 3, 12)),
        new Sale(80, 3,  17, 1, new DateTime(2025, 3, 18)),
        new Sale(81, 7,  1,  1, new DateTime(2025, 3, 24)),
        new Sale(82, 5,  20, 1, new DateTime(2025, 3, 30)),

        // ── 2025 Q2 ─────────────────────────────────────────────────────────
        new Sale(83, 1,  14, 1, new DateTime(2025, 4, 5)),
        new Sale(84, 8,  9,  1, new DateTime(2025, 4, 11)),
        new Sale(85, 2,  15, 1, new DateTime(2025, 4, 17)),
        new Sale(86, 10, 3,  1, new DateTime(2025, 4, 23)),
        new Sale(87, 4,  22, 1, new DateTime(2025, 4, 29)),
        new Sale(88, 7,  25, 2, new DateTime(2025, 5, 5)),
        new Sale(89, 3,  2,  1, new DateTime(2025, 5, 11)),
        new Sale(90, 1,  6,  1, new DateTime(2025, 5, 17)),
        new Sale(91, 6,  13, 1, new DateTime(2025, 5, 23)),
        new Sale(92, 5,  16, 1, new DateTime(2025, 5, 29)),
        new Sale(93, 2,  19, 1, new DateTime(2025, 6, 4)),
        new Sale(94, 9,  7,  1, new DateTime(2025, 6, 10)),
        new Sale(95, 8,  10, 2, new DateTime(2025, 6, 16)),
        new Sale(96, 4,  27, 1, new DateTime(2025, 6, 22)),
        new Sale(97, 1,  15, 1, new DateTime(2025, 6, 28)),

        // ── 2025 Q3 ─────────────────────────────────────────────────────────
        new Sale(98,  3,  1,  1, new DateTime(2025, 7, 4)),
        new Sale(99,  7,  14, 1, new DateTime(2025, 7, 10)),
        new Sale(100, 2,  5,  2, new DateTime(2025, 7, 16)),
        new Sale(101, 6,  21, 1, new DateTime(2025, 7, 22)),
        new Sale(102, 10, 8,  1, new DateTime(2025, 7, 28)),
        new Sale(103, 1,  2,  1, new DateTime(2025, 8, 3)),
        new Sale(104, 5,  11, 1, new DateTime(2025, 8, 9)),
        new Sale(105, 8,  23, 1, new DateTime(2025, 8, 15)),
        new Sale(106, 4,  18, 1, new DateTime(2025, 8, 21)),
        new Sale(107, 2,  15, 1, new DateTime(2025, 8, 27)),
        new Sale(108, 9,  3,  1, new DateTime(2025, 9, 2)),
        new Sale(109, 3,  19, 2, new DateTime(2025, 9, 8)),
        new Sale(110, 7,  6,  1, new DateTime(2025, 9, 14)),
        new Sale(111, 1,  14, 1, new DateTime(2025, 9, 20)),
        new Sale(112, 6,  16, 1, new DateTime(2025, 9, 26)),

        // ── 2025 Q4 (sparse — mid-sprint, only through Nov) ─────────────────
        new Sale(113, 2,  2,  1, new DateTime(2025, 10, 2)),
        new Sale(114, 8,  10, 3, new DateTime(2025, 10, 8)),
        new Sale(115, 1,  15, 1, new DateTime(2025, 10, 14)),
        new Sale(116, 5,  12, 2, new DateTime(2025, 10, 20)),
        new Sale(117, 3,  8,  1, new DateTime(2025, 10, 26)),
        new Sale(118, 7,  25, 1, new DateTime(2025, 11, 1)),
        new Sale(119, 9,  22, 1, new DateTime(2025, 11, 7)),
        new Sale(120, 4,  14, 1, new DateTime(2025, 11, 13)),
        new Sale(121, 2,  6,  1, new DateTime(2025, 11, 19)),
        new Sale(122, 10, 1,  1, new DateTime(2025, 11, 25)),

        // ── Edge cases ──────────────────────────────────────────────────────
        // Single bulk purchase by customer 14 (only sale for this customer)
        new Sale(123, 14, 14, 5, new DateTime(2025, 11, 28)),

        // A very large order (for Max/aggregate demos)
        new Sale(124, 1,  2,  3, new DateTime(2025, 11, 29)),

        // A very small order (for Min demos)
        new Sale(125, 12, 30, 1, new DateTime(2025, 12, 1)),
    };
    }
}
