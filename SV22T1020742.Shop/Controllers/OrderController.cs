using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SV22T1020742.BusinessLayers;
using SV22T1020742.Models.Sales;
using SV22T1020742.Shop.AppCodes;
using SV22T1020742.Shop.Models;

namespace SV22T1020742.Shop.Controllers
{
    [Authorize]
    public class OrderController : Controller
    {
        [HttpGet]
        public async Task<IActionResult> Checkout()
        {
            var customerID = GetCustomerID();
            if (customerID <= 0) return RedirectToAction("Login", "Account");

            var cart = ShoppingCartHelper.GetShoppingCart();
            if (!cart.Any())
            {
                return RedirectToAction("Index", "Cart");
            }

            var customer = await PartnerDataService.GetCustomerAsync(customerID);
            var model = new CheckoutInput
            {
                DeliveryProvince = customer?.Province ?? "",
                DeliveryAddress = customer?.Address ?? ""
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Checkout(CheckoutInput input)
        {
            var customerID = GetCustomerID();
            if (customerID <= 0) return RedirectToAction("Login", "Account");

            var cart = ShoppingCartHelper.GetShoppingCart();
            if (!cart.Any())
            {
                return RedirectToAction("Index", "Cart");
            }

            if (!ModelState.IsValid)
                return View(input);

            var order = new Order
            {
                CustomerID = customerID,
                DeliveryProvince = input.DeliveryProvince.Trim(),
                DeliveryAddress = input.DeliveryAddress.Trim(),
                EmployeeID = null
            };

            int orderID = await SalesDataService.AddOrderAsync(order);
            if (orderID <= 0)
            {
                ModelState.AddModelError(string.Empty, "Không thể tạo đơn hàng.");
                return View(input);
            }

            foreach (var item in cart)
            {
                bool ok = await SalesDataService.AddDetailAsync(new OrderDetail
                {
                    OrderID = orderID,
                    ProductID = item.ProductID,
                    Quantity = item.Quantity,
                    SalePrice = item.SalePrice
                });

                if (!ok)
                {
                    await SalesDataService.DeleteOrderAsync(orderID);
                    ModelState.AddModelError(string.Empty, "Không thể lưu chi tiết đơn hàng.");
                    return View(input);
                }
            }

            ShoppingCartHelper.ClearCart();
            TempData["SuccessMessage"] = $"Đặt hàng thành công. Mã đơn hàng: #{orderID}";
            return RedirectToAction(nameof(Detail), new { id = orderID });
        }

        [HttpGet]
        public async Task<IActionResult> History(OrderSearchInput input)
        {
            var customerID = GetCustomerID();
            if (customerID <= 0) return RedirectToAction("Login", "Account");

            if (input.Page <= 0) input.Page = 1;
            if (input.PageSize <= 0) input.PageSize = 10;

            var result = await SalesDataService.ListOrdersByCustomerAsync(customerID, input);
            return View(result);
        }

        [HttpGet]
        public async Task<IActionResult> Detail(int id)
        {
            var customerID = GetCustomerID();
            if (customerID <= 0) return RedirectToAction("Login", "Account");

            var order = await SalesDataService.GetOrderAsync(id);
            if (order == null || order.CustomerID != customerID)
                return RedirectToAction(nameof(History));

            var details = await SalesDataService.ListDetailsAsync(id);
            return View(new OrderDetailPageModel
            {
                Order = order,
                Details = details
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Cancel(int id)
        {
            var customerID = GetCustomerID();
            if (customerID <= 0) return RedirectToAction("Login", "Account");

            var order = await SalesDataService.GetOrderAsync(id);
            if (order == null || order.CustomerID != customerID)
                return RedirectToAction(nameof(History));

            if (order.Status != OrderStatusEnum.New)
            {
                TempData["ErrorMessage"] = order.Status == OrderStatusEnum.Shipping
                    ? "Đơn hàng đang được giao, không thể hủy."
                    : "Chỉ được hủy đơn khi đơn chưa được nhân viên duyệt.";

                return RedirectToAction(nameof(Detail), new { id });
            }

            bool ok = await SalesDataService.CancelOrderAsync(id);
            TempData[ok ? "SuccessMessage" : "ErrorMessage"] = ok
                ? "Đã hủy đơn hàng."
                : "Không thể hủy đơn hàng ở trạng thái hiện tại.";

            return RedirectToAction(nameof(Detail), new { id });
        }

        private int GetCustomerID()
        {
            var userData = User.GetUserData();
            if (userData == null || string.IsNullOrWhiteSpace(userData.UserId)) return 0;
            return int.TryParse(userData.UserId, out int id) ? id : 0;
        }
    }
}
