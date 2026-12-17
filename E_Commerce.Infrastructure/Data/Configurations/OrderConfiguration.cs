using E_Commerce.Domain.Entities.Order;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace E_Commerce.Infrastructure.Data.Configurations;

public class OrderConfiguration : IEntityTypeConfiguration<Order>
{
    public void Configure(EntityTypeBuilder<Order> builder)
    {
        builder.Property(o => o.SubTotal).HasColumnType("decimal(8,2)");

        builder.Property(o => o.Status)
            .HasConversion(
                s => s.ToString(),
                s => Enum.Parse<OrderStatus>(s));

        builder.OwnsOne(o => o.ShippingAddress, address =>
        {
            address.WithOwner();
            address.Property(a => a.FirstName).HasMaxLength(50);
            address.Property(a => a.LastName).HasMaxLength(50);
            address.Property(a => a.Street).HasMaxLength(50);
            address.Property(a => a.City).HasMaxLength(50);
            address.Property(a => a.Country).HasMaxLength(50);
        });

        builder.HasOne(o => o.DeliveryMethod)
            .WithMany()
            .HasForeignKey(o => o.DeliveryMethodId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(o => o.Items)
            .WithOne()
            .OnDelete(DeleteBehavior.Cascade);

        builder.Ignore(o => o.Total);
    }
}
