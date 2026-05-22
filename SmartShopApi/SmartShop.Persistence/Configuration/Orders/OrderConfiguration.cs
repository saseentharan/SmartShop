using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SmartShop.Domain.Entities.Orders;

namespace SmartShop.Persistence.Configuration.Orders
{
    public class OrderConfiguration : IEntityTypeConfiguration<Order>
    {
        public void Configure(EntityTypeBuilder<Order> builder)
        {
            builder.HasKey(o => o.Id);

            builder.Property(o => o.OrderNumber).IsRequired().HasMaxLength(50);
            builder.HasIndex(o => o.OrderNumber).IsUnique();
            builder.Property(o => o.OrderDate).IsRequired();
            builder.Property(o => o.TotalAmount).HasPrecision(12, 2).IsRequired();
            builder.Property(o => o.ShippingAddress).IsRequired().HasMaxLength(500);
            builder.Property(o => o.BillingAddress).IsRequired().HasMaxLength(500);

            builder.HasOne(o => o.User)
                .WithMany(u => u.Orders)
                .HasForeignKey(o => o.UserId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
