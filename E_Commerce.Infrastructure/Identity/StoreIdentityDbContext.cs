using E_Commerce.Domain.Entities.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace E_Commerce.Infrastructure.Identity;

public class StoreIdentityDbContext(DbContextOptions<StoreIdentityDbContext> options)
    : IdentityDbContext<ApplicationUser>(options)
{
    public DbSet<Address> Addresses => Set<Address>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<Address>(entity =>
        {
            entity.ToTable("Addresses");
            entity.HasKey(a => a.Id);

            entity.HasOne(a => a.ApplicationUser)
                .WithOne(u => u.Address)
                .HasForeignKey<Address>(a => a.ApplicationUserId)
                .OnDelete(DeleteBehavior.Cascade);
        });
    }
}
