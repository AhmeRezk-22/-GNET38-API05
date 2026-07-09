using System.Text;
using E_Commerce.Application.Contracts;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace E_Commerce.API.Filters;

// Session 5 demo: an Action Filter that implements response caching.
// Apply it to any GET action: [Cached(600)] caches the result for 600 seconds.
//
//   OnActionExecuting (before the action) -> check the cache
//   next()             (the action runs)  -> only reached on a cache miss
//   after next()       (after the action) -> store the fresh result
[AttributeUsage(AttributeTargets.Method)]
public class CachedAttribute(int durationInSeconds) : Attribute, IAsyncActionFilter
{
    public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
    {
        var cacheService = context.HttpContext.RequestServices.GetRequiredService<ICacheService>();
        var cacheKey = GenerateCacheKeyFromRequest(context.HttpContext.Request);

        // Before Action: check cache
        var cachedResponse = await cacheService.GetCachedResponseAsync(cacheKey);
        if (!string.IsNullOrEmpty(cachedResponse))
        {
            context.Result = new ContentResult
            {
                Content = cachedResponse,
                ContentType = "application/json",
                StatusCode = StatusCodes.Status200OK
            };
            return; // short-circuit: the controller action never runs
        }

        // Controller Action runs here
        var executedContext = await next();

        // After Action: cache a successful result for next time
        if (executedContext.Result is OkObjectResult okResult)
        {
            await cacheService.CacheResponseAsync(cacheKey, okResult.Value, TimeSpan.FromSeconds(durationInSeconds));
        }
    }

    // Two requests are "the same" for caching purposes only if they share the
    // path AND every query string parameter, so this builds one key out of both.
    private static string GenerateCacheKeyFromRequest(HttpRequest request)
    {
        var keyBuilder = new StringBuilder(request.Path.ToString());

        foreach (var (key, value) in request.Query.OrderBy(q => q.Key))
        {
            keyBuilder.Append($"|{key}-{value}");
        }

        return keyBuilder.ToString();
    }
}
