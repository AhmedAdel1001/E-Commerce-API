using E_Commerce.Application.DTOs.Order;

namespace E_Commerce.Application.Services;

public interface IOrderService
{
    Task<OrderDto> CreateOrderAsync(OrderRequestDto orderRequest, string userEmail);
    Task<IEnumerable<OrderDto>> GetOrdersForUserAsync(string userEmail);
    Task<OrderDto> GetOrderByIdAsync(int orderId, string userEmail);
    Task<IEnumerable<DeliveryMethodDto>> GetDeliveryMethodsAsync();
}
