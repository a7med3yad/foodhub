using Food_Hub.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Food_Hub.Infrastructure.Persistence.EntityConfigurations
{
    public class ProductCategoryConfiguration : IEntityTypeConfiguration<ProductCategory>
    {
        public void Configure(EntityTypeBuilder<ProductCategory> builder)
        {
            builder.ToTable("ProductCategories");

            // Composite Primary Key
            builder.HasKey(pc => new { pc.ProductId, pc.CategoryOfProductId });

            // Properties
            builder.Property(pc => pc.ProductId)
                .IsRequired();

            builder.Property(pc => pc.CategoryOfProductId)
                .IsRequired();

            builder.Property(pc => pc.IsDeleted)
                .IsRequired()
                .HasDefaultValue(false);

            // Relationships
            builder.HasOne(pc => pc.Product)
                .WithMany(p => p.ProductCategories)
                .HasForeignKey(pc => pc.ProductId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(pc => pc.Category)
                .WithMany(c => c.ProductCategories)
                .HasForeignKey(pc => pc.CategoryOfProductId)
                .OnDelete(DeleteBehavior.Restrict);

            // Indexes
            builder.HasIndex(pc => pc.ProductId);
            builder.HasIndex(pc => pc.CategoryOfProductId);

            // Query Filter
            builder.HasQueryFilter(pc => !pc.IsDeleted);
        }
    }
}

