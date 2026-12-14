using SalesAnalyticsDashboard.Data;
using SalesAnalyticsDashboard.UI;
using System.Diagnostics;
using System.Linq.Expressions;

namespace SalesAnalyticsDashboard.Practice
{
    // day 39: custom operators, yield return, Func vs Expression, and the common pitfalls
    internal static class CustomLinqPractice
    {
        // an iterator by hand.. it prints so we can SEE when each item is produced
        private static IEnumerable<int> NumbersWithNoise()
        {
            for (int i = 1; i <= 3; i++)
            {
                OutputHandler.Line($"      (producing {i})");
                yield return i;
            }
        }

        public static void Run()
        {
            OutputHandler.Header("Day 39 - Custom LINQ and Pitfalls");
            var sales = SeedData.GetSales();

            // P1: our own MyWhere + MySelect + Page chained together
            var ids = sales.MyWhere(s => s.Quantity >= 3).MySelect(s => s.Id).Page(1, 5).ToList();
            OutputHandler.Line($"P1: sales with quantity 3 or more (first page of 5) -> {string.Join(", ", ids)}");

            // P2: yield return is lazy.. watch the producing lines come out between the consuming ones
            OutputHandler.Line("P2: looping over the iterator:");
            foreach (var n in NumbersWithNoise())
                OutputHandler.Line($"      consuming {n}");

            // P3: and calling it without looping does nothing at all
            var notRunYet = NumbersWithNoise();
            OutputHandler.Line("P3: iterator created, no 'producing' line was printed because nobody asked for items yet");

            // P4: Func vs Expression<Func>
            // Func is compiled code, a black box.. Expression is the same lambda kept as DATA that can be read
            // (that's how ef core reads a Where and turns it into sql)
            Func<int, bool> asFunc = n => n > 3;
            Expression<Func<int, bool>> asExpression = n => n > 3;
            OutputHandler.Line($"P4: the expression body is '{asExpression.Body}' | calling it compiled: {asExpression.Compile()(5)} | calling the func: {asFunc(5)}");

            // P5: Any vs Count > 0.. Any stops at the first item, Count goes through everything
            int calls = 0;
            var anyQuery = sales.Where(s => { calls++; return true; });
            var anyResult = anyQuery.Any();
            var anyCalls = calls;
            calls = 0;
            var countResult = anyQuery.Count() > 0;
            OutputHandler.Line($"P5: Any checked {anyCalls} item(s), Count checked {calls} item(s)");

            // P6: multiple enumeration and the fix
            int evaluations = 0;
            var expensive = sales.Where(s => { evaluations++; return s.Quantity > 1; });
            var c1 = expensive.Count();
            var c2 = expensive.Max(s => s.Quantity);
            var c3 = expensive.Sum(s => s.Quantity);
            var wasted = evaluations;
            evaluations = 0;
            var once = expensive.ToList();
            var d1 = once.Count;
            var d2 = once.Max(s => s.Quantity);
            var d3 = once.Sum(s => s.Quantity);
            OutputHandler.Line($"P6: three queries on the lazy version evaluated {wasted} items, with one ToList only {evaluations}");

            // P7: LINQ vs foreach on a big range.. same answer, check the time
            // linq reads better, foreach is usually a bit faster because there are no delegate calls.. i would use linq unless it is a hot loop
            var range = Enumerable.Range(1, 1_000_000).ToList();
            var watch = Stopwatch.StartNew();
            long linqSum = range.Where(n => n % 2 == 0).Sum(n => (long)n);
            var linqMs = watch.ElapsedMilliseconds;
            watch.Restart();
            long loopSum = 0;
            foreach (var n in range) if (n % 2 == 0) loopSum += n;
            var loopMs = watch.ElapsedMilliseconds;
            OutputHandler.Line($"P7: linq {linqSum} in {linqMs}ms | foreach {loopSum} in {loopMs}ms");

            // P8: the cost of sorting.. OrderBy has to see ALL the items before it can give the first one, so don't sort what you will filter later
            OutputHandler.Line("P8: filter first, then sort: sales.Where(...).OrderBy(...) is cheaper than sales.OrderBy(...).Where(...)");
        }
    }
}
