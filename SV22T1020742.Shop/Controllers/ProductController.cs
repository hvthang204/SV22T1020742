using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SV22T1020742.BusinessLayers;
using SV22T1020742.Models.Catalog;
using SV22T1020742.Models.Common;
using SV22T1020742.Shop.AppCodes;
using SV22T1020742.Shop.Models;

namespace SV22T1020742.Shop.Controllers
{
    public class ProductController : Controller
    {
        private const string PRODUCT_SEARCH_INPUT = "ShopProductSearchInput";

        public async Task<IActionResult> Index(ProductSearchInput? input = null)
        {
            ProductSearchInput searchInput;
            if (Request.Query.Count > 0)
            {
                searchInput = NormalizeInput(input ?? new ProductSearchInput());
                ApplicationContext.SetSessionData(PRODUCT_SEARCH_INPUT, searchInput);
            }
            else
            {
                searchInput = ApplicationContext.GetSessionData<ProductSearchInput>(PRODUCT_SEARCH_INPUT)
                              ?? GetDefaultSearchInput();
            }

            var result = await CatalogDataService.ListProductsAsync(searchInput);
            var categories = await CatalogDataService.ListCategoriesAsync(new PaginationSearchInput
            {
                Page = 1,
                PageSize = 0,
                SearchValue = ""
            });

            var model = new ProductListModel
            {
                SearchInput = searchInput,
                Data = result,
                Categories = categories.DataItems
            };

            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> Search(ProductSearchInput input)
        {
            input = NormalizeInput(input);
            ApplicationContext.SetSessionData(PRODUCT_SEARCH_INPUT, input);

            var result = await CatalogDataService.ListProductsAsync(input);
            var model = new ProductListModel
            {
                SearchInput = input,
                Data = result
            };

            return PartialView("SearchResult", model);
        }

        [Authorize]
        public async Task<IActionResult> Detail(int id)
        {
            var product = await CatalogDataService.GetProductAsync(id);
            if (product == null)
                return RedirectToAction(nameof(Index));

            var model = new ProductDetailModel
            {
                Product = product,
                Attributes = await CatalogDataService.ListAttributesAsync(id),
                Photos = await CatalogDataService.ListPhotosAsync(id)
            };

            return View(model);
        }

        private static ProductSearchInput GetDefaultSearchInput()
        {
            return new ProductSearchInput
            {
                Page = 1,
                PageSize = 12,
                SearchValue = "",
                CategoryID = 0,
                CategoryIDs = new List<int>(),
                SupplierID = 0,
                MinPrice = 0,
                MaxPrice = 0,
                SortBy = ""
            };
        }

        private static ProductSearchInput NormalizeInput(ProductSearchInput input)
        {
            if (input.Page <= 0) input.Page = 1;
            if (input.PageSize <= 0) input.PageSize = 12;
            if (input.MinPrice < 0) input.MinPrice = 0;
            if (input.MaxPrice < 0) input.MaxPrice = 0;

            input.SortBy = (input.SortBy ?? "").Trim().ToLower();
            if (input.SortBy != "price_asc" && input.SortBy != "price_desc")
                input.SortBy = "";

            if ((input.CategoryIDs == null || input.CategoryIDs.Count == 0) && input.CategoryID > 0)
                input.CategoryIDs = new List<int> { input.CategoryID };

            input.CategoryIDs = input.CategoryIDs?
                .Where(x => x > 0)
                .Distinct()
                .ToList() ?? new List<int>();

            return input;
        }
    }
}
