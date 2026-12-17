using E_Commerce.Application.DTOs.Identity;

namespace E_Commerce.Application.DTOs.Order;

public class OrderRequestDto
{
    public string BasketId { get; set; } = string.Empty;
    public int DeliveryMethodId { get; set; }
    public AddressDto Address { get; set; } = new();
}
