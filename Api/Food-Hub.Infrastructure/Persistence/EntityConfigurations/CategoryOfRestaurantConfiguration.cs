using Food_Hub.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Food_Hub.Infrastructure.Persistence.EntityConfigurations
{
    public class CategoryOfRestaurantConfiguration : IEntityTypeConfiguration<CategoryOfRestaurant>
    {
        public void Configure(EntityTypeBuilder<CategoryOfRestaurant> builder)
        {
            builder.ToTable("CategoryOfRestaurants");

            // Primary Key
            builder.HasKey(c => c.CategoryOfRestaurantId);

            builder.Property(c => c.CategoryOfRestaurantId)
                .ValueGeneratedOnAdd();

            // Properties
            builder.Property(c => c.CategoryOfRestaurantName)
                .IsRequired()
                .HasMaxLength(200);

            builder.Property(c => c.IsDeleted)
                .IsRequired()
                .HasDefaultValue(false);

            // Relationships
            builder.HasMany(c => c.RestaurantCategories)
                .WithOne(rc => rc.CategoryOfRestaurant)
                .HasForeignKey(rc => rc.CategoryOfRestaurantId)
                .OnDelete(DeleteBehavior.Restrict);

            // Indexes
            builder.HasIndex(c => c.CategoryOfRestaurantName)
                .IsUnique();

            // Query Filter
            builder.HasQueryFilter(c => !c.IsDeleted);
        }
    }
}

