using Food_Hub.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Food_Hub.Infrastructure.Persistence.EntityConfigurations
{
    public class MeasureUnitConfiguration : IEntityTypeConfiguration<MeasureUnit>
    {
        public void Configure(EntityTypeBuilder<MeasureUnit> builder)
        {
            builder.ToTable("MeasureUnits");

            // Primary Key
            builder.HasKey(mu => mu.MeasureUnitId);

            builder.Property(mu => mu.MeasureUnitId)
                .ValueGeneratedOnAdd();

            // Properties
            builder.Property(mu => mu.Name)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(mu => mu.Description)
                .HasMaxLength(500);

            builder.Property(mu => mu.IsDeleted)
                .IsRequired()
                .HasDefaultValue(false);

            // Relationships
            builder.HasMany(mu => mu.ProductDetailAttributes)
                .WithOne(pda => pda.MeasureUnit)
                .HasForeignKey(pda => pda.MeasureUnitId)
                .OnDelete(DeleteBehavior.Restrict);

            // Indexes
            builder.HasIndex(mu => mu.Name)
                .IsUnique();

            // Query Filter
            builder.HasQueryFilter(mu => !mu.IsDeleted);
        }
    }
}

