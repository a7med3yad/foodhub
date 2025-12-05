using Food_Hub.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Food_Hub.Infrastructure.Persistence.EntityConfigurations
{
    public class UserPhotoConfiguration : IEntityTypeConfiguration<UserPhoto>
    {
        public void Configure(EntityTypeBuilder<UserPhoto> builder)
        {
            builder.ToTable("UserPhotos");

            // Primary Key
            builder.HasKey(up => up.UserId);

            // Properties
            builder.Property(up => up.UserId)
                .IsRequired()
                .HasMaxLength(450);

            builder.Property(up => up.Url)
                .IsRequired()
                .HasMaxLength(500);

            // Relationships
            builder.HasOne(up => up.User)
                .WithOne(u => u.UserPhoto)
                .HasForeignKey<UserPhoto>(up => up.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}

