using E_Commerce.Domain.Entities.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace E_Commerce.Infrastructure.Identity;

public static class IdentityDbContextSeed
{
    public static async Task SeedAsync(
        UserManager<ApplicationUser> userManager,
        RoleManager<IdentityRole> roleManager,
        ILoggerFactory? loggerFactory = null)
    {
        var logger = loggerFactory?.CreateLogger("IdentityDbContextSeed");

        try
        {
            if (!await roleManager.Roles.AnyAsync())
            {
                await roleManager.CreateAsync(new IdentityRole("Admin"));
                await roleManager.CreateAsync(new IdentityRole("SuperAdmin"));
                logger?.LogInformation("Seeded default roles: Admin, SuperAdmin.");
            }

            if (!await userManager.Users.AnyAsync())
            {
                var user = new ApplicationUser
                {
                    DisplayName = "Mohamed",
                    UserName = "mohamed",
                    Email = "mohamed@ecommerce.com",
                    PhoneNumber = "01000000000",
                    EmailConfirmed = true
                };

                var result = await userManager.CreateAsync(user, "Pa$$w0rd");
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(user, "SuperAdmin");
                    logger?.LogInformation("Seeded default user Mohamed with SuperAdmin role.");
                }
            }
        }
        catch (Exception ex)
        {
            logger?.LogError(ex, "An error occurred while seeding Identity data.");
            throw;
        }
    }
}
