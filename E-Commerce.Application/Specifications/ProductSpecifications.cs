using E_Commerce.Application.DTOs;
using E_Commerce.Domain.Entities;
using E_Commerce.Domain.Specifications;

namespace E_Commerce.Application.Specifications;

// Used for: GET /api/products  and  GET /api/products/{id}
// Builds the SAME query the slides showed manually:
//   _dbContext.Products.Where(...).Include(P => P.ProductType).Include(P => P.ProductBrand)
// but as a reusable, testable object.
public class ProductsWithBrandsAndTypesSpecification : BaseSpecification<Product>
{
    // Get All Products (with filtering, searching, sorting, paging) Including Brand & Type
    public ProductsWithBrandsAndTypesSpecification(ProductSpecParams specParams)
        : base(p =>
            (!specParams.BrandId.HasValue || p.BrandId == specParams.BrandId) &&
            (!specParams.TypeId.HasValue || p.TypeId == specParams.TypeId) &&
            (string.IsNullOrEmpty(specParams.Search) || p.Name.ToLower().Contains(specParams.Search)))
    {
        AddInclude(p => p.ProductBrand!);
        AddInclude(p => p.ProductType!);

        ApplyPaging(specParams.PageSize * (specParams.PageIndex - 1), specParams.PageSize);

        switch (specParams.Sort)
        {
            case "priceAsc":
                AddOrderBy(p => p.Price);
                break;
            case "priceDesc":
                AddOrderByDescending(p => p.Price);
                break;
            case "nameDesc":
                AddOrderByDescending(p => p.Name);
                break;
            default: // "name" or unspecified
                AddOrderBy(p => p.Name);
                break;
        }
    }

    // Get Product By Id Including Brand & Type
    public ProductsWithBrandsAndTypesSpecification(int id)
        : base(p => p.Id == id)
    {
        AddInclude(p => p.ProductBrand!);
        AddInclude(p => p.ProductType!);
    }
}

// Used to get the total COUNT of products matching the same filter/search
// rules, but WITHOUT paging applied — needed for the "Standard Response"
// pagination wrapper (Count of all matching elements).
public class ProductsWithFiltersForCountSpecification : BaseSpecification<Product>
{
    public ProductsWithFiltersForCountSpecification(ProductSpecParams specParams)
        : base(p =>
            (!specParams.BrandId.HasValue || p.BrandId == specParams.BrandId) &&
            (!specParams.TypeId.HasValue || p.TypeId == specParams.TypeId) &&
            (string.IsNullOrEmpty(specParams.Search) || p.Name.ToLower().Contains(specParams.Search)))
    {
    }
}
