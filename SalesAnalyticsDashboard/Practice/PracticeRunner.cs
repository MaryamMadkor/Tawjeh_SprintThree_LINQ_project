using SalesAnalyticsDashboard.UI;
using System;
using System.Collections.Generic;
using System.Text;

namespace SalesAnalyticsDashboard.Practice
{
    // just to run the practice files from the menu.. every file is one topic day with 5-9 small problems
    internal static class PracticeRunner
    {
        public static void RunMenu()
        {
            while (true)
            {
                OutputHandler.Header("LINQ Practice");
                OutputHandler.Line("1. Day 29 Execution\n2. Day 30 Filtering\n3. Days 31-32 Projection\n4. Day 33 Element & Paging\n5. Days 34-35 Grouping\n6. Days 36-37 Joining\n7. Day 38 Aggregation & Sets\n8. Day 39 Custom LINQ & Pitfalls\n9. Run All\n0. Back");
                switch (InputHandler.ReadInt("> "))
                {
                    case 1: ExecutionPractice.Run(); break;
                    case 2: FilteringPractice.Run(); break;
                    case 3: ProjectionPractice.Run(); break;
                    case 4: ElementPractice.Run(); break;
                    case 5: GroupingPractice.Run(); break;
                    case 6: JoiningPractice.Run(); break;
                    case 7: AggregationPractice.Run(); break;
                    case 8: CustomLinqPractice.Run(); break;
                    case 9: RunAll(); break;
                    case 0: return;
                    default: OutputHandler.Warn("Unknown option."); break;
                }
            }
        }
        public static void RunAll()
        {
            ExecutionPractice.Run();
            FilteringPractice.Run();
            ProjectionPractice.Run();
            ElementPractice.Run();
            GroupingPractice.Run();
            JoiningPractice.Run();
            AggregationPractice.Run();
            CustomLinqPractice.Run();
        }
    }
}
