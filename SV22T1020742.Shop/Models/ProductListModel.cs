using SV22T1020742.Models.Catalog;
using SV22T1020742.Models.Common;

namespace SV22T1020742.Shop.Models
{
    public class ProductListModel
    {
        public ProductSearchInput SearchInput { get; set; } = new ProductSearchInput();
        public PagedResult<Product> Data { get; set; } = new PagedResult<Product>();
        public List<Category> Categories { get; set; } = new List<Category>();
    }
}