using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using SV22T1020742.Admin.Models;
using SV22T1020742.BusinessLayers;
using SV22T1020742.Models.Catalog;
using SV22T1020742.Models.Common;
using SV22T1020742.Models.Sales;

namespace SV22T1020742.Admin.Controllers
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
            var orderCountTask = SalesDataService.ListOrdersAsync(new OrderSearchInput
            {
                Page = 1,
                PageSize = 1,
                SearchValue = "",
                Status = OrderStatusEnum.All
            });

            var customerCountTask = PartnerDataService.ListCustomersAsync(new PaginationSearchInput
            {
                Page = 1,
                PageSize = 1,
                SearchValue = ""
            });

            var productCountTask = CatalogDataService.ListProductsAsync(new ProductSearchInput
            {
                Page = 1,
                PageSize = 1,
                SearchValue = "",
                CategoryID = 0,
                SupplierID = 0,
                MinPrice = 0,
                MaxPrice = 0
            });

            var todayOrderTask = SalesDataService.ListOrdersAsync(new OrderSearchInput
            {
                Page = 1,
                PageSize = 5000,
                SearchValue = "",
                Status = OrderStatusEnum.Completed,
                DateFrom = DateTime.Today,
                DateTo = DateTime.Today.AddDays(1).AddTicks(-1)
            });

            var pendingOrderTask = SalesDataService.ListOrdersAsync(new OrderSearchInput
            {
                Page = 1,
                PageSize = 5,
                SearchValue = "",
                Status = OrderStatusEnum.New
            });

            var yearOrderTask = SalesDataService.ListOrdersAsync(new OrderSearchInput
            {
                Page = 1,
                PageSize = 5000,
                SearchValue = "",
                Status = OrderStatusEnum.Completed,
                DateFrom = new DateTime(DateTime.Today.Year, 1, 1),
                DateTo = new DateTime(DateTime.Today.Year, 12, 31, 23, 59, 59)
            });

            await Task.WhenAll(orderCountTask, customerCountTask, productCountTask, todayOrderTask, pendingOrderTask, yearOrderTask);

            var yearOrders = yearOrderTask.Result.DataItems ?? new List<OrderViewInfo>();

            var detailTasks = yearOrders.Select(x => SalesDataService.ListDetailsAsync(x.OrderID));
            var detailResults = await Task.WhenAll(detailTasks);

            var topProducts = detailResults
                .SelectMany(x => x)
                .GroupBy(x => new { x.ProductID, x.ProductName })
                .Select(g => new TopProductItem
                {
                    ProductID = g.Key.ProductID,
                    ProductName = g.Key.ProductName,
                    Quantity = g.Sum(i => i.Quantity)
                })
                .OrderByDescending(x => x.Quantity)
                .Take(5)
                .ToList();

            var model = new DashboardViewModel
            {
                OrderCount = orderCountTask.Result.RowCount,
                CustomerCount = customerCountTask.Result.RowCount,
                ProductCount = productCountTask.Result.RowCount,
                TodayRevenue = (todayOrderTask.Result.DataItems ?? new List<OrderViewInfo>()).Sum(x => x.SumOfPrice),
                PendingOrders = pendingOrderTask.Result.DataItems ?? new List<OrderViewInfo>(),
                MonthLabels = Enumerable.Range(1, 12).Select(m => $"Tháng {m}").ToList(),
                MonthRevenueValues = Enumerable.Range(1, 12)
                    .Select(m => yearOrders.Where(x => x.OrderTime.Month == m).Sum(x => x.SumOfPrice))
                    .ToList(),
                TopProducts = topProducts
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
