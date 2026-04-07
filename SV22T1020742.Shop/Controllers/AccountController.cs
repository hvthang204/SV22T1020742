using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SV22T1020742.BusinessLayers;
using SV22T1020742.Models.Partner;
using SV22T1020742.Shop.AppCodes;
using SV22T1020742.Shop.Models;

namespace SV22T1020742.Shop.Controllers
{
    public class AccountController : Controller
    {
        [AllowAnonymous]
        [HttpGet]
        public IActionResult Login(string? returnUrl = "")
        {
            ViewBag.ReturnUrl = returnUrl ?? "";
            return View(new LoginInput());
        }

        [AllowAnonymous]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginInput input, string? returnUrl = "")
        {
            ViewBag.ReturnUrl = returnUrl ?? "";

            if (!ModelState.IsValid)
                return View(input);

            string password = CryptHelper.HashMD5(input.Password);
            var userAccount = await SecurityDataService.CustomerAuthorizeAsync(input.UserName, password);

            if (userAccount == null)
            {
                ModelState.AddModelError(string.Empty, "Email hoặc mật khẩu không chính xác. Vui lòng kiểm tra lại.");
                return View(input);
            }

            var userData = new WebUserData()
            {
                UserId = userAccount.UserId,
                UserName = userAccount.UserName,
                DisplayName = userAccount.DisplayName,
                Email = userAccount.Email,
                Photo = userAccount.Photo,
                Roles = new List<string>()
            };

            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                userData.CreatePrincipal());

            if (!string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl))
                return Redirect(returnUrl);

            return RedirectToAction("Index", "Home");
        }

        [AllowAnonymous]
        [HttpGet]
        public IActionResult Register()
        {
            return View(new RegisterInput());
        }

        [AllowAnonymous]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterInput input)
        {
            if (!ModelState.IsValid)
                return View(input);

            if (!(await PartnerDataService.ValidatelCustomerEmailAsync(input.Email)))
            {
                ModelState.AddModelError(nameof(input.Email), "Email này đã có người sử dụng.");
                return View(input);
            }

            var provinces = await DictionaryDataService.ListProvincesAsync();
            var defaultProvince = provinces.FirstOrDefault()?.ProvinceName?.Trim() ?? "";

            if (string.IsNullOrWhiteSpace(defaultProvince))
            {
                ModelState.AddModelError(string.Empty, "Hệ thống chưa có dữ liệu Tỉnh/Thành.");
                return View(input);
            }

            var customer = new Customer()
            {
                CustomerName = input.CustomerName.Trim(),
                ContactName = input.CustomerName.Trim(),
                Province = defaultProvince,
                Address = "",
                Phone = "",
                Email = input.Email.Trim(),
                IsLocked = false
            };

            int customerId = await PartnerDataService.AddCustomerAsync(customer);
            if (customerId <= 0)
            {
                ModelState.AddModelError(string.Empty, "Không thể đăng ký tài khoản.");
                return View(input);
            }

            string hashPassword = CryptHelper.HashMD5(input.Password);
            bool changed = await SecurityDataService.ChangeCustomerPasswordAsync(input.Email.Trim(), hashPassword);
            if (!changed)
            {
                ModelState.AddModelError(string.Empty, "Tạo mật khẩu thất bại, vui lòng thử lại.");
                return View(input);
            }

            // Đăng nhập thẳng sau khi đăng ký thành công
            var userData = new WebUserData()
            {
                UserId = customerId.ToString(),
                UserName = input.Email.Trim(),
                DisplayName = input.CustomerName.Trim(),
                Email = input.Email.Trim(),
                Photo = "",
                Roles = new List<string>()
            };

            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                userData.CreatePrincipal());

            TempData["SuccessMessage"] = "Đăng ký thành công.";
            return RedirectToAction("Index", "Home");
        }

        [Authorize]
        [HttpGet]
        public IActionResult ChangePassword()
        {
            return View(new ChangePasswordInput());
        }

        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ChangePassword(ChangePasswordInput input)
        {
            if (!ModelState.IsValid)
                return View(input);

            var userData = User.GetUserData();
            if (userData == null || string.IsNullOrWhiteSpace(userData.UserName))
                return RedirectToAction(nameof(Login));

            string oldHash = CryptHelper.HashMD5(input.OldPassword);
            var userAccount = await SecurityDataService.CustomerAuthorizeAsync(userData.UserName, oldHash);
            if (userAccount == null)
            {
                ModelState.AddModelError(nameof(input.OldPassword), "Mật khẩu cũ không đúng.");
                return View(input);
            }

            string newHash = CryptHelper.HashMD5(input.NewPassword);
            bool result = await SecurityDataService.ChangeCustomerPasswordAsync(userData.UserName, newHash);

            if (!result)
            {
                ModelState.AddModelError(string.Empty, "Không thể đổi mật khẩu.");
                return View(input);
            }

            ViewBag.SuccessMessage = "Đổi mật khẩu thành công.";
            return View(new ChangePasswordInput());
        }

        [Authorize]
        public async Task<IActionResult> Logout()
        {
            HttpContext.Session.Clear();
            await HttpContext.SignOutAsync();
            return RedirectToAction(nameof(Login));
        }

        [AllowAnonymous]
        public IActionResult AccessDenied()
        {
            return View();
        }
    }
}
