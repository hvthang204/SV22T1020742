using SV22T1020742.Models.Sales;

namespace SV22T1020742.Shop.Models
{
    public class OrderDetailPageModel
    {
        public OrderViewInfo? Order { get; set; }
        public List<OrderDetailViewInfo> Details { get; set; } = new List<OrderDetailViewInfo>();
    }
}