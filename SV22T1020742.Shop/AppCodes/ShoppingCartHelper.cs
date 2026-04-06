using SV22T1020742.Models.Sales;

namespace SV22T1020742.Shop.AppCodes
{
    /// <summary>
    /// Tiện ích giỏ hàng (lưu trong session)
    /// </summary>
    public static class ShoppingCartHelper
    {
        private const string CART = "ShopShoppingCart";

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

        public static OrderDetailViewInfo? GetCartItem(int productId)
        {
            var cart = GetShoppingCart();
            return cart.Find(c => c.ProductID == productId);
        }

        public static void AddItemToCart(OrderDetailViewInfo item)
        {
            var cart = GetShoppingCart();
            var existItem = cart.Find(c => c.ProductID == item.ProductID);

            if (existItem == null)
                cart.Add(item);
            else
                existItem.Quantity += item.Quantity;

            ApplicationContext.SetSessionData(CART, cart);
        }

        public static bool UpdateItemInCart(int productId, int quantity)
        {
            var cart = GetShoppingCart();
            var item = cart.Find(c => c.ProductID == productId);
            if (item == null)
                return false;

            if (quantity <= 0)
                cart.Remove(item);
            else
                item.Quantity = quantity;

            ApplicationContext.SetSessionData(CART, cart);
            return true;
        }

        public static void RemoveItemFromCart(int productId)
        {
            var cart = GetShoppingCart();
            cart.RemoveAll(c => c.ProductID == productId);
            ApplicationContext.SetSessionData(CART, cart);
        }

        public static void ClearCart()
        {
            ApplicationContext.SetSessionData(CART, new List<OrderDetailViewInfo>());
        }
    }
}
