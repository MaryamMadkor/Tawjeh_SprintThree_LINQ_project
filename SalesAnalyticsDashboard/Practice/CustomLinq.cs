using System;
using System.Collections.Generic;
using System.Text;

namespace SalesAnalyticsDashboard.Practice
{
    // our own linq operators.. extension methods on IEnumerable<T> (that's what the "this" is for)
    // they use yield return so they are lazy just like the real Where / Select: nothing runs until somebody loops over them
    internal static class CustomLinq
    {
        // custom Where.. goes over the source one item at a time and hands back only the ones that pass
        public static IEnumerable<T> MyWhere<T>(this IEnumerable<T> source, Func<T, bool> predicate)
        {
            if (source == null) throw new ArgumentNullException(nameof(source));
            // oh-oh ..! this check would run lazy too (only when the loop starts), the real linq throws right away
            // would need a normal method that calls a private iterator.. FUTURE FIX!! NO TIME
            foreach (var item in source)
            {
                if (predicate(item)) yield return item;
            }
        }
        // custom Select.. same idea but every item is transformed
        public static IEnumerable<TResult> MySelect<T, TResult>(this IEnumerable<T> source, Func<T, TResult> selector)
        {
            if (source == null) throw new ArgumentNullException(nameof(source));
            foreach (var item in source)
            {
                yield return selector(item);
            }
        }
        // paging helper.. pages start from 1.. only Skip and Take inside, but it reads nicer in the menu
        // the caller should order the source first
        public static IEnumerable<T> Page<T>(this IEnumerable<T> source, int pageIndex, int pageSize)
        {
            return source.Skip((pageIndex - 1) * pageSize).Take(pageSize);
        }
    }
}
