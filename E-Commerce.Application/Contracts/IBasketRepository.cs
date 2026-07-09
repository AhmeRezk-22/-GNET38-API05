using E_Commerce.Domain.Entities;

namespace E_Commerce.Application.Contracts;

public interface IBasketRepository
{
    // Take BasketId and Return Customer Basket
    Task<CustomerBasket?> GetBasketAsync(string basketId);

    // Take Customer Basket and TTL (time to live) and Return Basket After Creation or update
    Task<CustomerBasket?> CreateOrUpdateBasketAsync(CustomerBasket basket, TimeSpan timeToLive);

    // Take BasketId and Return True if Deleted and False if not
    Task<bool> DeleteBasketAsync(string basketId);
}
