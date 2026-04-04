using SV22T1020742.Models.Sales;

namespace SV22T1020742.Admin.AppCodes
{
    /// <summary>
    /// Lớp cung cấp các chức năng xử lý trên giỏ hàng
    /// (Giỏ hàng được lưu trong session)
    /// </summary>
    public static class ShoppingCartHelper
    {
        private const string CART = "ShoppingCart";

        //Lấy giỏ hàng từ session
        public static List<OrderDetailViewInfo> GetShoppingCart()
        {
            var cart = ApplicationContext.GetSessionData<List<OrderDetailViewInfo>>(CART);
            if (cart == null)
            {
                cart = new List<OrderDetailViewInfo>();
                ApplicationContext.SetSessionData(CART, cart);
            }
            return cart;
        }

        /// <summary>
        /// Lấy thông tin 1 mặt hàng trong giỏ hàng
        /// </summary>
        public static OrderDetailViewInfo? GetCartItem(int productId)
        {
            var cart = GetShoppingCart();
            var item = cart.Find(c => c.ProductID == productId);
            return item;
        }

        //Thêm mặt hàng vào giỏ hàng
        public static void AddItemToCart(OrderDetailViewInfo item)
        {
            var cart = GetShoppingCart();
            var existItem = cart.Find(c => c.ProductID == item.ProductID);

            if (existItem == null)
            {
                cart.Add(item);
            }
            else
            {
                existItem.Quantity += item.Quantity;
                existItem.SalePrice = item.SalePrice;
            }

            ApplicationContext.SetSessionData(CART, cart);
        }

        /// <summary>
        /// Cập nhật số lượng và đơn giá của một mặt hàng trong giỏ
        /// </summary>
        public static bool UpdateItemInCart(int productId, int quantity, decimal salePrice)
        {
            var cart = GetShoppingCart();
            var item = cart.Find(c => c.ProductID == productId);
            if (item == null)
                return false;

            item.Quantity = quantity;
            item.SalePrice = salePrice;
            ApplicationContext.SetSessionData(CART, cart);
            return true;
        }

        //Xóa mặt hàng ra khỏi giỏ hàng
        public static void RemoveItemFromCart(int productId)
        {
            var cart = GetShoppingCart();
            var index = cart.FindIndex(c => c.ProductID == productId);
            if (index >= 0)
            {
                cart.RemoveAt(index);
                ApplicationContext.SetSessionData(CART, cart);
            }
        }

        //Xóa toàn bộ giỏ hàng
        public static void ClearCart()
        {
            var newCart = new List<OrderDetailViewInfo>();
            ApplicationContext.SetSessionData(CART, newCart);
        }
    }
}
