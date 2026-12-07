using System;
using System.Collections.Generic;
using System.Text;

namespace SalesAnalyticsDashboard.UI
{
    internal static class OutputHandler
    {
        private const int Width = 60;
        public static void Line(string message = "") => Console.WriteLine(message);
        public static void Header(string title)
        {
            Line();
            ColorNotification(new string('=', Width), ConsoleColor.Cyan);
            ColorNotification($"    {title}", ConsoleColor.Cyan);
            ColorNotification(new string('=', Width), ConsoleColor.Cyan);
        }
        public static void Success(string message) => ColorNotification($"  ✓{message}", ConsoleColor.Green);
        public static void Error(string message) => ColorNotification($"  ✗{message}", ConsoleColor.Red);
        public static void Warn(string message) => ColorNotification($"  ⚠{message}", ConsoleColor.Yellow);
        public static void Notify(string message) => ColorNotification($"  ℹ{message}", ConsoleColor.Gray);
        public static void Table(IReadOnlyList<string> headers, IReadOnlyList<string[]> rows)
        {
            if (rows.Count == 0)
            {
                Notify("No records.");
                return;
            }
            foreach (var line in TableFormatter.Format(headers, rows))// line by line on call
                Console.WriteLine(line);
        }
        public static void KeyValue(IReadOnlyList<(string Key, string Value)> pairs)
        {
            if (pairs.Count == 0) { Notify("Nothing to show."); return; }
            int width = 0;
            foreach (var p in pairs) if (p.Key.Length > width) width = p.Key.Length;

            foreach (var (key, value) in pairs)
                Console.WriteLine($"  {key.PadRight(width)} : {value}");
        }
        private static void ColorNotification(string message, ConsoleColor color)
        {
            var old = Console.ForegroundColor;
            Console.ForegroundColor = color;
            Console.WriteLine(message);
            Console.ForegroundColor = old;
        }
    }
}
