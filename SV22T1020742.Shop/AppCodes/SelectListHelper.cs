using Microsoft.AspNetCore.Mvc.Rendering;
using SV22T1020742.BusinessLayers;

namespace SV22T1020742.Shop.AppCodes
{
    public static class SelectListHelper
    {
        public static async Task<List<SelectListItem>> Provinces(string selectedValue = "")
        {
            var list = new List<SelectListItem>
            {
                new SelectListItem
                {
                    Value = "",
                    Text = "-- Chọn Tỉnh/Thành --"
                }
            };

            var provinces = await DictionaryDataService.ListProvincesAsync();
            foreach (var item in provinces)
            {
                list.Add(new SelectListItem
                {
                    Value = item.ProvinceName,
                    Text = item.ProvinceName,
                    Selected = item.ProvinceName == selectedValue
                });
            }

            return list;
        }
    }
}