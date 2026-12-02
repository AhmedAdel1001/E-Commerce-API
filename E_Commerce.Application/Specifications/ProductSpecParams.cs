namespace E_Commerce.Application.Specifications;

public class ProductSpecParams
{
    private const int MaxPageSize = 20;
    private int _pageIndex = 1;
    private int _pageSize = 5;
    private string? _search;

    public int? BrandId { get; set; }
    public int? TypeId { get; set; }
    public string? Sort { get; set; }

    public string? Search
    {
        get => _search;
        set => _search = value?.Trim().ToLower();
    }

    public int PageIndex
    {
        get => _pageIndex;
        set => _pageIndex = value < 1 ? 1 : value;
    }

    public int PageSize
    {
        get => _pageSize;
        set => _pageSize = value < 1 ? 5 : (value > MaxPageSize ? MaxPageSize : value);
    }
}
