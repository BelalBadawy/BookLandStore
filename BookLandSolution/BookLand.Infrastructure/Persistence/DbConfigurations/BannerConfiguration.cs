using BookLand.Domain.Entities;
using BookLand.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BookLand.Infrastructure.Persistence.DbConfigurations
{
    public class BannerConfiguration : IEntityTypeConfiguration<Banner>
    {
        public void Configure(EntityTypeBuilder<Banner> builder)
        {
            builder.ToTable("Banners");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Id)
                .IsRequired()
                .ValueGeneratedOnAdd();

            builder.Property(x => x.Title)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(x => x.ImagePath)
                .IsRequired();

            builder.Property(x => x.Subtitle)
                .HasMaxLength(150);

            builder.Property(x => x.Description)
                .HasMaxLength(500);

            builder.Property(x => x.Url)
                .IsRequired();

            builder.Property(x => x.DisplayOrder)
                .IsRequired();

            builder.Property(x => x.Position)
                .IsRequired()
                .HasConversion<int>();

            builder.Property(x => x.PageTarget)
                .IsRequired()
                .HasConversion<int>();

            builder.Property(x => x.StartDate);

            builder.Property(x => x.EndDate);

            builder.Property(x => x.IsActive)
                .IsRequired()
                .HasDefaultValue(true);

            // Audit & Soft Delete properties
            builder.Property(x => x.SoftDeleted)
                .IsRequired()
                .HasDefaultValue(false);

            builder.HasQueryFilter(x => !x.SoftDeleted);

            builder.Property(x => x.RowVersion)
                .IsRowVersion();
        }
    }
}
