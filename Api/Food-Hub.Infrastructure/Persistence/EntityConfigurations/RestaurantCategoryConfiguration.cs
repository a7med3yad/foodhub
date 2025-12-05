using Food_Hub.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Food_Hub.Infrastructure.Persistence.EntityConfigurations
{
    public class RestaurantCategoryConfiguration : IEntityTypeConfiguration<RestaurantCategory>
    {
        public void Configure(EntityTypeBuilder<RestaurantCategory> builder)
        {
            builder.ToTable("RestaurantCategories");

            // Primary Key
            builder.HasKey(rc => rc.RestaurantCategoryId);

            builder.Property(rc => rc.RestaurantCategoryId)
                .ValueGeneratedOnAdd();

            // Properties
            builder.Property(rc => rc.RestaurantId)
                .IsRequired()
                .HasMaxLength(450);

            builder.Property(rc => rc.CategoryOfRestaurantId)
                .IsRequired();

            builder.Property(rc => rc.IsDeleted)
                .IsRequired()
                .HasDefaultValue(false);

            // Relationships
            builder.HasOne(rc => rc.Restaurant)
                .WithMany(r => r.RestaurantCategories)
                .HasForeignKey(rc => rc.RestaurantId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(rc => rc.CategoryOfRestaurant)
                .WithMany(c => c.RestaurantCategories)
                .HasForeignKey(rc => rc.CategoryOfRestaurantId)
                .OnDelete(DeleteBehavior.Restrict);

            // Indexes
            builder.HasIndex(rc => rc.RestaurantId);
            builder.HasIndex(rc => rc.CategoryOfRestaurantId);
            builder.HasIndex(rc => new { rc.RestaurantId, rc.CategoryOfRestaurantId })
                .IsUnique();

            // Query Filter
            builder.HasQueryFilter(rc => !rc.IsDeleted);
        }
    }
}

