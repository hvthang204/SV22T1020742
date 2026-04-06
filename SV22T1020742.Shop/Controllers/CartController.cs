using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SV22T1020742.BusinessLayers;
using SV22T1020742.Models.Sales;
using SV22T1020742.Shop.AppCodes;

namespace SV22T1020742.Shop.Controllers
{
    [Authorize]
    public class CartController : Controller
    {
        public IActionResult Index()
        {
            return View(ShoppingCartHelper.GetShoppingCart());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddItem(int productId, int quantity = 1, string returnUrl = "")
        {
            if (productId <= 0 || quantity <= 0)
                return RedirectToAction("Index", "Product");

            var product = await CatalogDataService.GetProductAsync(productId);
            if (product == null)
                return RedirectToAction("Index", "Product");

            ShoppingCartHelper.AddItemToCart(new OrderDetailViewInfo
            {
                OrderID = 0,
                ProductID = product.ProductID,
                ProductName = product.ProductName,
                Unit = product.Unit,
                Photo = product.Photo ?? "",
                Quantity = quantity,
                SalePrice = product.Price
            });

            TempData["CartMessage"] = $"Đã thêm \"{product.ProductName}\" vào giỏ hàng.";
            TempData["CartMessageType"] = "success";

            if (!string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl))
                return Redirect(returnUrl);

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult UpdateItem(int productId, int quantity)
        {
            ShoppingCartHelper.UpdateItemInCart(productId, quantity);
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult RemoveItem(int productId)
        {
            ShoppingCartHelper.RemoveItemFromCart(productId);
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Clear()
        {
            ShoppingCartHelper.ClearCart();
            return RedirectToAction(nameof(Index));
        }
    }
}
