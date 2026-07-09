using E_Commerce.API.Filters;
using E_Commerce.Application.Contracts;
using E_Commerce.Application.DTOs;
using Microsoft.AspNetCore.Mvc;

namespace E_Commerce.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductsController(IProductService productService) : ControllerBase
{
    // GET api/products?brandId=1&typeId=2&search=phone&sort=priceAsc&pageIndex=1&pageSize=6
    // Cached for 10 minutes: product listings change rarely and this endpoint
    // is hit on every storefront page load, so it's the clearest caching win.
    [Cached(600)]
    [HttpGet]
    public async Task<IActionResult> GetAllProducts([FromQuery] ProductSpecParams specParams)
        => Ok(await productService.GetAllProductsAsync(specParams));

    [Cached(600)]
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetProductById(int id)
    {
        var product = await productService.GetProductByIdAsync(id);
        return product is null ? NotFound() : Ok(product);
    }

    [Cached(600)]
    [HttpGet("brands")]
    public async Task<IActionResult> GetAllBrands()
        => Ok(await productService.GetAllBrandsAsync());

    [Cached(600)]
    [HttpGet("types")]
    public async Task<IActionResult> GetAllTypes()
        => Ok(await productService.GetAllTypesAsync());
}
