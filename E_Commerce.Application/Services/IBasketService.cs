using E_Commerce.Application.DTOs.Basket;

namespace E_Commerce.Application.Services;

public interface IBasketService
{
    Task<CustomerBasketDto?> GetBasketAsync(string basketId);
    Task<CustomerBasketDto?> CreateOrUpdateBasketAsync(CustomerBasketDto basket);
    Task<bool> DeleteBasketAsync(string basketId);
}
