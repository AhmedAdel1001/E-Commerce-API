using E_Commerce.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace E_Commerce.Infrastructure.Data;

public class AppDbContextSeed
{
    public static async Task SeedAsync(AppDbContext context, ILoggerFactory? loggerFactory = null)
    {
        var logger = loggerFactory?.CreateLogger<AppDbContextSeed>();

        try
        {
            if (!await context.ProductBrands.AnyAsync())
            {
                var brands = new List<ProductBrand>
                {
                    new() { Name = "Nike" },
                    new() { Name = "Adidas" },
                    new() { Name = "Puma" },
                    new() { Name = "Sony" },
                    new() { Name = "Apple" }
                };

                await context.ProductBrands.AddRangeAsync(brands);
                await context.SaveChangesAsync();
            }

            if (!await context.ProductTypes.AnyAsync())
            {
                var types = new List<ProductType>
                {
                    new() { Name = "Boards" },
                    new() { Name = "Hats" },
                    new() { Name = "Gloves" },
                    new() { Name = "Shoes" },
                    new() { Name = "Electronics" }
                };

                await context.ProductTypes.AddRangeAsync(types);
                await context.SaveChangesAsync();
            }

            if (!await context.Products.AnyAsync())
            {
                var brands = await context.ProductBrands.ToListAsync();
                var types = await context.ProductTypes.ToListAsync();

                var nike = brands.First(b => b.Name == "Nike").Id;
                var adidas = brands.First(b => b.Name == "Adidas").Id;
                var puma = brands.First(b => b.Name == "Puma").Id;
                var sony = brands.First(b => b.Name == "Sony").Id;

                var boards = types.First(t => t.Name == "Boards").Id;
                var hats = types.First(t => t.Name == "Hats").Id;
                var gloves = types.First(t => t.Name == "Gloves").Id;
                var shoes = types.First(t => t.Name == "Shoes").Id;
                var electronics = types.First(t => t.Name == "Electronics").Id;

                var products = new List<Product>
                {
                    new()
                    {
                        Name = "Nike Pro Skateboard",
                        Description = "High performance wooden skateboard for street and park skating.",
                        PictureUrl = "images/products/sb-nike1.png",
                        Price = 120.00m,
                        BrandId = nike,
                        TypeId = boards
                    },
                    new()
                    {
                        Name = "Adidas Winter Beanie",
                        Description = "Warm knitted winter hat with embroidered logo.",
                        PictureUrl = "images/products/hat-adidas1.png",
                        Price = 25.50m,
                        BrandId = adidas,
                        TypeId = hats
                    },
                    new()
                    {
                        Name = "Puma Training Gloves",
                        Description = "Durable breathable gym gloves for weightlifting and fitness.",
                        PictureUrl = "images/products/gloves-puma1.png",
                        Price = 35.00m,
                        BrandId = puma,
                        TypeId = gloves
                    },
                    new()
                    {
                        Name = "Nike Air Running Shoes",
                        Description = "Comfortable lightweight running shoes with responsive cushioning.",
                        PictureUrl = "images/products/shoes-nike1.png",
                        Price = 180.00m,
                        BrandId = nike,
                        TypeId = shoes
                    },
                    new()
                    {
                        Name = "Sony Wireless Headphones",
                        Description = "Noise cancelling over-ear headphones with superior sound clarity.",
                        PictureUrl = "images/products/headphone-sony1.png",
                        Price = 249.99m,
                        BrandId = sony,
                        TypeId = electronics
                    }
                };

                await context.Products.AddRangeAsync(products);
                await context.SaveChangesAsync();
            }
        }
        catch (Exception ex)
        {
            logger?.LogError(ex, "An error occurred while seeding initial data.");
            throw;
        }
    }
}
