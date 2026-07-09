namespace E_Commerce.Application.Contracts;

public interface ICacheService
{
    // Serializes the response and stores it under cacheKey for the given TTL.
    Task CacheResponseAsync(string cacheKey, object? response, TimeSpan timeToLive);

    // Returns the raw cached JSON string, or null on a cache miss.
    Task<string?> GetCachedResponseAsync(string cacheKey);
}
