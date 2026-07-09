using E_Commerce.Application.DTOs;

namespace E_Commerce.Application.Contracts;

public interface IProductService
{
    Task<Pagination<ProductDto>> GetAllProductsAsync(ProductSpecParams specParams);
    Task<ProductDto?> GetProductByIdAsync(int id);
    Task<IReadOnlyList<BrandDto>> GetAllBrandsAsync();
    Task<IReadOnlyList<TypeDto>> GetAllTypesAsync();
}
