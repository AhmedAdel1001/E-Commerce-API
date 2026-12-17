using E_Commerce.Domain.Entities.Order;
using E_Commerce.Domain.Specifications;

namespace E_Commerce.Application.Specifications;

public class OrderSpecification : BaseSpecification<Order>
{
    public OrderSpecification(string userEmail)
        : base(o => o.UserEmail == userEmail)
    {
        AddInclude(o => o.Items);
        AddInclude(o => o.DeliveryMethod);
        AddOrderByDescending(o => o.OrderDate);
    }

    public OrderSpecification(int orderId, string userEmail)
        : base(o => o.Id == orderId && o.UserEmail == userEmail)
    {
        AddInclude(o => o.Items);
        AddInclude(o => o.DeliveryMethod);
    }
}
