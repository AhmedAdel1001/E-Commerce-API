using E_Commerce.Application.DTOs;
using E_Commerce.Application.DTOs.Basket;
using E_Commerce.Application.Services;
using Microsoft.AspNetCore.Mvc;
using StackExchange.Redis;

namespace E_Commerce.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BasketsController(IBasketService basketService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<ApiResponse<CustomerBasketDto>>> GetBasket([FromQuery] string id)
    {
        if (string.IsNullOrWhiteSpace(id))
            return BadRequest(ApiResponse<CustomerBasketDto>.Fail(400, "Basket ID is required."));

        try
        {
            var basket = await basketService.GetBasketAsync(id);
            if (basket is null)
                return NotFound(ApiResponse<CustomerBasketDto>.Fail(404, $"Basket '{id}' was not found."));

            return Ok(ApiResponse<CustomerBasketDto>.Success(basket, "Basket retrieved successfully."));
        }
        catch (RedisException)
        {
            return StatusCode(503, ApiResponse<CustomerBasketDto>.Fail(503, "Redis cache server is currently unavailable."));
        }
    }

    [HttpPost]
    public async Task<ActionResult<ApiResponse<CustomerBasketDto>>> CreateOrUpdateBasket([FromBody] CustomerBasketDto basketDto)
    {
        try
        {
            var updatedBasket = await basketService.CreateOrUpdateBasketAsync(basketDto);
            if (updatedBasket is null)
                return BadRequest(ApiResponse<CustomerBasketDto>.Fail(400, "Failed to create or update basket."));

            return Ok(ApiResponse<CustomerBasketDto>.Success(updatedBasket, "Basket saved successfully."));
        }
        catch (RedisException)
        {
            return StatusCode(503, ApiResponse<CustomerBasketDto>.Fail(503, "Redis cache server is currently unavailable."));
        }
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult<ApiResponse<bool>>> DeleteBasket(string id)
    {
        if (string.IsNullOrWhiteSpace(id))
            return BadRequest(ApiResponse<bool>.Fail(400, "Basket ID is required."));

        try
        {
            var deleted = await basketService.DeleteBasketAsync(id);
            if (!deleted)
                return NotFound(ApiResponse<bool>.Fail(404, $"Basket '{id}' was not found."));

            return Ok(ApiResponse<bool>.Success(true, "Basket deleted successfully."));
        }
        catch (RedisException)
        {
            return StatusCode(503, ApiResponse<bool>.Fail(503, "Redis cache server is currently unavailable."));
        }
    }
}
