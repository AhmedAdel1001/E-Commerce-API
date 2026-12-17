using System.Security.Claims;
using E_Commerce.Application.DTOs;
using E_Commerce.Application.DTOs.Order;
using E_Commerce.Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace E_Commerce.API.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class OrdersController(IOrderService orderService) : ControllerBase
{
    [HttpPost]
    public async Task<ActionResult<ApiResponse<OrderDto>>> CreateOrder([FromBody] OrderRequestDto orderRequest)
    {
        var email = User.FindFirstValue(ClaimTypes.Email);
        if (string.IsNullOrEmpty(email))
            return Unauthorized(ApiResponse<OrderDto>.Fail(401, "Unauthorized user."));

        try
        {
            var order = await orderService.CreateOrderAsync(orderRequest, email);
            return Ok(ApiResponse<OrderDto>.Success(order, "Order created successfully."));
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(ApiResponse<OrderDto>.Fail(404, ex.Message));
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(ApiResponse<OrderDto>.Fail(400, ex.Message));
        }
    }

    [HttpGet]
    public async Task<ActionResult<ApiResponse<IEnumerable<OrderDto>>>> GetOrdersForUser()
    {
        var email = User.FindFirstValue(ClaimTypes.Email);
        if (string.IsNullOrEmpty(email))
            return Unauthorized(ApiResponse<IEnumerable<OrderDto>>.Fail(401, "Unauthorized user."));

        var orders = await orderService.GetOrdersForUserAsync(email);
        return Ok(ApiResponse<IEnumerable<OrderDto>>.Success(orders, "Orders retrieved successfully."));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ApiResponse<OrderDto>>> GetOrderById(int id)
    {
        var email = User.FindFirstValue(ClaimTypes.Email);
        if (string.IsNullOrEmpty(email))
            return Unauthorized(ApiResponse<OrderDto>.Fail(401, "Unauthorized user."));

        try
        {
            var order = await orderService.GetOrderByIdAsync(id, email);
            return Ok(ApiResponse<OrderDto>.Success(order, "Order retrieved successfully."));
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(ApiResponse<OrderDto>.Fail(404, ex.Message));
        }
    }

    [AllowAnonymous]
    [HttpGet("deliveryMethods")]
    public async Task<ActionResult<ApiResponse<IEnumerable<DeliveryMethodDto>>>> GetDeliveryMethods()
    {
        var deliveryMethods = await orderService.GetDeliveryMethodsAsync();
        return Ok(ApiResponse<IEnumerable<DeliveryMethodDto>>.Success(deliveryMethods, "Delivery methods retrieved successfully."));
    }
}
