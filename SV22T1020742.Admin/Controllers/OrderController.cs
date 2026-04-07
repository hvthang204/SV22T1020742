using System.Globalization;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SV22T1020742.Admin;
using SV22T1020742.Admin.AppCodes;
using SV22T1020742.Admin.Models;
using SV22T1020742.BusinessLayers;
using SV22T1020742.Models.Catalog;
using SV22T1020742.Models.Sales;

namespace SV22T1020742.Admin.Controllers
{
    /// <summary>
    /// Các chức năng liên quan đến nghiệp vụ bán hàng
    /// </summary>
    [Authorize(Roles = $"{WebUserRoles.Sales},{WebUserRoles.Administrator}")]
    public class OrderController : Controller
    {
        private const string ORDERSEARCHINPUT = "OrderSearchInput";
        private const string PRODUCT_SEARCH_INPUT = "OrderCreateProductSearchInput";

        public IActionResult Index()
        {
            var input = ApplicationContext.GetSessionData<OrderSearchInput>(ORDERSEARCHINPUT);
            if (input == null)
                input = new OrderSearchInput()
                {
                    Page = 1,
                    PageSize = ApplicationContext.PageSize,
                    SearchValue = "",
                    Status = OrderStatusEnum.All,
                    DateFrom = null,
                    DateTo = null
                };

            return View(input);
        }

        public async Task<IActionResult> Search(OrderSearchInput input)
        {
            await Task.Delay(1000);
            var result = await SalesDataService.ListOrdersAsync(input);
            ApplicationContext.SetSessionData(ORDERSEARCHINPUT, input);
            return View(result);
        }

        public IActionResult Create()
        {
            ViewBag.Title = "Lập đơn hàng mới";

            var model = ApplicationContext.GetSessionData<ProductSearchInput>(PRODUCT_SEARCH_INPUT);
            if (model == null)
            {
                model = new ProductSearchInput()
                {
                    Page = 1,
                    PageSize = 3,
                    SearchValue = "",
                    CategoryID = 0,
                    SupplierID = 0,
                    MinPrice = 0,
                    MaxPrice = 0
                };
            }

            return View(model);
        }

        public async Task<IActionResult> SearchProduct(ProductSearchInput input)
        {
            if (input.Page <= 0) input.Page = 1;
            if (input.PageSize <= 0) input.PageSize = 3;

            ApplicationContext.SetSessionData(PRODUCT_SEARCH_INPUT, input);
            var result = await CatalogDataService.ListProductsAsync(input);
            return View(result);
        }

        public IActionResult ShowCart()
        {
            var cart = ShoppingCartHelper.GetShoppingCart();
            return View(cart);
        }

        [HttpPost]
        public async Task<IActionResult> AddCartItem(int id = 0, int productId = 0, int quantity = 0, string price = "")
        {
            if (productId <= 0 || quantity <= 0)
                return BadRequest("Dữ liệu không hợp lệ.");

            var product = await CatalogDataService.GetProductAsync(productId);
            if (product == null)
                return BadRequest("Mặt hàng không tồn tại.");

            var salePrice = ParseMoney(price);
            if (salePrice <= 0)
                salePrice = product.Price;

            if (id == 0)
            {
                ShoppingCartHelper.AddItemToCart(new OrderDetailViewInfo()
                {
                    OrderID = 0,
                    ProductID = product.ProductID,
                    ProductName = product.ProductName,
                    Unit = product.Unit,
                    Photo = product.Photo ?? "",
                    Quantity = quantity,
                    SalePrice = salePrice
                });

                return View("ShowCart", ShoppingCartHelper.GetShoppingCart());
            }

            var result = await SalesDataService.AddDetailAsync(new OrderDetail()
            {
                OrderID = id,
                ProductID = product.ProductID,
                Quantity = quantity,
                SalePrice = salePrice
            });

            if (!result)
                TempData["ErrorMessage"] = "Không thể thêm mặt hàng vào đơn hàng.";

            return RedirectToAction(nameof(Detail), new { id });
        }

