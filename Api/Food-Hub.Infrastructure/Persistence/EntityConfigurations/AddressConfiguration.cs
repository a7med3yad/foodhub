using Food_Hub.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Food_Hub.Infrastructure.Persistence.EntityConfigurations
{
    public class AddressConfiguration : IEntityTypeConfiguration<Address>
    {
        public void Configure(EntityTypeBuilder<Address> builder)
        {
            builder.ToTable("Addresses");

            // Primary Key
            builder.HasKey(a => a.AddressId);

            builder.Property(a => a.AddressId)
                .ValueGeneratedOnAdd();

            // Properties
            builder.Property(a => a.UserId)
                .IsRequired()
                .HasMaxLength(450);

            builder.Property(a => a.City)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(a => a.State)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(a => a.StreetAddress)
                .IsRequired()
                .HasMaxLength(500);

            builder.Property(a => a.PostalCode)
                .IsRequired()
                .HasMaxLength(20);

            builder.Property(a => a.Country)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(a => a.IsDefault)
                .HasDefaultValue(false);

            builder.Property(a => a.IsDeleted)
                .IsRequired()
                .HasDefaultValue(false);

            builder.Property(a => a.CreatedDate)
                .IsRequired()
                .HasColumnType("datetime(6)");

            builder.Property(a => a.DeletedDate)
                .HasColumnType("datetime(6)");

            // Relationships
            builder.HasOne(a => a.User)
                .WithMany(u => u.Addresses)
                .HasForeignKey(a => a.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            // Indexes
            builder.HasIndex(a => a.UserId);

            // Query Filter
            builder.HasQueryFilter(a => !a.IsDeleted);
        }
    }
}

