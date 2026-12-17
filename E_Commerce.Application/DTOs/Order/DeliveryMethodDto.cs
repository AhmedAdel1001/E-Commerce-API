namespace E_Commerce.Application.DTOs.Order;

public class DeliveryMethodDto
{
    public int Id { get; set; }
    public string ShortName { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string DeliveryTime { get; set; } = string.Empty;
    public decimal Price { get; set; }
}
