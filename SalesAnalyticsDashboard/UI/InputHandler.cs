using System;
using System.Collections.Generic;
using System.Text;

namespace SalesAnalyticsDashboard.UI
{
    internal static class InputHandler
    {
        public static string ReadString(string prompt)
        {
            Console.Write(prompt);
            return Console.ReadLine() ?? "";
        }
        public static int ReadInt(string prompt)
        {
            while (true)
            {
                if (!string.IsNullOrEmpty(prompt)) Console.Write(prompt);
                var raw = Console.ReadLine();
                if (int.TryParse(raw, out var v)) return v;
                Console.WriteLine("Please enter a valid integer.");
            }
        }
        public static double ReadDouble(string prompt)
        {
            while (true)
            {
                if (!string.IsNullOrEmpty(prompt)) Console.Write(prompt);
                var raw = Console.ReadLine();
                if (double.TryParse(raw, out var v)) return v;
                Console.WriteLine("Please enter a valid number.");
            }
        }
        public static int ReadIntInRange(string prompt, int min, int max)
        {
            while (true)
            {
                if (!string.IsNullOrEmpty(prompt)) Console.Write(prompt);
                var raw = Console.ReadLine();
                if (int.TryParse(raw, out var v) && (v >= min && v <= max)) return v;
                Console.WriteLine($"Please enter a valid integer between {min} and {max}.");
            }
        }
        public static DateTime ReadDate(string prompt)
        {
            while (true)
            {
                if (!string.IsNullOrEmpty(prompt)) Console.Write(prompt);
                var raw = Console.ReadLine();
                if (DateTime.TryParse(raw, out var v)) return v;
                Console.WriteLine("Please enter a valid date (yyyy-mm-dd).");
            }
        }
        public static bool Confirm(string prompt)
        {
            while (true)
            {
                Console.Write($"  {prompt} (y/n): ");
                var s = Console.ReadLine()?.Trim().ToLowerInvariant();
                if (s == "y" || s == "yes") return true;
                if (s == "n" || s == "no") return false;
                Console.WriteLine("  ⚠ Please answer y or n.");
            }
        }
    }
}
