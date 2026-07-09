using E_Commerce.Domain.Common;

namespace E_Commerce.Domain.Entities;

public class Product : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public string PictureUrl { get; set; } = string.Empty;

    public int BrandId { get; set; }
    public ProductBrand? ProductBrand { get; set; }

    public int TypeId { get; set; }
    public ProductType? ProductType { get; set; }
}