        public async Task<IActionResult> Detail(int id)
        {
            ViewBag.Title = "Chi tiết đơn hàng";

            var order = await SalesDataService.GetOrderAsync(id);
            if (order == null)
                return RedirectToAction(nameof(Index));

            var details = await SalesDataService.ListDetailsAsync(id);

            var model = new OrderDetailModel()
            {
                Order = order,
                Details = details
            };

            return View(model);
        }

        public async Task<IActionResult> EditCartItem(int id = 0, int productId = 0)
        {
            OrderDetailViewInfo? item;

            if (id == 0)
                item = ShoppingCartHelper.GetCartItem(productId);
            else
                item = await SalesDataService.GetDetailAsync(id, productId);

            if (item == null)
                return Content("Không tìm thấy mặt hàng trong đơn hàng.");

            return PartialView(item);
        }

        [HttpPost]
        public async Task<IActionResult> EditCartItem(int id, int productId, int quantity, string salePrice = "")
        {
            var parsedPrice = ParseMoney(salePrice);
            if (quantity <= 0 || parsedPrice <= 0)
            {
                TempData["ErrorMessage"] = "Số lượng hoặc đơn giá không hợp lệ.";
                if (id == 0) return RedirectToAction(nameof(Create));
                return RedirectToAction(nameof(Detail), new { id });
            }

            if (id == 0)
            {
                ShoppingCartHelper.UpdateItemInCart(productId, quantity, parsedPrice);
                return RedirectToAction(nameof(Create));
            }

            var result = await SalesDataService.UpdateDetailAsync(new OrderDetail()
            {
                OrderID = id,
                ProductID = productId,
                Quantity = quantity,
                SalePrice = parsedPrice
            });

            if (!result)
                TempData["ErrorMessage"] = "Không thể cập nhật chi tiết đơn hàng.";

            return RedirectToAction(nameof(Detail), new { id });
        }

        public async Task<IActionResult> DeleteCartItem(int id = 0, int productId = 0)
        {
            OrderDetailViewInfo? item;

            if (id == 0)
                item = ShoppingCartHelper.GetCartItem(productId);
            else
                item = await SalesDataService.GetDetailAsync(id, productId);

            if (item == null)
                return Content("Không tìm thấy mặt hàng trong đơn hàng.");

            return PartialView(item);
        }

        [HttpPost]
        public async Task<IActionResult> DeleteCartItem(int id, int productId, bool confirm = false)
        {
            if (confirm)
            {
                if (id == 0)
                {
                    var item = ShoppingCartHelper.GetCartItem(productId);
                    if (item == null)
                    {
                        TempData["CartErrorMessage"] = "Không tìm thấy mặt hàng trong giỏ hàng.";
                    }
                    else
                    {
                        ShoppingCartHelper.RemoveItemFromCart(productId);
                        TempData["CartSuccessMessage"] = "Đã xóa mặt hàng khỏi giỏ hàng.";
                    }
                }
                else
                {
                    var ok = await SalesDataService.DeleteDetailAsync(id, productId);
                    TempData[ok ? "SuccessMessage" : "ErrorMessage"] = ok
                        ? "Đã xóa mặt hàng khỏi đơn hàng."
                        : "Không thể xóa mặt hàng khỏi đơn hàng.";
                }
            }

            if (id == 0)
                return RedirectToAction(nameof(Create));

            return RedirectToAction(nameof(Detail), new { id });
        }

        public IActionResult ClearCart()
        {
            ViewBag.ItemCount = ShoppingCartHelper.GetShoppingCart().Count;
            return View();
        }

