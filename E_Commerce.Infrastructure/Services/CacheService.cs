using System.Text.Json;
using E_Commerce.Application.Services;
using Microsoft.Extensions.Logging;
using StackExchange.Redis;

namespace E_Commerce.Infrastructure.Services;

internal class CacheService(IConnectionMultiplexer redis, ILogger<CacheService> logger) : ICacheService
{
    private readonly IDatabase _database = redis.GetDatabase();
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
    };

    public async Task SetCacheAsync(string cacheKey, object response, TimeSpan timeToLive)
    {
        try
        {
            if (response is null) return;
            var serialized = JsonSerializer.Serialize(response, JsonOptions);
            await _database.StringSetAsync(cacheKey, serialized, timeToLive);
        }
        catch (Exception ex)
        {
            logger.LogWarning(ex, "Failed to write cache entry for key {CacheKey}.", cacheKey);
        }
    }

    public async Task<string?> GetCacheAsync(string cacheKey)
    {
        try
        {
            var cachedResponse = await _database.StringGetAsync(cacheKey);
            return cachedResponse.IsNullOrEmpty ? null : cachedResponse.ToString();
        }
        catch (Exception ex)
        {
            logger.LogWarning(ex, "Failed to read cache entry for key {CacheKey}.", cacheKey);
            return null;
        }
    }
}
