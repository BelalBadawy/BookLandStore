using BookLand.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BookLand.Infrastructure.Persistence.DbConfigurations
{
    public class OutboxMessageConfiguration : IEntityTypeConfiguration<OutboxMessage>
    {
        public void Configure(EntityTypeBuilder<OutboxMessage> builder)
        {
            builder.ToTable("OutboxMessages");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Id)
                .ValueGeneratedOnAdd();

            builder.Property(x => x.Type)
                .IsRequired()
                .HasMaxLength(512);

            builder.Property(x => x.Payload)
                .IsRequired();

            builder.Property(x => x.OccurredOnUtc)
                .IsRequired();

            builder.Property(x => x.ProcessedOnUtc)
                .IsRequired(false);

            builder.Property(x => x.RetryCount)
                .IsRequired()
                .HasDefaultValue(0);

            builder.Property(x => x.NextRetryOnUtc)
                .IsRequired(false);

            builder.Property(x => x.Error)
                .HasMaxLength(4000)
                .IsRequired(false);

            builder.HasIndex(x => new { x.ProcessedOnUtc, x.NextRetryOnUtc })
                .HasDatabaseName("IX_OutboxMessages_Dispatch");
        }
    }
}
