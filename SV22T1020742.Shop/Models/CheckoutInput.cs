using System.ComponentModel.DataAnnotations;

namespace SV22T1020742.Shop.Models
{
    public class CheckoutInput
    {
        [Display(Name = "Tỉnh/Thành")]
        [Required(ErrorMessage = "Vui lòng nhập tỉnh/thành")]
        public string DeliveryProvince { get; set; } = "";

        [Display(Name = "Địa chỉ giao hàng")]
        [Required(ErrorMessage = "Vui lòng nhập địa chỉ giao hàng")]
        public string DeliveryAddress { get; set; } = "";
    }
}