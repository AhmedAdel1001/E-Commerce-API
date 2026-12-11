using AutoMapper;
using E_Commerce.Application.DTOs;
using E_Commerce.Application.DTOs.Basket;
using E_Commerce.Application.DTOs.Identity;
using E_Commerce.Domain.Entities;
using E_Commerce.Domain.Entities.Basket;
using E_Commerce.Domain.Entities.Identity;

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
    }
}
