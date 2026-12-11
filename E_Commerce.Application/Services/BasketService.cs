using AutoMapper;
using E_Commerce.Application.DTOs.Basket;
using E_Commerce.Domain.Contracts;
using E_Commerce.Domain.Entities.Basket;

namespace E_Commerce.Application.Services;

public class BasketService(IBasketRepository basketRepository, IMapper mapper) : IBasketService
{
    public async Task<CustomerBasketDto?> GetBasketAsync(string basketId)
    {
        var basket = await basketRepository.GetBasketAsync(basketId);
        return basket is null ? null : mapper.Map<CustomerBasketDto>(basket);
    }

    public async Task<CustomerBasketDto?> CreateOrUpdateBasketAsync(CustomerBasketDto basketDto)
    {
        var basket = mapper.Map<CustomerBasket>(basketDto);
        var updatedBasket = await basketRepository.CreateOrUpdateBasketAsync(basket);
        return updatedBasket is null ? null : mapper.Map<CustomerBasketDto>(updatedBasket);
    }

    public Task<bool> DeleteBasketAsync(string basketId)
        => basketRepository.DeleteBasketAsync(basketId);
}
