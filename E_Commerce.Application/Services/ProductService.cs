using E_Commerce.Domain.Contracts;
using E_Commerce.Domain.Entities;

namespace E_Commerce.Application.Services;

public class ProductService : IProductService
{
    private readonly IUnitOfWork _unitOfWork;

    public ProductService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<IReadOnlyList<Product>> GetProductsAsync()
    {
        return await _unitOfWork.Repository<Product>().GetAllAsync();
    }

    public async Task<Product?> GetProductByIdAsync(int id)
    {
        return await _unitOfWork.Repository<Product>().GetByIdAsync(id);
    }

    public async Task<IReadOnlyList<ProductBrand>> GetBrandsAsync()
    {
        return await _unitOfWork.Repository<ProductBrand>().GetAllAsync();
    }

    public async Task<IReadOnlyList<ProductType>> GetTypesAsync()
    {
        return await _unitOfWork.Repository<ProductType>().GetAllAsync();
    }
}
