using Microsoft.AspNetCore.Mvc;
using SV22T1020742.BusinessLayers;
using SV22T1020742.Models.Catalog;
using SV22T1020742.Shop.Models;
using System.Diagnostics;

namespace SV22T1020742.Shop.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public async Task<IActionResult> Index()
        {
            var input = new ProductSearchInput
            {
                Page = 1,
                PageSize = 16,
                SearchValue = "",
                CategoryID = 0,
                SupplierID = 0,
                MinPrice = 0,
                MaxPrice = 0
            };

            var result = await CatalogDataService.ListProductsAsync(input);

            var model = new HomeViewModel
            {
                FeaturedProducts = result.DataItems
                                         .Where(p => p.IsSelling)
                                         .Take(16)
                                         .ToList()
            };

            return View(model);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
