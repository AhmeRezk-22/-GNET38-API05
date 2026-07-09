using System.Text.Json;
using E_Commerce.Application.Contracts;
using StackExchange.Redis;

namespace E_Commerce.Persistence.Repositories;

// Backs the [Cached] action filter. Reuses the same IConnectionMultiplexer
// singleton the basket module registers, so no extra connection is opened.
public class CacheService(IConnectionMultiplexer redis) : ICacheService
{
    private readonly IDatabase _database = redis.GetDatabase();

    public async Task CacheResponseAsync(string cacheKey, object? response, TimeSpan timeToLive)
    {
        if (response is null) return;

        var serialized = JsonSerializer.Serialize(response);
        await _database.StringSetAsync(cacheKey, serialized, timeToLive);
    }

    public async Task<string?> GetCachedResponseAsync(string cacheKey)
    {
        var value = await _database.StringGetAsync(cacheKey);
        return value.IsNullOrEmpty ? null : value.ToString();
    }
}
