
using BookLand.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BookLand.Infrastructure.Persistence.DbConfigurations
{
    public class CategoryConfiguration : IEntityTypeConfiguration<Category>
    {
        public void Configure(EntityTypeBuilder<Category> builder)
        {
            builder.ToTable("Categories");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Id)
                .IsRequired()
                .ValueGeneratedOnAdd()
                .HasColumnType("int");

            builder.Property(x => x.Name)
                .IsRequired()
                .HasMaxLength(100)
                .HasColumnType("nvarchar(100)");

            builder.Property<string>("NormalizedName")
                .HasMaxLength(100)
                .HasComputedColumnSql("UPPER(LTRIM(RTRIM([Name])))", stored: true);

            builder.Property(x => x.Slug)
                .IsRequired()
                .HasMaxLength(150)
                .HasColumnType("nvarchar(150)");

            builder.Property<string>("NormalizedSlug")
                .HasMaxLength(150)
                .HasComputedColumnSql("UPPER(LTRIM(RTRIM([Slug])))", stored: true);

            builder.Property(x => x.ParentId);

            builder.Property(x => x.IsActive)
                .IsRequired();

            builder.Property(x => x.SortOrder)
                .IsRequired()
                .HasDefaultValue(0);

            // Self-relation Configuration
            builder.HasOne(x => x.Parent)           // One Category has one Parent
                .WithMany(x => x.Children)          // One Parent has many Children
                .HasForeignKey(x => x.ParentId)     // Foreign Key property
                .OnDelete(DeleteBehavior.NoAction); // Prevent cascade loops

            builder.HasIndex("NormalizedName")
                .IsUnique()
                .HasFilter("[SoftDeleted] = 0")
                .HasDatabaseName("UX_Categories_NormalizedName");

            builder.HasIndex("NormalizedSlug")
                .IsUnique()
                .HasFilter("[SoftDeleted] = 0")
                .HasDatabaseName("UX_Categories_NormalizedSlug");
        }
    }
}
