using BookLand.Domain.Entities;

namespace BookLand.Application.Interfaces.Common
{
    public interface IApplicationDbContext
    {
        Task StartTransaction(CancellationToken cancellationToken = default);
        Task CommitTransaction(CancellationToken cancellationToken = default);
        Task RollbackTransaction(CancellationToken cancellationToken = default);

        Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
        DbSet<Menu> Menus { get; }
        DbSet<Category> Categories { get; }
        DbSet<Banner> Banners { get; }
        DbSet<AuditTrail> AuditTrails { get; }
        DbSet<LogUserActivity> LogUserActivities { get; }
        DbSet<OutboxMessage> OutboxMessages { get; }

        void AddOutboxMessage<TNotification>(TNotification notification) where TNotification : class;
    }
}
