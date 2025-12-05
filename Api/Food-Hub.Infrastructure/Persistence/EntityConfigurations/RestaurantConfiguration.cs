using Food_Hub.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Food_Hub.Infrastructure.Persistence.EntityConfigurations
{
    public class RestaurantConfiguration : IEntityTypeConfiguration<Restaurant>
    {
        public void Configure(EntityTypeBuilder<Restaurant> builder)
        {
            builder.ToTable("Restaurants");

            // Primary Key
            builder.HasKey(r => r.UserId);

            // Properties
            builder.Property(r => r.UserId)
                .IsRequired()
                .HasMaxLength(450);

            builder.Property(r => r.RestaurantName)
                .IsRequired()
                .HasMaxLength(200);

            builder.Property(r => r.RestaurantDescription)
                .HasMaxLength(2000);

            builder.Property(r => r.ImageUrl)
                .HasMaxLength(500);

            builder.Property(r => r.IsOpen)
                .IsRequired()
                .HasDefaultValue(false);

            builder.Property(r => r.CreatedAt)
                .IsRequired()
                .HasColumnType("datetime(6)");

            builder.Property(r => r.IsDeleted)
                .IsRequired()
                .HasDefaultValue(false);

            // Indexes
            builder.HasIndex(r => r.RestaurantName);

            // Query Filter
            builder.HasQueryFilter(r => !r.IsDeleted);
        }
    }
}

