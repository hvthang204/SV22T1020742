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
            if (input.Page <= 0) input.Page = 1;
            if (input.PageSize <= 0) input.PageSize = ApplicationContext.PageSize;

            if (input.CategoryID > 0)
                input.CategoryIDs = new List<int> { input.CategoryID };
            else
                input.CategoryIDs = new List<int>();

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
                return RedirectToAction(nameof(Index));

            await LoadProductChildrenAsync(id);
            return View("Edit", model);
        }

        /// <summary>
        /// Lưu dữ liệu mặt hàng (thêm mới hoặc cập nhật)
        /// </summary>
        /// <param name="data">Dữ liệu mặt hàng</param>
        /// <returns>Kết quả thực hiện</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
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
                {
                    if (data.ProductID > 0)
                        await LoadProductChildrenAsync(data.ProductID);

                    return View("Edit", data);
                }

                if (uploadPhoto != null)
                {
                    data.Photo = await SaveProductImageAsync(uploadPhoto);
                }

                data.ProductDescription ??= "";
                data.ProductName = data.ProductName.Trim();
                data.Unit = data.Unit.Trim();
                data.Photo ??= "nophoto.png";
                data.CategoryID = data.CategoryID.GetValueOrDefault() == 0 ? null : data.CategoryID;
                data.SupplierID = data.SupplierID.GetValueOrDefault() == 0 ? null : data.SupplierID;

                if (data.ProductID == 0)
                {
                    int productID = await CatalogDataService.AddProductAsync(data);
                    if (productID <= 0)
                    {
                        ModelState.AddModelError("Error", "Không thể bổ sung mặt hàng.");
                        return View("Edit", data);
                    }

                    TempData["SuccessMessage"] = $"Đã bổ sung mặt hàng mới (#{productID}).";
                    return RedirectToAction(nameof(Edit), new { id = productID });
                }

                bool updated = await CatalogDataService.UpdateProductAsync(data);
                TempData[updated ? "SuccessMessage" : "ErrorMessage"] = updated
                    ? "Đã cập nhật thông tin mặt hàng."
                    : "Không thể cập nhật mặt hàng.";

                return RedirectToAction(nameof(Edit), new { id = data.ProductID });
            }
            catch
            {
                ModelState.AddModelError("Error", "Hệ thống đang bận, vui lòng thử lại sau.");
                if (data.ProductID > 0)
                    await LoadProductChildrenAsync(data.ProductID);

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
                bool deleted = await CatalogDataService.DeleteProductAsync(id);
                TempData[deleted ? "SuccessMessage" : "ErrorMessage"] = deleted
                    ? "Đã xóa mặt hàng thành công."
                    : "Không thể xóa mặt hàng.";

                return RedirectToAction(nameof(Index));
            }

            var model = await CatalogDataService.GetProductAsync(id);
            if (model == null)
                return RedirectToAction(nameof(Index));

            ViewBag.AllowDelete = !(await CatalogDataService.IsUsedProductAsync(id));
            return View(model);
        }

        #region ProductAttribute

        [HttpGet]
        public async Task<IActionResult> CreateAttribute(int id)
        {
            var product = await CatalogDataService.GetProductAsync(id);
            if (product == null) return RedirectToAction(nameof(Index));

            var attributes = await CatalogDataService.ListAttributesAsync(id);

            ViewBag.Title = "Bổ sung thuộc tính";
            return View(new ProductAttribute
            {
                ProductID = id,
                DisplayOrder = attributes.Count + 1
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateAttribute(ProductAttribute data)
        {
            ViewBag.Title = "Bổ sung thuộc tính";

            var product = await CatalogDataService.GetProductAsync(data.ProductID);
            if (product == null) return RedirectToAction(nameof(Index));

            if (string.IsNullOrWhiteSpace(data.AttributeName))
                ModelState.AddModelError(nameof(data.AttributeName), "Tên thuộc tính không được để trống");

            if (string.IsNullOrWhiteSpace(data.AttributeValue))
                ModelState.AddModelError(nameof(data.AttributeValue), "Giá trị thuộc tính không được để trống");

            if (data.DisplayOrder < 0)
                ModelState.AddModelError(nameof(data.DisplayOrder), "Thứ tự hiển thị không hợp lệ");

            if (!ModelState.IsValid)
                return View(data);

            data.AttributeName = data.AttributeName.Trim();
            data.AttributeValue = data.AttributeValue.Trim();

            var attributeID = await CatalogDataService.AddAttributeAsync(data);
            TempData[attributeID > 0 ? "SuccessMessage" : "ErrorMessage"] = attributeID > 0
                ? "Đã thêm thuộc tính."
                : "Không thể thêm thuộc tính.";

            return RedirectToAction(nameof(Edit), new { id = data.ProductID });
        }

        [HttpGet]
        public async Task<IActionResult> EditAttribute(int id, long attributeId)
        {
            var product = await CatalogDataService.GetProductAsync(id);
            if (product == null) return RedirectToAction(nameof(Index));

            var model = await CatalogDataService.GetAttributeAsync(attributeId);
            if (model == null || model.ProductID != id)
                return RedirectToAction(nameof(Edit), new { id });

            ViewBag.Title = "Cập nhật thuộc tính";
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditAttribute(ProductAttribute data)
        {
            ViewBag.Title = "Cập nhật thuộc tính";

            var product = await CatalogDataService.GetProductAsync(data.ProductID);
            if (product == null) return RedirectToAction(nameof(Index));

            var existing = await CatalogDataService.GetAttributeAsync(data.AttributeID);
            if (existing == null || existing.ProductID != data.ProductID)
            {
                TempData["ErrorMessage"] = "Không tìm thấy thuộc tính cần cập nhật.";
                return RedirectToAction(nameof(Edit), new { id = data.ProductID });
            }

            if (string.IsNullOrWhiteSpace(data.AttributeName))
                ModelState.AddModelError(nameof(data.AttributeName), "Tên thuộc tính không được để trống");

            if (string.IsNullOrWhiteSpace(data.AttributeValue))
                ModelState.AddModelError(nameof(data.AttributeValue), "Giá trị thuộc tính không được để trống");

            if (data.DisplayOrder < 0)
                ModelState.AddModelError(nameof(data.DisplayOrder), "Thứ tự hiển thị không hợp lệ");

            if (!ModelState.IsValid)
                return View(data);

            data.AttributeName = data.AttributeName.Trim();
            data.AttributeValue = data.AttributeValue.Trim();

            bool ok = await CatalogDataService.UpdateAttributeAsync(data);
            TempData[ok ? "SuccessMessage" : "ErrorMessage"] = ok
                ? "Đã cập nhật thuộc tính."
                : "Không thể cập nhật thuộc tính.";

            return RedirectToAction(nameof(Edit), new { id = data.ProductID });
        }

        [HttpGet]
        public async Task<IActionResult> DeleteAttribute(int id, long attributeId)
        {
            var model = await CatalogDataService.GetAttributeAsync(attributeId);
            if (model == null || model.ProductID != id)
                return RedirectToAction(nameof(Edit), new { id });

            ViewBag.Title = "Xóa thuộc tính";
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteAttribute(int id, long attributeId, bool confirm = false)
        {
            if (confirm)
            {
                var model = await CatalogDataService.GetAttributeAsync(attributeId);
                if (model != null && model.ProductID == id)
                {
                    bool ok = await CatalogDataService.DeleteAttributeAsync(attributeId);
                    TempData[ok ? "SuccessMessage" : "ErrorMessage"] = ok
                        ? "Đã xóa thuộc tính."
                        : "Không thể xóa thuộc tính.";
                }
            }

            return RedirectToAction(nameof(Edit), new { id });
        }

        #endregion

        #region ProductPhoto

        [HttpGet]
        public async Task<IActionResult> CreatePhoto(int id)
        {
            var product = await CatalogDataService.GetProductAsync(id);
            if (product == null) return RedirectToAction(nameof(Index));

            var photos = await CatalogDataService.ListPhotosAsync(id);

            ViewBag.Title = "Bổ sung hình ảnh";
            return View(new ProductPhoto
            {
                ProductID = id,
                DisplayOrder = photos.Count + 1,
                IsHidden = false
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreatePhoto(int id, ProductPhoto data, IFormFile? uploadPhoto)
        {
            ViewBag.Title = "Bổ sung hình ảnh";

            var product = await CatalogDataService.GetProductAsync(id);
            if (product == null) return RedirectToAction(nameof(Index));

            data.ProductID = id;

            if (uploadPhoto == null)
                ModelState.AddModelError("Photo", "Vui lòng chọn ảnh");

            if (data.DisplayOrder < 0)
                ModelState.AddModelError(nameof(data.DisplayOrder), "Thứ tự hiển thị không hợp lệ");

            if (!ModelState.IsValid)
                return View(data);

            data.Photo = await SaveProductImageAsync(uploadPhoto!);
            data.Description = (data.Description ?? "").Trim();

            long photoID = await CatalogDataService.AddPhotoAsync(data);
            TempData[photoID > 0 ? "SuccessMessage" : "ErrorMessage"] = photoID > 0
                ? "Đã thêm ảnh."
                : "Không thể thêm ảnh.";

            return RedirectToAction(nameof(CreatePhoto), new { id });
        }

        [HttpGet]
        public async Task<IActionResult> EditPhoto(int id, long photoId)
        {
            var product = await CatalogDataService.GetProductAsync(id);
            if (product == null) return RedirectToAction(nameof(Index));

            var model = await CatalogDataService.GetPhotoAsync(photoId);
            if (model == null || model.ProductID != id)
                return RedirectToAction(nameof(Edit), new { id });

            ViewBag.Title = "Cập nhật hình ảnh";
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditPhoto(int id, ProductPhoto data, IFormFile? uploadPhoto)
        {
            ViewBag.Title = "Cập nhật hình ảnh";

            var product = await CatalogDataService.GetProductAsync(id);
            if (product == null) return RedirectToAction(nameof(Index));

            var current = await CatalogDataService.GetPhotoAsync(data.PhotoID);
            if (current == null || current.ProductID != id)
            {
                TempData["ErrorMessage"] = "Không tìm thấy ảnh cần cập nhật.";
                return RedirectToAction(nameof(Edit), new { id });
            }

            data.ProductID = id;

            if (data.DisplayOrder < 0)
                ModelState.AddModelError(nameof(data.DisplayOrder), "Thứ tự hiển thị không hợp lệ");

            if (!ModelState.IsValid)
            {
                data.Photo = current.Photo;
                return View(data);
            }

            if (uploadPhoto != null)
            {
                var newFileName = await SaveProductImageAsync(uploadPhoto);
                if (!IsDefaultProductImage(current.Photo) && !string.Equals(current.Photo, newFileName, StringComparison.OrdinalIgnoreCase))
                    DeleteProductImage(current.Photo);

                data.Photo = newFileName;
            }
            else
            {
                data.Photo = current.Photo;
            }

            data.Description = (data.Description ?? "").Trim();

            bool ok = await CatalogDataService.UpdatePhotoAsync(data);
            TempData[ok ? "SuccessMessage" : "ErrorMessage"] = ok
                ? "Đã cập nhật ảnh."
                : "Không thể cập nhật ảnh.";

            return RedirectToAction(nameof(EditPhoto), new { id, photoId = data.PhotoID });
        }

        [HttpGet]
        public async Task<IActionResult> DeletePhoto(int id, long photoId)
        {
            var model = await CatalogDataService.GetPhotoAsync(photoId);
            if (model == null || model.ProductID != id)
                return RedirectToAction(nameof(Edit), new { id });

            ViewBag.Title = "Xóa hình ảnh";
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeletePhoto(int id, long photoId, bool confirm = false)
        {
            if (confirm)
            {
                var model = await CatalogDataService.GetPhotoAsync(photoId);
                if (model != null && model.ProductID == id)
                {
                    bool ok = await CatalogDataService.DeletePhotoAsync(photoId);
                    if (ok && !IsDefaultProductImage(model.Photo))
                        DeleteProductImage(model.Photo);

                    TempData[ok ? "SuccessMessage" : "ErrorMessage"] = ok
                        ? "Đã xóa ảnh."
                        : "Không thể xóa ảnh.";
                }
            }

            return RedirectToAction(nameof(Edit), new { id });
        }

        #endregion

        private async Task LoadProductChildrenAsync(int productID)
        {
            ViewBag.Attributes = await CatalogDataService.ListAttributesAsync(productID);
            ViewBag.Photos = await CatalogDataService.ListPhotosAsync(productID);
        }

        private static bool IsDefaultProductImage(string? fileName)
        {
            return string.IsNullOrWhiteSpace(fileName)
                || fileName.Equals("nophoto.png", StringComparison.OrdinalIgnoreCase)
                || fileName.Equals("demo.png", StringComparison.OrdinalIgnoreCase);
        }

        private async Task<string> SaveProductImageAsync(IFormFile uploadPhoto)
        {
            var fileName = $"{Guid.NewGuid()}{Path.GetExtension(uploadPhoto.FileName)}";
            var folder = Path.Combine(ApplicationContext.WWWRootPath, "images", "products");
            Directory.CreateDirectory(folder);

            var filePath = Path.Combine(folder, fileName);
            await using var stream = new FileStream(filePath, FileMode.Create);
            await uploadPhoto.CopyToAsync(stream);

            return fileName;
        }

        private void DeleteProductImage(string fileName)
        {
            try
            {
                var path = Path.Combine(ApplicationContext.WWWRootPath, "images", "products", fileName);
                if (System.IO.File.Exists(path))
                    System.IO.File.Delete(path);
            }
            catch
            {
                // bỏ qua lỗi xóa file vật lý
            }
        }
    }
}