using AutoMapper;
using E_Commerce.Application.DTOs;
using E_Commerce.Application.DTOs.Basket;
using E_Commerce.Application.DTOs.Identity;
using E_Commerce.Application.DTOs.Order;
using E_Commerce.Domain.Entities;
using E_Commerce.Domain.Entities.Basket;
using E_Commerce.Domain.Entities.Identity;
using E_Commerce.Domain.Entities.Order;

namespace E_Commerce.Application.Mapping;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<Product, ProductDto>()
            .ForMember(d => d.ProductBrand, o => o.MapFrom(s => s.Brand.Name))
            .ForMember(d => d.ProductType, o => o.MapFrom(s => s.Type.Name))
            .ForMember(d => d.PictureUrl, o => o.MapFrom<PictureUrlResolver>());

        CreateMap<ProductBrand, BrandDto>();
        CreateMap<ProductType, TypeDto>();

        CreateMap<CustomerBasket, CustomerBasketDto>().ReverseMap();
        CreateMap<BasketItem, BasketItemDto>().ReverseMap();

        CreateMap<Address, AddressDto>().ReverseMap();

        CreateMap<AddressDto, OrderAddress>().ReverseMap();
        CreateMap<DeliveryMethod, DeliveryMethodDto>();
        CreateMap<OrderItem, OrderItemDto>()
            .ForMember(d => d.ProductName, o => o.MapFrom(s => s.Product.ProductName))
            .ForMember(d => d.PictureUrl, o => o.MapFrom(s => s.Product.PictureUrl));
        CreateMap<Order, OrderDto>()
            .ForMember(d => d.Address, o => o.MapFrom(s => s.ShippingAddress))
            .ForMember(d => d.DeliveryMethod, o => o.MapFrom(s => s.DeliveryMethod.ShortName))
            .ForMember(d => d.OrderStatus, o => o.MapFrom(s => s.Status.ToString()));
    }
}
