using SV22T1020742.Models.Sales;

namespace SV22T1020742.Admin.Models
{
    /// <summary>
    /// Dữ liệu hiển thị cho trang chi tiết đơn hàng
    /// </summary>
    public class OrderDetailModel
    {
        public OrderViewInfo? Order { get; set; }
        public List<OrderDetailViewInfo> Details { get; set; } = new List<OrderDetailViewInfo>();
    }
}