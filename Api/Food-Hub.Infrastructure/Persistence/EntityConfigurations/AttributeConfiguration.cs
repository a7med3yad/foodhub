using Food_Hub.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Attribute = Food_Hub.Core.Entities.Attribute;

namespace Food_Hub.Infrastructure.Persistence.EntityConfigurations
{
    public class AttributeConfiguration : IEntityTypeConfiguration<Attribute>
    {
        public void Configure(EntityTypeBuilder<Attribute> builder)
        {
            builder.ToTable("Attributes");

            // Primary Key
            builder.HasKey(a => a.AttributeId);

            builder.Property(a => a.AttributeId)
                .ValueGeneratedOnAdd();

            // Properties
            builder.Property(a => a.Name)
                .IsRequired()
                .HasMaxLength(200);

            builder.Property(a => a.Value)
                .HasMaxLength(500);

            builder.Property(a => a.IsDeleted)
                .IsRequired()
                .HasDefaultValue(false);

            // Relationships
            builder.HasMany(a => a.ProductDetailAttributes)
                .WithOne(pda => pda.Attribute)
                .HasForeignKey(pda => pda.AttributeId)
                .OnDelete(DeleteBehavior.Restrict);

            // Indexes
            builder.HasIndex(a => a.Name);

            // Query Filter
            builder.HasQueryFilter(a => !a.IsDeleted);
        }
    }
}

