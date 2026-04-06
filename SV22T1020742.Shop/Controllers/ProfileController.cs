using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SV22T1020742.BusinessLayers;
using SV22T1020742.Shop.AppCodes;
using SV22T1020742.Shop.Models;

namespace SV22T1020742.Shop.Controllers
{
    [Authorize]
    public class ProfileController : Controller
    {
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var userData = User.GetUserData();
            if (userData == null || !int.TryParse(userData.UserId, out int customerID))
                return RedirectToAction("Login", "Account");

            var customer = await PartnerDataService.GetCustomerAsync(customerID);
            if (customer == null)
                return RedirectToAction("Login", "Account");

            var model = new ProfileInput
            {
                CustomerID = customer.CustomerID,
                CustomerName = customer.CustomerName,
                ContactName = customer.ContactName,
                Province = customer.Province ?? "",
                Address = customer.Address ?? "",
                Phone = customer.Phone ?? "",
                Email = customer.Email
            };

            ViewBag.Provinces = await SelectListHelper.Provinces(model.Province);
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Index(ProfileInput input)
        {
            var userData = User.GetUserData();
            if (userData == null || !int.TryParse(userData.UserId, out int customerID))
                return RedirectToAction("Login", "Account");

            if (input.CustomerID != customerID)
                return Forbid();

            if (!ModelState.IsValid)
            {
                ViewBag.Provinces = await SelectListHelper.Provinces(input.Province);
                return View(input);
            }

            if (!(await PartnerDataService.ValidatelCustomerEmailAsync(input.Email, input.CustomerID)))
            {
                ModelState.AddModelError(nameof(input.Email), "Email đã được sử dụng.");
                ViewBag.Provinces = await SelectListHelper.Provinces(input.Province);
                return View(input);
            }

            var customer = await PartnerDataService.GetCustomerAsync(customerID);
            if (customer == null)
                return RedirectToAction("Login", "Account");

            customer.CustomerName = input.CustomerName.Trim();
            customer.ContactName = input.ContactName.Trim();
            customer.Province = input.Province.Trim();
            customer.Address = input.Address.Trim();
            customer.Phone = input.Phone.Trim();
            customer.Email = input.Email.Trim();

            bool result = await PartnerDataService.UpdateCustomerAsync(customer);
            if (!result)
            {
                ModelState.AddModelError(string.Empty, "Không thể cập nhật thông tin.");
                ViewBag.Provinces = await SelectListHelper.Provinces(input.Province);
                return View(input);
            }

            ViewBag.SuccessMessage = "Cập nhật thông tin thành công.";
            ViewBag.Provinces = await SelectListHelper.Provinces(input.Province);
            return View(input);
        }
    }
}
