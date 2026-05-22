using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SmartShop.Domain.Entities.Auth;

namespace SmartShop.Persistence.Configuration.Auth
{
    public class UserRoleConfiguration : IEntityTypeConfiguration<UserRole>
    {
        public void Configure(EntityTypeBuilder<UserRole> builder)
        {
            builder.ToTable("UserRoles");

            builder.HasKey(ur => ur.Id);

            builder.Property(ur => ur.Role)
                .IsRequired()
                .HasMaxLength(50);

            builder.Property(ur => ur.CreatedAt)
                .IsRequired();

            builder.Property(ur => ur.UpdatedAt)
                .IsRequired();

            // Relationship: UserRole belongs to one User
            builder.HasOne(ur => ur.User)
                .WithMany(u => u.UserRoles)
                .HasForeignKey(ur => ur.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}