using Food_Hub.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Food_Hub.Infrastructure.Persistence.EntityConfigurations
{
    public class ApplicationUserConfiguration : IEntityTypeConfiguration<ApplicationUser>
    {
        public void Configure(EntityTypeBuilder<ApplicationUser> builder)
        {
            // Note: Base Identity configuration is handled by IdentityDbContext
            // We only configure additional relationships here

            // One-to-One: ApplicationUser -> Customer
            builder.HasOne(u => u.Customer)
                .WithOne(c => c.User)
                .HasForeignKey<Customer>(c => c.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            // One-to-One: ApplicationUser -> Restaurant
            builder.HasOne(u => u.Restaurant)
                .WithOne(r => r.User)
                .HasForeignKey<Restaurant>(r => r.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            // One-to-One: ApplicationUser -> UserPhoto
            builder.HasOne(u => u.UserPhoto)
                .WithOne(p => p.User)
                .HasForeignKey<UserPhoto>(p => p.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            // One-to-Many: ApplicationUser -> Addresses
            builder.HasMany(u => u.Addresses)
                .WithOne(a => a.User)
                .HasForeignKey(a => a.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            // One-to-Many: ApplicationUser (as Customer) -> Orders
            builder.HasMany(u => u.CustomerOrders)
                .WithOne(o => o.Customer)
                .HasForeignKey(o => o.CustomerId)
                .OnDelete(DeleteBehavior.Restrict);

            // One-to-Many: ApplicationUser (as Merchant) -> Orders
            builder.HasMany(u => u.MerchantOrders)
                .WithOne(o => o.Merchant)
                .HasForeignKey(o => o.MerchantId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}

