using System;
using System.Collections.Generic;
using System.Text;

namespace SalesAnalyticsDashboard.UI
{
    internal class TableFormatter
    {
        public static IEnumerable<string> Format(IReadOnlyList<string> headers, IReadOnlyList<string[]> rows)
        {
            var widths = new int[headers.Count];
            for (int i = 0; i < headers.Count; i++)
            {
                widths[i] = headers[i].Length; // the width of each header word and thus how to make the table look presentable.
                foreach (var row in rows)
                    if (row[i].Length > widths[i]) widths[i] = row[i].Length; // take the bigger width for the cell
            }
            // yield returns an element-by-element ienumrable.. hence why i treated it as a list in the output handler foreach
            yield return "  " + JoinPadded(headers, widths);
            yield return "  " + new string('-', TotalWidth(widths));// this is for printing headers: header, then the separator

            foreach (var row in rows)// this prints out the row or data one by one until its done..
                yield return "  " + JoinPadded(row, widths);
            // from what i gather.. yield is better since it doesn't take up memory for something only for displaying.. its to be read then discareded.. it should also be immutable by whoever not authorized.
        }
        // this collects cells with the calculated width for each properly 
        private static string JoinPadded(IReadOnlyList<string> cells, int[] widths)
        {
            var parts = new string[cells.Count];
            for (int i = 0; i < cells.Count; i++)
                parts[i] = cells[i].PadRight(widths[i]);
            return string.Join(" | ", parts);
        }

        private static int TotalWidth(int[] widths)
        {
            int total = 0;
            foreach (var w in widths) total += w;
            total += (widths.Length - 1) * 3; // leave space for each cell separator plus a space: " | "
            return total;
        }
    }
}
