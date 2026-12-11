using System.ComponentModel.DataAnnotations;

namespace E_Commerce.Application.DTOs.Basket;

public class CustomerBasketDto
{
    [Required]
    public string Id { get; set; } = string.Empty;

    public ICollection<BasketItemDto> Items { get; set; } = [];
}
