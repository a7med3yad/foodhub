using Food_Hub.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Food_Hub.Infrastructure.Persistence.EntityConfigurations
{
    public class ProductDetailConfiguration : IEntityTypeConfiguration<ProductDetail>
    {
        public void Configure(EntityTypeBuilder<ProductDetail> builder)
        {
            builder.ToTable("ProductDetails");

            // Primary Key
            builder.HasKey(pd => pd.ProductDetailId);

            builder.Property(pd => pd.ProductDetailId)
                .ValueGeneratedOnAdd();

            // Properties
            builder.Property(pd => pd.ProductId)
                .IsRequired();

            builder.Property(pd => pd.ProductDetailPrice)
                .IsRequired()
                .HasPrecision(18, 2);

            builder.Property(pd => pd.AvailableQuantity);

            builder.Property(pd => pd.IsDeleted)
                .IsRequired()
                .HasDefaultValue(false);

            // Relationships
            builder.HasOne(pd => pd.Product)
                .WithMany(p => p.ProductDetails)
                .HasForeignKey(pd => pd.ProductId)
                .OnDelete(DeleteBehavior.Cascade);

            // Indexes
            builder.HasIndex(pd => pd.ProductId);

            // Query Filter
            builder.HasQueryFilter(pd => !pd.IsDeleted);
        }
    }
}

