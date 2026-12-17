using E_Commerce.Application.DTOs.Identity;

namespace E_Commerce.Application.DTOs.Order;

public class OrderDto
{
    public int Id { get; set; }
    public string UserEmail { get; set; } = string.Empty;
    public ICollection<OrderItemDto> Items { get; set; } = new List<OrderItemDto>();
    public AddressDto Address { get; set; } = new();
    public string DeliveryMethod { get; set; } = string.Empty;
    public string OrderStatus { get; set; } = string.Empty;
    public DateTimeOffset OrderDate { get; set; }
    public decimal SubTotal { get; set; }
    public decimal Total { get; set; }
}
