using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SV22T1020742.BusinessLayers;
using SV22T1020742.Models.Security;

namespace SV22T1020742.Admin.Controllers
{
    /// <summary>
    /// Các chức năng liên quan đến tài khoản
    /// </summary>
    [Authorize]
    public class AccountController : Controller
    {
        /// <summary>
        /// Thay đổi mật khẩu admin
        /// </summary>
        [HttpGet]
        public IActionResult ChangePassword()
        {
            ViewBag.Title = "Thay đổi mật khẩu";
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ChangePassword(string oldPassword, string newPassword, string confirmPassword)
        {
            ViewBag.Title = "Thay đổi mật khẩu";

            if (string.IsNullOrWhiteSpace(oldPassword))
                ModelState.AddModelError(nameof(oldPassword), "Vui lòng nhập mật khẩu cũ.");

            if (string.IsNullOrWhiteSpace(newPassword))
                ModelState.AddModelError(nameof(newPassword), "Vui lòng nhập mật khẩu mới.");

            if (string.IsNullOrWhiteSpace(confirmPassword))
                ModelState.AddModelError(nameof(confirmPassword), "Vui lòng nhập xác nhận mật khẩu.");

            if (!ModelState.IsValid)
                return View();

            if (newPassword != confirmPassword)
            {
                ModelState.AddModelError(nameof(confirmPassword), "Mật khẩu xác nhận không khớp.");
                return View();
            }

            var userData = User.GetUserData();
            if (userData == null || string.IsNullOrWhiteSpace(userData.UserName))
                return RedirectToAction(nameof(Login));

            var oldHash = CryptHelper.HashMD5(oldPassword);
            var userAccount = await SecurityDataService.EmployeeAuthorizeAsync(userData.UserName, oldHash);
            if (userAccount == null)
            {
                ModelState.AddModelError(nameof(oldPassword), "Mật khẩu cũ không đúng.");
                return View();
            }

            var newHash = CryptHelper.HashMD5(newPassword);
            var success = await SecurityDataService.ChangeEmployeePasswordAsync(userData.UserName, newHash);

            if (!success)
            {
                ModelState.AddModelError(string.Empty, "Không thể đổi mật khẩu. Vui lòng thử lại.");
                return View();
            }

            TempData["SuccessMessage"] = "Đổi mật khẩu thành công.";
            return RedirectToAction(nameof(ChangePassword));
        }

        /// <summary>
        /// Giao diện đăng nhập
        /// </summary>
        [HttpGet]
        [AllowAnonymous]
        public IActionResult Login()
        {
            return View();
        }

        /// <summary>
        /// Xử lý đăng nhập
        /// </summary>
        [HttpPost]
        [AllowAnonymous]
        public async Task<IActionResult> Login(string username, string password)
        {
            ViewBag.Username = username;
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                ModelState.AddModelError("Error", "Vui lòng nhập đầy đủ tên đăng nhập và mật khẩu.");
                return View();
            }

            password = CryptHelper.HashMD5(password);
            var userAccount = await SecurityDataService.EmployeeAuthorizeAsync(username, password);
            if (userAccount == null)
            {
                ModelState.AddModelError("Error", "Đăng nhập thất bại");
                return View();
            }

            var userData = new WebUserData()
            {
                UserId = userAccount.UserId,
                UserName = userAccount.UserName,
                DisplayName = userAccount.DisplayName,
                Email = userAccount.Email,
                Photo = userAccount.Photo,
                Roles = userAccount.RoleNames.Split(',').ToList()
            };

            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                userData.CreatePrincipal());

            return RedirectToAction("Index", "Home");
        }

        /// <summary>
        /// Đăng xuất khỏi hệ thống quản trị
        /// </summary>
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
