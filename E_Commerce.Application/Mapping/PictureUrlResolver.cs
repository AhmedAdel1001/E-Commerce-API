using AutoMapper;
using E_Commerce.Application.DTOs;
using E_Commerce.Domain.Entities;
using Microsoft.Extensions.Configuration;

namespace E_Commerce.Application.Mapping;

public class PictureUrlResolver : IValueResolver<Product, ProductDto, string>
{
    private readonly IConfiguration? _configuration;

    public PictureUrlResolver()
    {
    }

    public PictureUrlResolver(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public string Resolve(Product source, ProductDto destination, string destMember, ResolutionContext context)
    {
        if (string.IsNullOrEmpty(source.PictureUrl))
            return string.Empty;

        var baseUrl = _configuration?["Urls:BaseUrl"] 
                   ?? _configuration?["BaseUrl"] 
                   ?? "https://localhost:7180/";

        return $"{baseUrl.TrimEnd('/')}/{source.PictureUrl.TrimStart('/')}";
    }
}
