namespace E_Commerce.Domain.Entities.Order;

public class OrderItem : BaseEntity<int>
{
    public ProductItemOrdered Product { get; set; } = new();
    public decimal Price { get; set; }
    public int Quantity { get; set; }
}
