using System.Text.Json;
using E_Commerce.Application.Contracts;
using E_Commerce.Domain.Entities;
using StackExchange.Redis;

namespace E_Commerce.Persistence.Repositories;

// Talks to Redis directly through IDatabase (StringGet/StringSet/KeyDelete)
// so we get full control over the TTL on every write, which a generic
// EF-style repository (built for SQL Server) can't give us.
public class BasketRepository(IConnectionMultiplexer redis) : IBasketRepository
{
    private readonly IDatabase _database = redis.GetDatabase();

    public async Task<CustomerBasket?> GetBasketAsync(string basketId)
    {
        var data = await _database.StringGetAsync(basketId);

        return data.IsNullOrEmpty
            ? null
            : JsonSerializer.Deserialize<CustomerBasket>(data!);
    }

    public async Task<CustomerBasket?> CreateOrUpdateBasketAsync(CustomerBasket basket, TimeSpan timeToLive)
    {
        var created = await _database.StringSetAsync(
            basket.Id,
            JsonSerializer.Serialize(basket),
            timeToLive);

        return created ? await GetBasketAsync(basket.Id) : null;
    }

    public Task<bool> DeleteBasketAsync(string basketId)
        => _database.KeyDeleteAsync(basketId);
}
