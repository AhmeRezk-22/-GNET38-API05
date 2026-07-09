using E_Commerce.Application.Contracts;
using E_Commerce.Application.DTOs;
using E_Commerce.Application.Specifications;
using E_Commerce.Domain.Entities;

namespace E_Commerce.Application.Services;

public class ProductService(
    IGenericRepository<Product> productRepo,
    IGenericRepository<ProductBrand> brandRepo,
    IGenericRepository<ProductType> typeRepo) : IProductService
{
    public async Task<Pagination<ProductDto>> GetAllProductsAsync(ProductSpecParams specParams)
    {
        var spec = new ProductsWithBrandsAndTypesSpecification(specParams);
        var countSpec = new ProductsWithFiltersForCountSpecification(specParams);

        var products = await productRepo.GetAllWithSpecAsync(spec);
        var totalCount = await productRepo.CountAsync(countSpec);

        var data = products.Select(MapToDto).ToList();

        return new Pagination<ProductDto>(specParams.PageIndex, specParams.PageSize, totalCount, data);
    }

    public async Task<ProductDto?> GetProductByIdAsync(int id)
    {
        var spec = new ProductsWithBrandsAndTypesSpecification(id);
        var product = await productRepo.GetEntityWithSpecAsync(spec);
        return product is null ? null : MapToDto(product);
    }

    public async Task<IReadOnlyList<BrandDto>> GetAllBrandsAsync()
    {
        var brands = await brandRepo.GetAllAsync();
        return brands.Select(b => new BrandDto { Id = b.Id, Name = b.Name }).ToList();
    }

    public async Task<IReadOnlyList<TypeDto>> GetAllTypesAsync()
    {
        var types = await typeRepo.GetAllAsync();
        return types.Select(t => new TypeDto { Id = t.Id, Name = t.Name }).ToList();
    }

    private static ProductDto MapToDto(Product product) => new()
    {
        Id = product.Id,
        Name = product.Name,
        Description = product.Description,
        Price = product.Price,
        PictureUrl = product.PictureUrl,
        Brand = product.ProductBrand?.Name ?? string.Empty,
        Type = product.ProductType?.Name ?? string.Empty
    };
}
