using AutoMapper;
using E_Commerce.Application.DTOs;
using E_Commerce.Domain.Contracts;
using E_Commerce.Domain.Entities;

namespace E_Commerce.Application.Services;

public class ProductService(IUnitOfWork unitOfWork, IMapper mapper) : IProductService
{
    public async Task<IEnumerable<ProductDto>> GetAllProductsAsync()
    {
        var products = await unitOfWork.GetRepository<Product, int>().GetAllAsync();
        return mapper.Map<IEnumerable<ProductDto>>(products);
    }

    public async Task<ProductDto?> GetProductByIdAsync(int id)
    {
        var product = await unitOfWork.GetRepository<Product, int>().GetByIdAsync(id);
        return mapper.Map<ProductDto?>(product);
    }

    public async Task<IEnumerable<BrandDto>> GetAllBrandsAsync()
    {
        var brands = await unitOfWork.GetRepository<ProductBrand, int>().GetAllAsync();
        return mapper.Map<IEnumerable<BrandDto>>(brands);
    }

    public async Task<IEnumerable<TypeDto>> GetAllTypesAsync()
    {
        var types = await unitOfWork.GetRepository<ProductType, int>().GetAllAsync();
        return mapper.Map<IEnumerable<TypeDto>>(types);
    }
}
