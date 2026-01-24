using BookLand.Domain.Entities;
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
                .ValueGeneratedOnAdd()
                .HasColumnType("int");

            builder.Property(x => x.Title)
                .HasMaxLength(200)
                .HasColumnType("nvarchar(200)");

            builder.Property(x => x.SubTitle)
                .HasMaxLength(1000)
                .HasColumnType("nvarchar(1000)");

            builder.Property(x => x.ImageName)
                .HasMaxLength(50)
                .HasColumnType("nvarchar(50)");

            builder.Property(x => x.Priority);

            builder.Property(x => x.Link)
                .HasMaxLength(100)
                .HasColumnType("nvarchar(100)");

            builder.Property(x => x.Position)
                .HasMaxLength(50)
                .HasColumnType("nvarchar(50)");

            builder.Property(x => x.IsActive)
                .IsRequired()
                .HasDefaultValue(true);
        }
    }
}
