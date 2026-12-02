using AutoMapper;
using E_Commerce.Application.DTOs;
using E_Commerce.Application.Specifications;
using E_Commerce.Domain.Contracts;
using E_Commerce.Domain.Entities;

namespace E_Commerce.Application.Services;

public class ProductService(IUnitOfWork unitOfWork, IMapper mapper) : IProductService
{
    public async Task<PaginationResponse<ProductDto>> GetAllProductsAsync(ProductSpecParams specParams)
    {
        var repo = unitOfWork.GetRepository<Product, int>();
        var spec = new ProductWithBrandAndTypeSpecification(specParams);
        var countSpec = new ProductWithFiltersForCountSpecification(specParams);

        var products = await repo.GetAllWithSpecAsync(spec);
        var totalCount = await repo.GetCountAsync(countSpec);
        var data = mapper.Map<IReadOnlyList<ProductDto>>(products);

        return new PaginationResponse<ProductDto>(specParams.PageIndex, specParams.PageSize, totalCount, data);
    }

    public async Task<ProductDto?> GetProductByIdAsync(int id)
    {
        var spec = new ProductWithBrandAndTypeSpecification(id);
        var product = await unitOfWork.GetRepository<Product, int>().GetByIdWithSpecAsync(spec);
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
