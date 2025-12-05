using Food_Hub.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Food_Hub.Infrastructure.Persistence.EntityConfigurations
{
    public class CategoryOfProductConfiguration : IEntityTypeConfiguration<CategoryOfProduct>
    {
        public void Configure(EntityTypeBuilder<CategoryOfProduct> builder)
        {
            builder.ToTable("CategoryOfProducts");

            // Primary Key
            builder.HasKey(c => c.CategoryOfProductId);

            builder.Property(c => c.CategoryOfProductId)
                .ValueGeneratedOnAdd();

            // Properties
            builder.Property(c => c.CategoryOfProductName)
                .IsRequired()
                .HasMaxLength(200);

            builder.Property(c => c.IsDeleted)
                .IsRequired()
                .HasDefaultValue(false);

            // Relationships
            builder.HasMany(c => c.ProductCategories)
                .WithOne(pc => pc.Category)
                .HasForeignKey(pc => pc.CategoryOfProductId)
                .OnDelete(DeleteBehavior.Restrict);

            // Indexes
            builder.HasIndex(c => c.CategoryOfProductName)
                .IsUnique();

            // Query Filter
            builder.HasQueryFilter(c => !c.IsDeleted);
        }
    }
}

