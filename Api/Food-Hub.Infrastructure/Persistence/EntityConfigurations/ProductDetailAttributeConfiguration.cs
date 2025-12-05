using Food_Hub.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Food_Hub.Infrastructure.Persistence.EntityConfigurations
{
    public class ProductDetailAttributeConfiguration : IEntityTypeConfiguration<ProductDetailAttribute>
    {
        public void Configure(EntityTypeBuilder<ProductDetailAttribute> builder)
        {
            builder.ToTable("ProductDetailAttributes");

            // Primary Key
            builder.HasKey(pda => pda.ProductDetailAttributeId);

            builder.Property(pda => pda.ProductDetailAttributeId)
                .ValueGeneratedOnAdd();

            // Properties
            builder.Property(pda => pda.ProductDetailId)
                .IsRequired();

            builder.Property(pda => pda.AttributeId)
                .IsRequired();

            builder.Property(pda => pda.MeasureUnitId)
                .IsRequired();

            builder.Property(pda => pda.Value)
                .HasMaxLength(500);

            builder.Property(pda => pda.IsDeleted)
                .IsRequired()
                .HasDefaultValue(false);

            // Relationships
            builder.HasOne(pda => pda.ProductDetail)
                .WithMany(pd => pd.ProductDetailAttributes)
                .HasForeignKey(pda => pda.ProductDetailId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(pda => pda.Attribute)
                .WithMany(a => a.ProductDetailAttributes)
                .HasForeignKey(pda => pda.AttributeId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(pda => pda.MeasureUnit)
                .WithMany(mu => mu.ProductDetailAttributes)
                .HasForeignKey(pda => pda.MeasureUnitId)
                .OnDelete(DeleteBehavior.Restrict);

            // Indexes
            builder.HasIndex(pda => pda.ProductDetailId);
            builder.HasIndex(pda => pda.AttributeId);
            builder.HasIndex(pda => pda.MeasureUnitId);

            // Query Filter
            builder.HasQueryFilter(pda => !pda.IsDeleted);
        }
    }
}

