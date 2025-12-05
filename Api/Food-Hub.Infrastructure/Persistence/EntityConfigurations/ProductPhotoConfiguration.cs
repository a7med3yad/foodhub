using Food_Hub.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Food_Hub.Infrastructure.Persistence.EntityConfigurations
{
    public class ProductPhotoConfiguration : IEntityTypeConfiguration<ProductPhoto>
    {
        public void Configure(EntityTypeBuilder<ProductPhoto> builder)
        {
            builder.ToTable("ProductPhotos");

            // Primary Key
            builder.HasKey(pp => pp.ProductPhotoId);

            builder.Property(pp => pp.ProductPhotoId)
                .ValueGeneratedOnAdd();

            // Properties
            builder.Property(pp => pp.ProductId)
                .IsRequired();

            builder.Property(pp => pp.ImageUrl)
                .IsRequired()
                .HasMaxLength(500);

            builder.Property(pp => pp.IsMain)
                .IsRequired()
                .HasDefaultValue(false);

            // Relationships
            builder.HasOne(pp => pp.Product)
                .WithMany(p => p.ProductPhotos)
                .HasForeignKey(pp => pp.ProductId)
                .OnDelete(DeleteBehavior.Cascade);

            // Indexes
            builder.HasIndex(pp => pp.ProductId);
        }
    }
}

