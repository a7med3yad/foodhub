using Food_Hub.Core.Entities;
using Food_Hub.Core.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Food_Hub.Infrastructure.Persistence.EntityConfigurations
{
    public class OrderConfiguration : IEntityTypeConfiguration<Order>
    {
        public void Configure(EntityTypeBuilder<Order> builder)
        {
            builder.ToTable("Orders");

            // Primary Key
            builder.HasKey(o => o.OrderId);

            builder.Property(o => o.OrderId)
                .ValueGeneratedOnAdd();

            // Properties
            builder.Property(o => o.OrderDate)
                .IsRequired()
                .HasColumnType("datetime(6)");

            builder.Property(o => o.TotalPrice)
                .HasPrecision(18, 2);

            builder.Property(o => o.Tax)
                .HasPrecision(18, 2);

            builder.Property(o => o.PaidMoney)
                .HasPrecision(18, 2);

            builder.Property(o => o.OrderStatus)
                .IsRequired()
                .HasConversion<string>()
                .HasMaxLength(50)
                .HasDefaultValue(OrderState.Pending);

            builder.Property(o => o.CustomerId)
                .IsRequired()
                .HasMaxLength(450);

            builder.Property(o => o.MerchantId)
                .IsRequired()
                .HasMaxLength(450);

            builder.Property(o => o.BillingAddressId)
                .IsRequired();

            builder.Property(o => o.IsDeleted)
                .IsRequired()
                .HasDefaultValue(false);

            builder.Property(o => o.CreatedDate)
                .IsRequired()
                .HasColumnType("datetime(6)");

            builder.Property(o => o.DeletedDate)
                .HasColumnType("datetime(6)");

            // Relationships
            builder.HasOne(o => o.BillingAddress)
                .WithMany(a => a.Orders)
                .HasForeignKey(o => o.BillingAddressId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(o => o.Customer)
                .WithMany(u => u.CustomerOrders)
                .HasForeignKey(o => o.CustomerId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(o => o.Merchant)
                .WithMany(u => u.MerchantOrders)
                .HasForeignKey(o => o.MerchantId)
                .OnDelete(DeleteBehavior.Restrict);

            // Indexes
            builder.HasIndex(o => o.CustomerId);
            builder.HasIndex(o => o.MerchantId);
            builder.HasIndex(o => o.OrderDate);
            builder.HasIndex(o => o.OrderStatus);

            // Query Filter
            builder.HasQueryFilter(o => !o.IsDeleted);
        }
    }
}

