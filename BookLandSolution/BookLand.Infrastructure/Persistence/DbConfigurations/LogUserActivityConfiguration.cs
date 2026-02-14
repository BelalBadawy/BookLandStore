using BookLand.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BookLand.Infrastructure.Persistence.DbConfigurations;

/// <summary>
/// Entity Framework configuration for LogUserActivity entity.
/// </summary>
public class LogUserActivityConfiguration : IEntityTypeConfiguration<LogUserActivity>
{
    public void Configure(EntityTypeBuilder<LogUserActivity> builder)
    {
        builder.ToTable("LogUserActivities");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.UserId)
            .IsRequired();

        builder.Property(x => x.CreatedDate)
            .IsRequired()
            .HasDefaultValueSql("GETDATE()");

        builder.Property(x => x.UrlData)
            .HasMaxLength(500)
            .IsRequired();

        builder.Property(x => x.UserData)
            .HasMaxLength(4000)
            .IsRequired(false);

        builder.Property(x => x.IPAddress)
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(x => x.Browser)
            .HasMaxLength(500)
            .IsRequired();

        builder.Property(x => x.HttpMethod)
            .HasMaxLength(10)
            .IsRequired();

        builder.Property(x => x.ImpersonatedBy)
            .IsRequired(false);

        // Index for faster queries by user
        builder.HasIndex(x => x.UserId);

        // Index for faster queries by date
        builder.HasIndex(x => x.CreatedDate);
    }
}