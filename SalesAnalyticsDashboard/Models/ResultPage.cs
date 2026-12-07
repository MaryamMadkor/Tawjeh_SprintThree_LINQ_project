using System;
using System.Collections.Generic;
using System.Text;

namespace SalesAnalyticsDashboard.Models
{
    internal record ResultPage<T>(
        List<T>? Values, 
        int? remainingPages, 
        int? pageSizeApplied);
}
