using Microsoft.AspNetCore.Mvc;
using SV22T1020742.BusinessLayers;
using SV22T1020742.Models.Catalog;

namespace SV22T1020742.Admin.Controllers
{
    /// <summary>
    /// Controller quản lý mặt hàng
    /// </summary>
    public class ProductController : Controller
    {
        private const string PRODUCT_SEARCH_INPUT = "ProductSearchInput";

        /// <summary>
        /// Hiển thị danh sách mặt hàng với bộ lọc theo loại hàng và nhà cung cấp
        /// </summary>
        /// <returns>View danh sách sản phẩm</returns>
        public IActionResult Index()
        {
            var input = ApplicationContext.GetSessionData<ProductSearchInput>(PRODUCT_SEARCH_INPUT);
            if (input == null)
            {
                input = new ProductSearchInput()
                {
                    Page = 1,
                    PageSize = ApplicationContext.PageSize,
                    SearchValue = "",
                    CategoryID = 0,
                    SupplierID = 0,
                    MinPrice = 0,
                    MaxPrice = 0
                };
            }

            return View(input);
        }

        /// <summary>
        /// Tìm kiếm mặt hàng theo điều kiện lọc
        /// </summary>
        /// <param name="input">Điều kiện tìm kiếm</param>
        /// <returns>View danh sách sản phẩm</returns>
        public async Task<IActionResult> Search(ProductSearchInput input)
        {
            var result = await CatalogDataService.ListProductsAsync(input);
            ApplicationContext.SetSessionData(PRODUCT_SEARCH_INPUT, input);
            return View(result);
        }

        /// <summary>
        /// Hiển thị form thêm mặt hàng mới - có upload hình ảnh
        /// </summary>
        /// <returns>View Edit (dùng chung)</returns>
        public IActionResult Create()
        {
            ViewBag.Title = "Bổ sung mặt hàng";
            var model = new Product()
            {
                ProductID = 0,
                IsSelling = true,
                Price = 0
            };
            return View("Edit", model);
        }

        /// <summary>
        /// Hiển thị form chỉnh sửa thông tin mặt hàng
        /// </summary>
        /// <param name="id">Mã sản phẩm</param>
        /// <returns>View Edit</returns>
        public async Task<IActionResult> Edit(int id)
        {
            ViewBag.Title = "Cập nhật mặt hàng";
            var model = await CatalogDataService.GetProductAsync(id);
            if (model == null)
                return RedirectToAction("Index");

            return View("Edit", model);
        }

        /// <summary>
        /// Lưu dữ liệu mặt hàng (thêm mới hoặc cập nhật)
        /// </summary>
        /// <param name="data">Dữ liệu mặt hàng</param>
        /// <returns>Kết quả thực hiện</returns>
        [HttpPost]
        public async Task<IActionResult> SaveData(Product data, IFormFile? uploadPhoto)
        {
            ViewBag.Title = data.ProductID == 0 ? "Bổ sung mặt hàng" : "Cập nhật mặt hàng";

            try
            {
                if (string.IsNullOrWhiteSpace(data.ProductName))
                    ModelState.AddModelError(nameof(data.ProductName), "Tên mặt hàng không được để trống");

                if (data.CategoryID.GetValueOrDefault() == 0)
                    ModelState.AddModelError(nameof(data.CategoryID), "Vui lòng chọn loại hàng");

                if (data.SupplierID.GetValueOrDefault() == 0)
                    ModelState.AddModelError(nameof(data.SupplierID), "Vui lòng chọn nhà cung cấp");

                if (string.IsNullOrWhiteSpace(data.Unit))
                    ModelState.AddModelError(nameof(data.Unit), "Đơn vị tính không được để trống");

                if (data.Price <= 0)
                    ModelState.AddModelError(nameof(data.Price), "Giá bán phải lớn hơn 0");

                if (!ModelState.IsValid)
                    return View("Edit", data);

                // Upload ảnh (nếu có)
                if (uploadPhoto != null)
                {
                    var fileName = $"{Guid.NewGuid()}{Path.GetExtension(uploadPhoto.FileName)}";
                    var folder = Path.Combine(ApplicationContext.WWWRootPath, "images", "products");
                    Directory.CreateDirectory(folder);

                    var filePath = Path.Combine(folder, fileName);
                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await uploadPhoto.CopyToAsync(stream);
                    }

                    data.Photo = fileName;
                }

                // Tiền xử lý dữ liệu
                data.ProductDescription ??= "";
                data.Unit = data.Unit.Trim();
                data.Photo ??= "nophoto.png";
                data.CategoryID = data.CategoryID.GetValueOrDefault() == 0 ? null : data.CategoryID;
                data.SupplierID = data.SupplierID.GetValueOrDefault() == 0 ? null : data.SupplierID;

                if (data.ProductID == 0)
                    await CatalogDataService.AddProductAsync(data);
                else
                    await CatalogDataService.UpdateProductAsync(data);

                return RedirectToAction("Index");
            }
            catch
            {
                ModelState.AddModelError("Error", "Hệ thống đang bận, vui lòng thử lại sau.");
                return View("Edit", data);
            }
        }

        /// <summary>
        /// Hiển thị trang xác nhận xóa mặt hàng
        /// </summary>
        /// <param name="id">Mã sản phẩm</param>
        /// <returns>View xác nhận xóa</returns>
        public async Task<IActionResult> Delete(int id)
        {
            if (Request.Method == "POST")
            {
                await CatalogDataService.DeleteProductAsync(id);
                return RedirectToAction("Index");
            }

            var model = await CatalogDataService.GetProductAsync(id);
            if (model == null)
                return RedirectToAction("Index");

            ViewBag.AllowDelete = !(await CatalogDataService.IsUsedProductAsync(id));
            return View(model);
        }
    }
}