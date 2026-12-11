namespace E_Commerce.Application.Services;

public interface ICacheService
{
    Task SetCacheAsync(string cacheKey, object response, TimeSpan timeToLive);
    Task<string?> GetCacheAsync(string cacheKey);
}
