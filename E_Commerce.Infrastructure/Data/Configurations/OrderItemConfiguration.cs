using E_Commerce.Domain.Entities.Order;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace E_Commerce.Infrastructure.Data.Configurations;

public class OrderItemConfiguration : IEntityTypeConfiguration<OrderItem>
{
    public void Configure(EntityTypeBuilder<OrderItem> builder)
    {
        builder.Property(i => i.Price).HasColumnType("decimal(8,2)");

        builder.OwnsOne(i => i.Product, product =>
        {
            product.WithOwner();
            product.Property(p => p.ProductName).HasMaxLength(100);
            product.Property(p => p.PictureUrl).HasMaxLength(200);
        });
    }
}
