using SV22T1020742.Models.Sales;

namespace SV22T1020742.Admin.Models
{
    public class DashboardViewModel
    {
        public decimal TodayRevenue { get; set; }
        public int OrderCount { get; set; }
        public int CustomerCount { get; set; }
        public int ProductCount { get; set; }

        public List<string> MonthLabels { get; set; } = new();
        public List<decimal> MonthRevenueValues { get; set; } = new();

        public List<OrderViewInfo> PendingOrders { get; set; } = new();
        public List<TopProductItem> TopProducts { get; set; } = new();
    }

    public class TopProductItem
    {
        public int ProductID { get; set; }
        public string ProductName { get; set; } = "";
        public int Quantity { get; set; }
    }
}
