using E_Commerce.Application.Contracts;
using E_Commerce.Application.DTOs;
using E_Commerce.Domain.Entities;
using Microsoft.Extensions.Options;

namespace E_Commerce.Application.Services;

// Thin layer over the repository: the controller never touches Redis
// directly, and the TTL policy lives here instead of in the API layer.
public class BasketService(IBasketRepository basketRepository, IOptions<BasketSettings> basketSettings)
    : IBasketService
{
    private readonly TimeSpan _timeToLive = TimeSpan.FromDays(basketSettings.Value.TimeToLiveInDays);

    public Task<CustomerBasket?> GetBasketAsync(string basketId)
        => basketRepository.GetBasketAsync(basketId);

    public Task<CustomerBasket?> CreateOrUpdateBasketAsync(CustomerBasket basket)
        => basketRepository.CreateOrUpdateBasketAsync(basket, _timeToLive);

    public Task<bool> DeleteBasketAsync(string basketId)
        => basketRepository.DeleteBasketAsync(basketId);
}
