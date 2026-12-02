using E_Commerce.Domain.Entities;
using E_Commerce.Domain.Specifications;

namespace E_Commerce.Application.Specifications;

public class ProductWithBrandAndTypeSpecification : BaseSpecification<Product>
{
    public ProductWithBrandAndTypeSpecification(ProductSpecParams specParams)
        : base(p =>
            (!specParams.BrandId.HasValue || p.BrandId == specParams.BrandId.Value) &&
            (!specParams.TypeId.HasValue || p.TypeId == specParams.TypeId.Value) &&
            (string.IsNullOrEmpty(specParams.Search) || p.Name.ToLower().Contains(specParams.Search)))
    {
        AddInclude(p => p.Brand);
        AddInclude(p => p.Type);

        switch (specParams.Sort?.ToLower())
        {
            case "nameasc":
                AddOrderBy(p => p.Name);
                break;
            case "namedesc":
                AddOrderByDescending(p => p.Name);
                break;
            case "priceasc":
                AddOrderBy(p => p.Price);
                break;
            case "pricedesc":
                AddOrderByDescending(p => p.Price);
                break;
            default:
                AddOrderBy(p => p.Name);
                break;
        }

        ApplyPagination(specParams.PageSize * (specParams.PageIndex - 1), specParams.PageSize);
    }

    public ProductWithBrandAndTypeSpecification(int id)
        : base(p => p.Id == id)
    {
        AddInclude(p => p.Brand);
        AddInclude(p => p.Type);
    }
}
