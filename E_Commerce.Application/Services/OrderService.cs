using AutoMapper;
using E_Commerce.Application.DTOs.Order;
using E_Commerce.Application.Specifications;
using E_Commerce.Domain.Contracts;
using E_Commerce.Domain.Entities;
using E_Commerce.Domain.Entities.Order;

namespace E_Commerce.Application.Services;

public class OrderService(
    IBasketRepository basketRepository,
    IUnitOfWork unitOfWork,
    IMapper mapper) : IOrderService
{
    public async Task<OrderDto> CreateOrderAsync(OrderRequestDto orderRequest, string userEmail)
    {
        // 1. Map the provided shipping address to the OrderAddress entity.
        var shippingAddress = mapper.Map<OrderAddress>(orderRequest.Address);

        // 2. Retrieve the basket and validate its existence.
        var basket = await basketRepository.GetBasketAsync(orderRequest.BasketId)
            ?? throw new KeyNotFoundException($"Basket with id '{orderRequest.BasketId}' was not found.");

        if (basket.Items.Count == 0)
            throw new InvalidOperationException("Basket is empty.");

        // 3. Create a list of OrderItems by fetching product details from the database and validating each product.
        var productRepo = unitOfWork.GetRepository<Product, int>();
        var orderItems = new List<OrderItem>();

        foreach (var item in basket.Items)
        {
            var product = await productRepo.GetByIdAsync(item.Id)
                ?? throw new KeyNotFoundException($"Product with id '{item.Id}' was not found.");

            var productItemOrdered = new ProductItemOrdered
            {
                ProductId = product.Id,
                ProductName = product.Name,
                PictureUrl = product.PictureUrl
            };

            orderItems.Add(new OrderItem
            {
                Product = productItemOrdered,
                Price = product.Price,
                Quantity = item.Quantity
            });
        }

        // 4. Retrieve the selected DeliveryMethod and validate its existence.
        var deliveryMethodRepo = unitOfWork.GetRepository<DeliveryMethod, int>();
        var deliveryMethod = await deliveryMethodRepo.GetByIdAsync(orderRequest.DeliveryMethodId)
            ?? throw new KeyNotFoundException($"Delivery method with id '{orderRequest.DeliveryMethodId}' was not found.");

        // 5. Calculate the SubTotal based on the items and their quantities.
        var subTotal = orderItems.Sum(i => i.Price * i.Quantity);

        // 6. Create a new Order with all relevant details and save it.
        var order = new Order
        {
            UserEmail = userEmail,
            OrderDate = DateTimeOffset.Now,
            Status = OrderStatus.Pending,
            ShippingAddress = shippingAddress,
            DeliveryMethodId = deliveryMethod.Id,
            DeliveryMethod = deliveryMethod,
            Items = orderItems,
            SubTotal = subTotal
        };

        var orderRepo = unitOfWork.GetRepository<Order, int>();
        orderRepo.Add(order);
        await unitOfWork.SaveChangesAsync();

        // 7. Return an Order DTO.
        return mapper.Map<OrderDto>(order);
    }

    public async Task<IEnumerable<OrderDto>> GetOrdersForUserAsync(string userEmail)
    {
        var spec = new OrderSpecification(userEmail);
        var orders = await unitOfWork.GetRepository<Order, int>().GetAllWithSpecAsync(spec);
        return mapper.Map<IEnumerable<OrderDto>>(orders);
    }

    public async Task<OrderDto> GetOrderByIdAsync(int orderId, string userEmail)
    {
        var spec = new OrderSpecification(orderId, userEmail);
        var order = await unitOfWork.GetRepository<Order, int>().GetByIdWithSpecAsync(spec)
            ?? throw new KeyNotFoundException($"Order with id '{orderId}' was not found.");

        return mapper.Map<OrderDto>(order);
    }

    public async Task<IEnumerable<DeliveryMethodDto>> GetDeliveryMethodsAsync()
    {
        var deliveryMethods = await unitOfWork.GetRepository<DeliveryMethod, int>().GetAllAsync();
        return mapper.Map<IEnumerable<DeliveryMethodDto>>(deliveryMethods);
    }
}
