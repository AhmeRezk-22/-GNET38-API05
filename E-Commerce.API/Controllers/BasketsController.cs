using E_Commerce.Application.Contracts;
using E_Commerce.Domain.Entities;
using Microsoft.AspNetCore.Mvc;

namespace E_Commerce.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BasketsController(IBasketService basketService) : ControllerBase
{
    // GET /api/Baskets?id={id}
    [HttpGet]
    public async Task<IActionResult> GetBasket([FromQuery] string id)
    {
        var basket = await basketService.GetBasketAsync(id) ?? new CustomerBasket(id);
        return Ok(basket);
    }

    // POST /api/Baskets
    [HttpPost]
    public async Task<IActionResult> CreateOrUpdateBasket([FromBody] CustomerBasket basket)
    {
        var updatedBasket = await basketService.CreateOrUpdateBasketAsync(basket);
        return updatedBasket is null
            ? BadRequest("Could not create or update the basket.")
            : Ok(updatedBasket);
    }

    // DELETE /api/Baskets/{id}
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteBasket(string id)
        => Ok(await basketService.DeleteBasketAsync(id));
}
