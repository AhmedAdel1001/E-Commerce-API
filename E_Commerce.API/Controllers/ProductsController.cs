using E_Commerce.API.Filters;
using E_Commerce.Application.DTOs;
using E_Commerce.Application.Services;
using E_Commerce.Application.Specifications;
using Microsoft.AspNetCore.Mvc;

namespace E_Commerce.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductsController(IProductService productService) : ControllerBase
{
    [Cached(60)]
    [HttpGet]
    public async Task<ActionResult<ApiResponse<PaginationResponse<ProductDto>>>> GetAllProducts([FromQuery] ProductSpecParams specParams)
    {
        var result = await productService.GetAllProductsAsync(specParams);
        return Ok(ApiResponse<PaginationResponse<ProductDto>>.Success(result, "Products retrieved successfully."));
    }

    [Cached(60)]
    [HttpGet("{id:int}")]
    public async Task<ActionResult<ApiResponse<ProductDto>>> GetProduct(int id)
    {
        if (id <= 0)
            return BadRequest(ApiResponse<ProductDto>.Fail(400, "Invalid product ID."));

        var product = await productService.GetProductByIdAsync(id);
        if (product is null)
            return NotFound(ApiResponse<ProductDto>.Fail(404, $"Product with ID {id} was not found."));

        return Ok(ApiResponse<ProductDto>.Success(product, "Product retrieved successfully."));
    }

    [Cached(60)]
    [HttpGet("brands")]
    public async Task<ActionResult<ApiResponse<IEnumerable<BrandDto>>>> GetAllBrands()
    {
        var brands = await productService.GetAllBrandsAsync();
        return Ok(ApiResponse<IEnumerable<BrandDto>>.Success(brands, "Brands retrieved successfully."));
    }

    [Cached(60)]
    [HttpGet("types")]
    public async Task<ActionResult<ApiResponse<IEnumerable<TypeDto>>>> GetAllTypes()
    {
        var types = await productService.GetAllTypesAsync();
        return Ok(ApiResponse<IEnumerable<TypeDto>>.Success(types, "Types retrieved successfully."));
    }
}
