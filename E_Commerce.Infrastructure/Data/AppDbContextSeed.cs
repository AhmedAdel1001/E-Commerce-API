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
            // If Session 02 brands exist and ID starts at 1, seeding is already complete and idempotent
            var hmExisting = await context.ProductBrands.FirstOrDefaultAsync(b => b.Name == "H&M");
            if (hmExisting != null && hmExisting.Id == 1 && await context.Products.CountAsync() == 13)
            {
                logger?.LogInformation("Database already seeded with Session 02 data.");
                return;
            }

            // Clean previous/test data to reset identity cleanly to 1
            if (await context.Products.AnyAsync())
            {
                context.Products.RemoveRange(context.Products);
                await context.SaveChangesAsync();
                try { await context.Database.ExecuteSqlRawAsync("DBCC CHECKIDENT ('Products', RESEED, 0);"); } catch { }
            }

            if (await context.ProductBrands.AnyAsync())
            {
                context.ProductBrands.RemoveRange(context.ProductBrands);
                await context.SaveChangesAsync();
                try { await context.Database.ExecuteSqlRawAsync("DBCC CHECKIDENT ('ProductBrands', RESEED, 0);"); } catch { }
            }

            if (await context.ProductTypes.AnyAsync())
            {
                context.ProductTypes.RemoveRange(context.ProductTypes);
                await context.SaveChangesAsync();
                try { await context.Database.ExecuteSqlRawAsync("DBCC CHECKIDENT ('ProductTypes', RESEED, 0);"); } catch { }
            }

            // 1. Seed Brands (6)
            var brands = new List<ProductBrand>
            {
                new() { Name = "H&M" },
                new() { Name = "ZARA" },
                new() { Name = "Nike" },
                new() { Name = "Activ" },
                new() { Name = "Mango" },
                new() { Name = "Levi's" }
            };

            await context.ProductBrands.AddRangeAsync(brands);
            await context.SaveChangesAsync();

            // 2. Seed Types (4)
            var types = new List<ProductType>
            {
                new() { Name = "Tops" },
                new() { Name = "Bottoms" },
                new() { Name = "Outerwear & Dresses" },
                new() { Name = "Accessories & Footwear" }
            };

            await context.ProductTypes.AddRangeAsync(types);
            await context.SaveChangesAsync();

            // 3. Seed Products (13)
            var hm = brands.First(b => b.Name == "H&M").Id;
            var zara = brands.First(b => b.Name == "ZARA").Id;
            var nike = brands.First(b => b.Name == "Nike").Id;
            var activ = brands.First(b => b.Name == "Activ").Id;
            var mango = brands.First(b => b.Name == "Mango").Id;
            var levis = brands.First(b => b.Name == "Levi's").Id;

            var tops = types.First(t => t.Name == "Tops").Id;
            var bottoms = types.First(t => t.Name == "Bottoms").Id;
            var outerwear = types.First(t => t.Name == "Outerwear & Dresses").Id;
            var accessories = types.First(t => t.Name == "Accessories & Footwear").Id;

            var products = new List<Product>
            {
                new()
                {
                    Name = "Classic White T-Shirt",
                    Description = "Classic white cotton t-shirt with a comfortable regular fit.",
                    PictureUrl = "images/products/ClassicWhiteTShirt.jpeg",
                    Price = 120.00m,
                    BrandId = hm,
                    TypeId = tops
                },
                new()
                {
                    Name = "Slim Fit Jeans",
                    Description = "Modern slim fit denim jeans crafted from stretch cotton.",
                    PictureUrl = "images/products/SlimFitJeans.jpg",
                    Price = 350.00m,
                    BrandId = zara,
                    TypeId = bottoms
                },
                new()
                {
                    Name = "Denim Jacket",
                    Description = "Classic blue denim trucker jacket with button-front closure.",
                    PictureUrl = "images/products/DenimJacket.jpg",
                    Price = 500.00m,
                    BrandId = zara,
                    TypeId = outerwear
                },
                new()
                {
                    Name = "Cotton Hoodie",
                    Description = "Cozy pullover fleece hoodie with kangaroo pocket.",
                    PictureUrl = "images/products/CottonHoodie.jpg",
                    Price = 400.00m,
                    BrandId = nike,
                    TypeId = tops
                },
                new()
                {
                    Name = "Formal Blazer",
                    Description = "Tailored structured blazer suitable for formal and business occasions.",
                    PictureUrl = "images/products/FormalBlazer.jpg",
                    Price = 850.00m,
                    BrandId = activ,
                    TypeId = outerwear
                },
                new()
                {
                    Name = "Summer Floral Dress",
                    Description = "Lightweight breezy floral print dress perfect for warm weather.",
                    PictureUrl = "images/products/SummerFloralDress.jpg",
                    Price = 450.00m,
                    BrandId = mango,
                    TypeId = outerwear
                },
                new()
                {
                    Name = "Men's Leather Jacket",
                    Description = "Premium genuine leather biker jacket with asymmetric zip.",
                    PictureUrl = "images/products/MensLeatherJacket.jpg",
                    Price = 1200.00m,
                    BrandId = levis,
                    TypeId = outerwear
                },
                new()
                {
                    Name = "Casual Sneakers",
                    Description = "Everyday athletic sneakers offering all-day cushioning and style.",
                    PictureUrl = "images/products/CasualSneakers.jpg",
                    Price = 600.00m,
                    BrandId = nike,
                    TypeId = accessories
                },
                new()
                {
                    Name = "Classic Black Dress Pants",
                    Description = "Elegant black tailored trousers with pressed creases.",
                    PictureUrl = "images/products/ClassicBlackDressPants.jpg",
                    Price = 400.00m,
                    BrandId = hm,
                    TypeId = bottoms
                },
                new()
                {
                    Name = "Knitted Sweater",
                    Description = "Soft ribbed crewneck sweater knitted from warm yarn.",
                    PictureUrl = "images/products/KnittedSweater.jpg",
                    Price = 380.00m,
                    BrandId = zara,
                    TypeId = tops
                },
                new()
                {
                    Name = "Men's Polo Shirt",
                    Description = "Sporty collared polo shirt in breathable pique cotton.",
                    PictureUrl = "images/products/MensPoloShirt.jpg",
                    Price = 200.00m,
                    BrandId = activ,
                    TypeId = tops
                },
                new()
                {
                    Name = "Women's Trench Coat",
                    Description = "Double-breasted belted trench coat crafted from water-resistant fabric.",
                    PictureUrl = "images/products/WomensTrenchCoat.jpeg",
                    Price = 950.00m,
                    BrandId = mango,
                    TypeId = outerwear
                },
                new()
                {
                    Name = "Wool Scarf",
                    Description = "Warm fringed winter scarf woven from pure wool.",
                    PictureUrl = "images/products/WoolScarf.jpg",
                    Price = 150.00m,
                    BrandId = zara,
                    TypeId = accessories
                }
            };

            await context.Products.AddRangeAsync(products);
            await context.SaveChangesAsync();

            logger?.LogInformation("Successfully seeded 6 Brands, 4 Types, and 13 Products starting at ID 1.");
        }
        catch (Exception ex)
        {
            logger?.LogError(ex, "An error occurred while seeding initial data.");
            throw;
        }
    }
}