        [HttpPost]
        public IActionResult ClearCart(bool confirm = false)
        {
            if (!confirm)
            {
                TempData["CartErrorMessage"] = "Chưa xác nhận xóa giỏ hàng.";
                return RedirectToAction(nameof(Create));
            }

            var itemCount = ShoppingCartHelper.GetShoppingCart().Count;
            if (itemCount == 0)
            {
                TempData["CartErrorMessage"] = "Giỏ hàng đang trống.";
                return RedirectToAction(nameof(Create));
            }

            ShoppingCartHelper.ClearCart();
            TempData["CartSuccessMessage"] = $"Đã xóa {itemCount} mặt hàng khỏi giỏ hàng.";

            return RedirectToAction(nameof(Create));
        }

        public IActionResult Accept(int id)
        {
            ViewBag.Title = "Duyệt đơn hàng";
            ViewBag.OrderId = id;
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Accept(int id, bool confirm = false)
        {
            if (confirm)
            {
                var employeeID = GetCurrentEmployeeID();
                if (employeeID <= 0)
                {
                    TempData["ErrorMessage"] = "Không xác định được nhân viên xử lý.";
                    return RedirectToAction(nameof(Detail), new { id });
                }

                var result = await SalesDataService.AcceptOrderAsync(id, employeeID);
                TempData[result ? "SuccessMessage" : "ErrorMessage"] = result
                    ? "Đã duyệt đơn hàng thành công."
                    : "Không thể duyệt đơn hàng ở trạng thái hiện tại.";
            }

            return RedirectToAction(nameof(Detail), new { id });
        }

        public async Task<IActionResult> Shipping(int id)
        {
            ViewBag.Title = "Chuyển đơn sang trạng thái đang giao";
            ViewBag.OrderId = id;
            ViewBag.Shippers = await SelectListHelper.Shippers();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Shipping(int id, int shipperID = 0)
        {
            if (shipperID <= 0)
            {
                TempData["ErrorMessage"] = "Vui lòng chọn người giao hàng.";
                return RedirectToAction(nameof(Detail), new { id });
            }

            var result = await SalesDataService.ShipOrderAsync(id, shipperID);
            TempData[result ? "SuccessMessage" : "ErrorMessage"] = result
                ? "Đã chuyển đơn sang trạng thái đang giao."
                : "Không thể chuyển giao đơn hàng ở trạng thái hiện tại.";

            return RedirectToAction(nameof(Detail), new { id });
        }

        public IActionResult Finish(int id)
        {
            ViewBag.Title = "Hoàn thành đơn hàng";
            ViewBag.OrderId = id;
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Finish(int id, bool confirm = false)
        {
            if (confirm)
            {
                var result = await SalesDataService.CompleteOrderAsync(id);
                TempData[result ? "SuccessMessage" : "ErrorMessage"] = result
                    ? "Đã xác nhận hoàn tất đơn hàng."
                    : "Không thể hoàn tất đơn hàng ở trạng thái hiện tại.";
            }

            return RedirectToAction(nameof(Detail), new { id });
        }

        public IActionResult Reject(int id)
        {
            ViewBag.Title = "Từ chối đơn hàng";
            ViewBag.OrderId = id;
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Reject(int id, bool confirm = false)
        {
            if (confirm)
            {
                var employeeID = GetCurrentEmployeeID();
                if (employeeID <= 0)
                {
                    TempData["ErrorMessage"] = "Không xác định được nhân viên xử lý.";
                    return RedirectToAction(nameof(Detail), new { id });
                }

                var result = await SalesDataService.RejectOrderAsync(id, employeeID);
                TempData[result ? "SuccessMessage" : "ErrorMessage"] = result
                    ? "Đã từ chối đơn hàng."
                    : "Không thể từ chối đơn hàng ở trạng thái hiện tại.";
            }

            return RedirectToAction(nameof(Detail), new { id });
        }

        public IActionResult Cancel(int id)
        {
            ViewBag.Title = "Hủy đơn hàng";
            ViewBag.OrderId = id;
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Cancel(int id, bool confirm = false)
        {
            if (confirm)
            {
                var result = await SalesDataService.CancelOrderAsync(id);
                TempData[result ? "SuccessMessage" : "ErrorMessage"] = result
                    ? "Đã hủy đơn hàng."
                    : "Không thể hủy đơn hàng ở trạng thái hiện tại.";
            }

            return RedirectToAction(nameof(Detail), new { id });
        }

        public IActionResult Delete(int id)
        {
            ViewBag.Title = "Xóa đơn hàng";
            ViewBag.OrderId = id;
            return PartialView();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id, bool confirm = false)
        {
            if (!confirm)
                return RedirectToAction(nameof(Detail), new { id });

            var result = await SalesDataService.DeleteOrderAsync(id);
            TempData[result ? "SuccessMessage" : "ErrorMessage"] = result
                ? "Đã xóa đơn hàng."
                : "Không thể xóa đơn hàng.";

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(int customerID = 0, string deliveryProvince = "", string deliveryAddress = "")
        {
            var cart = ShoppingCartHelper.GetShoppingCart();

            if (cart.Count == 0)
            {
                TempData["ErrorMessage"] = "Giỏ hàng đang trống. Vui lòng chọn mặt hàng trước khi lập đơn.";
                return RedirectToAction(nameof(Create));
            }

            if (customerID <= 0)
            {
                TempData["ErrorMessage"] = "Vui lòng chọn khách hàng.";
                return RedirectToAction(nameof(Create));
            }

            if (string.IsNullOrWhiteSpace(deliveryProvince))
            {
                TempData["ErrorMessage"] = "Vui lòng chọn Tỉnh/Thành giao hàng.";
                return RedirectToAction(nameof(Create));
            }

            if (string.IsNullOrWhiteSpace(deliveryAddress))
            {
                TempData["ErrorMessage"] = "Vui lòng nhập địa chỉ giao hàng.";
                return RedirectToAction(nameof(Create));
            }

            var order = new Order()
            {
                CustomerID = customerID,
                DeliveryProvince = deliveryProvince.Trim(),
                DeliveryAddress = deliveryAddress.Trim(),
                EmployeeID = null
            };

            int orderID = await SalesDataService.AddOrderAsync(order);
            if (orderID <= 0)
            {
                TempData["ErrorMessage"] = "Không thể lập đơn hàng. Vui lòng thử lại.";
                return RedirectToAction(nameof(Create));
            }

            foreach (var item in cart)
            {
                bool result = await SalesDataService.AddDetailAsync(new OrderDetail()
                {
                    OrderID = orderID,
                    ProductID = item.ProductID,
                    Quantity = item.Quantity,
                    SalePrice = item.SalePrice
                });

                if (!result)
                {
                    await SalesDataService.DeleteOrderAsync(orderID);
                    TempData["ErrorMessage"] = "Không thể lưu chi tiết đơn hàng. Vui lòng thử lại.";
                    return RedirectToAction(nameof(Create));
                }
            }

            ShoppingCartHelper.ClearCart();
            TempData["SuccessMessage"] = $"Lập đơn hàng thành công. Mã đơn hàng: #{orderID}";

            return RedirectToAction(nameof(Detail), new { id = orderID });
        }

        private int GetCurrentEmployeeID()
        {
            var userData = User.GetUserData();
            if (userData == null || string.IsNullOrWhiteSpace(userData.UserId))
                return 0;

            return int.TryParse(userData.UserId, out var employeeID) ? employeeID : 0;
        }

        private static decimal ParseMoney(string? value)
        {
            if (string.IsNullOrWhiteSpace(value))
                return 0;

            var s = value.Trim();

            if (decimal.TryParse(s, NumberStyles.Number, new CultureInfo("vi-VN"), out var viValue))
                return viValue;

            if (decimal.TryParse(s, NumberStyles.Number, CultureInfo.InvariantCulture, out var invValue))
                return invValue;

            s = s.Replace(".", "").Replace(",", "");
            if (decimal.TryParse(s, NumberStyles.Number, CultureInfo.InvariantCulture, out var digitValue))
                return digitValue;

            return 0;
        }
    }
}