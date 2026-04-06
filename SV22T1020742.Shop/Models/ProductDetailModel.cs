using SV22T1020742.Models.Catalog;

namespace SV22T1020742.Shop.Models
{
    public class ProductDetailModel
    {
        public Product? Product { get; set; }
        public List<ProductAttribute> Attributes { get; set; } = new List<ProductAttribute>();
        public List<ProductPhoto> Photos { get; set; } = new List<ProductPhoto>();
    }
}