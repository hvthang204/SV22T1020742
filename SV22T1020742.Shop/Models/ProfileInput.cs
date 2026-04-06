using System.ComponentModel.DataAnnotations;

namespace SV22T1020742.Shop.Models
{
    public class ProfileInput
    {
        public int CustomerID { get; set; }

        [Display(Name = "Họ và tên")]
        [Required(ErrorMessage = "Vui lòng nhập họ và tên")]
        public string CustomerName { get; set; } = "";

        [Display(Name = "Tên giao dịch")]
        [Required(ErrorMessage = "Vui lòng nhập tên giao dịch")]
        public string ContactName { get; set; } = "";

        [Display(Name = "Tỉnh/Thành")]
        [Required(ErrorMessage = "Vui lòng nhập tỉnh/thành")]
        public string Province { get; set; } = "";

        [Display(Name = "Địa chỉ")]
        [Required(ErrorMessage = "Vui lòng nhập địa chỉ")]
        public string Address { get; set; } = "";

        [Display(Name = "Điện thoại")]
        [Required(ErrorMessage = "Vui lòng nhập số điện thoại")]
        public string Phone { get; set; } = "";

        [Display(Name = "Email")]
        [Required(ErrorMessage = "Vui lòng nhập email")]
        [EmailAddress(ErrorMessage = "Email không hợp lệ")]
        public string Email { get; set; } = "";
    }
}