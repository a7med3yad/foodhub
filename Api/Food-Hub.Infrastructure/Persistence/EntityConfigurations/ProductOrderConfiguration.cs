using Food_Hub.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Food_Hub.Infrastructure.Persistence.EntityConfigurations
{
    public class ProductOrderConfiguration : IEntityTypeConfiguration<ProductOrder>
    {
        public void Configure(EntityTypeBuilder<ProductOrder> builder)
        {
            builder.ToTable("ProductOrders");

            // Primary Key
            builder.HasKey(po => po.ProductOrderId);

            builder.Property(po => po.ProductOrderId)
                .ValueGeneratedOnAdd();

            // Properties
            builder.Property(po => po.OrderId)
                .IsRequired();

            builder.Property(po => po.ProductDetailId)
                .IsRequired();

            builder.Property(po => po.Quantity)
                .IsRequired();

            builder.Property(po => po.TotalPrice)
                .IsRequired()
                .HasPrecision(18, 2);

            builder.Property(po => po.IsDeleted)
                .IsRequired()
                .HasDefaultValue(false);

            // Relationships
            builder.HasOne(po => po.Order)
                .WithMany(o => o.ProductOrders)
                .HasForeignKey(po => po.OrderId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(po => po.ProductDetail)
                .WithMany(pd => pd.ProductOrders)
                .HasForeignKey(po => po.ProductDetailId)
                .OnDelete(DeleteBehavior.Restrict);

            // Indexes
            builder.HasIndex(po => po.OrderId);
            builder.HasIndex(po => po.ProductDetailId);

            // Query Filter
            builder.HasQueryFilter(po => !po.IsDeleted);
        }
    }
}

