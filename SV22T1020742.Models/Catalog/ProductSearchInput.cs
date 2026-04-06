using SV22T1020742.Models.Common;

namespace SV22T1020742.Models.Catalog
{
    /// <summary>
    /// Biểu diễn dữ liệu đầu vào tìm kiếm, phân trang đối với mặt hàng
    /// </summary>
    public class ProductSearchInput : PaginationSearchInput
    {
        /// <summary>
        /// Mã loại hàng đơn (giữ tương thích cũ)
        /// </summary>
        public int CategoryID { get; set; }

        /// <summary>
        /// Danh sách loại hàng (lọc nhiều phân loại)
        /// </summary>
        public List<int> CategoryIDs { get; set; } = new List<int>();

        /// <summary>
        /// Mã nhà cung cấp (0 nếu bỏ qua)
        /// </summary>
        public int SupplierID { get; set; }

        /// <summary>
        /// Giá tối thiểu (0 nếu bỏ qua)
        /// </summary>
        public decimal MinPrice { get; set; }

        /// <summary>
        /// Mức giá tối đa (0 nếu bỏ qua)
        /// </summary>
        public decimal MaxPrice { get; set; }

        /// <summary>
        /// Kiểu sắp xếp: "", "price_asc", "price_desc"
        /// </summary>
        public string SortBy { get; set; } = "";
    }
}
