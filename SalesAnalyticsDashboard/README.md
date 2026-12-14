# Sales Data Analytics Dashboard (Sprint 3 - LINQ)

A console application that answers business questions about a small shop (customers, products, categories and sales) using LINQ over in-memory data. Everything is seeded at start (`Data/SeedData.cs`: 17 customers, 8 categories, 30 products, 125 sales in 2024-2025).

## Features

| Menu | Reports |
|---|---|
| Sales | filter by customer / product / category / date range / quantity / revenue amount, highest and lowest value sale, browse in pages |
| Products | by category, search by name, most expensive / cheapest, price validation, top sellers (units or revenue), never sold, one product per category |
| Customers | search, with purchases, never purchased, find by email, compare two years (both / lost / either) |
| Group Reports | revenue by category, revenue and sales count per customer, customer + year, revenue by month, lookup of one customer's sales |
| Joined Reports | full report (sale + customer + product + category), each customer with sales count (GroupJoin), left join, customers without sales |
| Analytics | summary (total revenue, average order value, highest / lowest sale, bulk-discount revenue), revenue by year, sorted report (revenue / quantity / date), sorted report in pages |
| LINQ Practice | days 29-39, every topic day is a file in `Practice/` with 5-9 small problems, run them from the menu |

## Build and run

Needs .NET 6 or later (`MaxBy` / `DistinctBy` are .NET 6).

```
dotnet run
```

## LINQ operators used

- **Filtering / quantifiers:** Where, OfType, Any, All, Contains
- **Projection / ordering:** Select, SelectMany, anonymous types, records, OrderBy, OrderByDescending, ThenBy, ThenByDescending
- **Element / conversion:** First, FirstOrDefault, Single, SingleOrDefault, DefaultIfEmpty, ToList, ToArray, ToDictionary, ToHashSet, ToLookup
- **Paging:** Skip, Take
- **Grouping:** GroupBy (simple and composite keys), ToLookup
- **Joining:** Join, GroupJoin, left outer join (GroupJoin + DefaultIfEmpty + SelectMany)
- **Aggregation:** Sum, Count, Average, Min, Max, MinBy, MaxBy, Aggregate
- **Sets:** Distinct, DistinctBy, Union, Intersect, Except, Concat
- **Custom:** MyWhere, MySelect, Page (with `yield return`)

## Design decisions and performance notes

- **Services take `Func<IReadOnlyCollection<T>>`** and keep the lists as `IEnumerable<T>`. They point at the same lists, so deferred queries see changes made to them.
- **Deferred vs immediate:** the service methods call `ToList()` before returning so the menu never re-runs a query by accident. The only deferred one is `GetSaleDetails`, and `GetSummary` materializes it once, because without that every `Sum` / `Max` / `Min` would run all the joins again (shown in `CustomLinqPractice` P6).
- **Any vs Count:** `Any()` stops at the first item, `Count() > 0` walks everything (`CustomLinqPractice` P5).
- **HashSet for membership checks** (sold product ids, buyers per year) instead of `Contains` on a list inside a `Where`. Same for `ToDictionary` when looking up prices.
- **Ordering and paging:** paging without a stable order is not reliable, so every page query has a `ThenBy` on the id.
- **Sorting cost:** `OrderBy` needs the whole sequence before it can return the first item, so filter first and sort after.
- **LINQ vs foreach:** LINQ reads better. A plain `foreach` is a little faster in a hot loop (no delegate calls, `CustomLinqPractice` P7). It is only used here to build the printed rows.
- **Func vs Expression:** the lambdas here are `Func`s (compiled code, run in memory). `Expression<Func<>>` keeps the lambda as data so a provider like EF Core can translate it to SQL. This project never needs it, `CustomLinqPractice` P4 only shows the difference.

## Known limitations / future improvements

- Not efficient on purpose, e.g. `GetCustomersWithPurchases` runs `Any` over all sales for each customer, and every report re-runs its joins on every call. Fine for 125 sales.
- `GetSalesOrderedByAmount` (older method) sorts by quantity, the revenue version is `GetSalesOrderedByRevenue`.
- `MyWhere` / `MySelect` check for a null source lazily (inside the iterator), the real LINQ checks right away.
- No tests, no persistence, data cannot be added from the menu.
- `GetPage` / `GetReportPage` show an error and return no values for a bad page number, a result type with an error message would be cleaner.
