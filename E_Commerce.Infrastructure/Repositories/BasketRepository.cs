using System.Text.Json;
using E_Commerce.Domain.Contracts;
using E_Commerce.Domain.Entities.Basket;
using StackExchange.Redis;

namespace E_Commerce.Infrastructure.Repositories;

internal class BasketRepository(IConnectionMultiplexer redis) : IBasketRepository
{
    private readonly IDatabase _database = redis.GetDatabase();

    public async Task<CustomerBasket?> GetBasketAsync(string basketId)
    {
        var data = await _database.StringGetAsync(basketId);
        return data.IsNullOrEmpty ? null : JsonSerializer.Deserialize<CustomerBasket>(data!);
    }

    public async Task<CustomerBasket?> CreateOrUpdateBasketAsync(CustomerBasket basket, TimeSpan? timeToLive = null)
    {
        var json = JsonSerializer.Serialize(basket);
        var created = await _database.StringSetAsync(basket.Id, json, timeToLive ?? TimeSpan.FromDays(30));
        return created ? await GetBasketAsync(basket.Id) : null;
    }

    public Task<bool> DeleteBasketAsync(string basketId)
        => _database.KeyDeleteAsync(basketId);
}
