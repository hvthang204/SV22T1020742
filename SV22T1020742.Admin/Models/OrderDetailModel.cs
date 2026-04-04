using SV22T1020742.Models.Sales;

namespace SV22T1020742.Admin.Models
{
    /// <summary>
    /// D? li?u hi?n th? cho trang chi ti?t ðõn hàng
    /// </summary>
    public class OrderDetailModel
    {
        public OrderViewInfo? Order { get; set; }
        public List<OrderDetailViewInfo> Details { get; set; } = new List<OrderDetailViewInfo>();
    }
}