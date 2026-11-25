using E_Commerce.Domain.Entities;

namespace E_Commerce.Application.Services;

public interface IProductService
{
    Task<IReadOnlyList<Product>> GetProductsAsync();
    Task<Product?> GetProductByIdAsync(int id);
    Task<IReadOnlyList<ProductBrand>> GetBrandsAsync();
    Task<IReadOnlyList<ProductType>> GetTypesAsync();
}
