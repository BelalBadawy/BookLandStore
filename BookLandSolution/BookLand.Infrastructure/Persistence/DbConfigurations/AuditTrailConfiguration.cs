using BookLand.Domain.Entities;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BookLand.Infrastructure.Persistence.DbConfigurations
{
    public class AuditTrailConfiguration : IEntityTypeConfiguration<AuditTrail>
    {
        public void Configure(EntityTypeBuilder<AuditTrail> builder)
        {
            builder.ToTable("AuditTrails");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.TableName)
                .HasMaxLength(256);

            builder.Property(x => x.Type)
                .HasMaxLength(50);
        }
    }
}
