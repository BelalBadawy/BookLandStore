using BookLand.Infrastructure.Extensions;
using BookLand.Infrastructure.Identity.Models;
using BookLand.Infrastructure.Persistence.Audit;
using BookLand.Domain.Entities;
using BookLand.Application.Interfaces.Common;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using System.Text.Json;

namespace BookLand.Infrastructure.Persistence.Contexts
{
    public class ApplicationDbContext : IdentityDbContext<
        ApplicationUser,      // TUser
        ApplicationRole,      // TRole
        int,                  // TKey
        ApplicationUserClaim, // TUserClaim
        ApplicationUserRole,  // TUserRole
        ApplicationUserLogin, // TUserLogin
        ApplicationRoleClaim, // TRoleClaim (This is where your class goes!)
        ApplicationUserToken>, IApplicationDbContext// TUserToken
    {
        private IConfiguration _configuration;
        private readonly ICurrentUserService _currentUserService;
        private readonly IDateTimeService _dateTimeService;
        private IDbContextTransaction? _dbContextTransaction;
        private static readonly JsonSerializerOptions OutboxSerializerOptions = new(JsonSerializerDefaults.Web);

        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options,
            IConfiguration configuration,
            ICurrentUserService currentUserService,
            IDateTimeService dateTimeService)
            : base(options)
        {
            _configuration = configuration;
            _currentUserService = currentUserService;
            _dateTimeService = dateTimeService;
        }

        public DbSet<Menu> Menus => Set<Menu>();
        public DbSet<Category> Categories => Set<Category>();
        public DbSet<Banner> Banners => Set<Banner>();
        public DbSet<AuditTrail> AuditTrails => Set<AuditTrail>();
        public DbSet<LogUserActivity> LogUserActivities => Set<LogUserActivity>();
        public DbSet<OutboxMessage> OutboxMessages => Set<OutboxMessage>();


        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {

            // optionsBuilder.UseLoggerFactory(_loggerFactory);
        }

        public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            var userId = _currentUserService.GetUserId();
            var dateTime = _dateTimeService.NowUtc;

            foreach (var entry in ChangeTracker.Entries())
            {
                if (entry.State == EntityState.Added || entry.State == EntityState.Modified)
                {
                    if (entry.Entity is IAuditable auditable)
                    {
                        if (entry.State == EntityState.Added)
                        {
                            auditable.CreatedAt = dateTime;
                            auditable.CreatedBy = userId;
                        }

                        auditable.LastModifiedAt = dateTime;
                        auditable.LastModifiedBy = userId;
                    }
                }

                if (entry.State == EntityState.Deleted && entry.Entity is ISoftDelete softDelete)
                {
                    entry.State = EntityState.Modified;
                    softDelete.SoftDeleted = true;
                    softDelete.DeletedAt = dateTime;
                    softDelete.DeletedBy = userId;
                }
            }

            var enableAuditLog = _configuration.GetValue<bool>("EnableAuditLog");

            if (!enableAuditLog)
            {
                return await base.SaveChangesAsync(cancellationToken);
            }

            var auditEntries = OnBeforeSaveChanges();
            var result = await base.SaveChangesAsync(cancellationToken);
            await OnAfterSaveChanges(auditEntries);
            return result;
        }

        private List<AuditEntry> OnBeforeSaveChanges()
        {
            ChangeTracker.DetectChanges();
            var auditEntries = new List<AuditEntry>();
            foreach (var entry in ChangeTracker.Entries())
            {
                if (entry.Entity is AuditTrail || entry.State == EntityState.Detached || entry.State == EntityState.Unchanged)
                    continue;

                var userId = _currentUserService.GetUserId();

                var auditEntry = new AuditEntry(entry)
                {
                    TableName = entry.Entity.GetType().Name,
                    UserId = userId
                };
                auditEntries.Add(auditEntry);
                foreach (var property in entry.Properties)
                {
                    string propertyName = property.Metadata.Name;
                    if (property.Metadata.IsPrimaryKey())
                    {
                        auditEntry.KeyValues[propertyName] = property.CurrentValue!;
                        continue;
                    }
                    switch (entry.State)
                    {
                        case EntityState.Added:
                            auditEntry.Type = "Create";
                            auditEntry.NewValues[propertyName] = property.CurrentValue!;
                            break;
                        case EntityState.Deleted:
                            auditEntry.Type = "Delete";
                            auditEntry.OldValues[propertyName] = property.OriginalValue!;
                            break;
                        case EntityState.Modified:
                            if (property.IsModified)
                            {
                                auditEntry.Type = "Update";
                                auditEntry.OldValues[propertyName] = property.OriginalValue!;
                                auditEntry.NewValues[propertyName] = property.CurrentValue!;
                            }
                            break;
                    }
                }
            }
            foreach (var auditEntry in auditEntries.Where(_ => !_.HasTemporaryProperties))
            {
                AuditTrails.Add(auditEntry.ToAudit());
            }
            return auditEntries.Where(_ => _.HasTemporaryProperties).ToList();
        }

        private Task OnAfterSaveChanges(List<AuditEntry> auditEntries)
        {
            if (auditEntries == null || auditEntries.Count == 0)
                return Task.CompletedTask;

            foreach (var auditEntry in auditEntries)
            {
                foreach (var prop in auditEntry.TemporaryProperties)
                {
                    if (prop.Metadata.IsPrimaryKey())
                    {
                        auditEntry.KeyValues[prop.Metadata.Name] = prop.CurrentValue!;
                    }
                    else
                    {
                        auditEntry.NewValues[prop.Metadata.Name] = prop.CurrentValue!;
                    }
                }
                AuditTrails.Add(auditEntry.ToAudit());
            }
            return SaveChangesAsync();
        }

        public void AddOutboxMessage<TNotification>(TNotification notification) where TNotification : class
        {
            if (notification == null)
            {
                throw new ArgumentNullException(nameof(notification));
            }

            var notificationType = notification.GetType();
            var typeName = notificationType.AssemblyQualifiedName
                ?? throw new InvalidOperationException($"Unable to resolve assembly-qualified name for {notificationType.FullName}.");

            OutboxMessages.Add(new OutboxMessage
            {
                Type = typeName,
                Payload = JsonSerializer.Serialize(notification, notificationType, OutboxSerializerOptions),
                OccurredOnUtc = _dateTimeService.NowUtc
            });
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // First: let IdentityDbContext configure all default Identity stuff
            base.OnModelCreating(modelBuilder);

            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());

            // Loop through all properties of type decimal

            foreach (var entityType in modelBuilder.Model.GetEntityTypes())
            {

                #region Decimal Value
                // Loop through all properties of type decimal
                var decimalProperties = entityType.GetProperties()
                    .Where(p => p.ClrType == typeof(decimal) || p.ClrType == typeof(decimal?));

                foreach (var property in decimalProperties)
                {
                    // Example: decimal(18,6)
                    property.SetPrecision(18);
                    property.SetScale(6);
                }

                #endregion

                #region SoftDelete

                // Loop through all properties of type SoftDelete
                if (typeof(ISoftDelete).IsAssignableFrom(entityType.ClrType))
                {
                    entityType.AddSoftDeleteQueryFilter();
                }

                #endregion

            }


        }

        public async Task StartTransaction(CancellationToken cancellationToken)
        {
            if (_dbContextTransaction != null)
            {
                throw new InvalidOperationException("Transaction already started.");
            }
            _dbContextTransaction = await this.Database.BeginTransactionAsync(cancellationToken);
        }

        public async Task CommitTransaction(CancellationToken cancellationToken)
        {
            if (_dbContextTransaction == null)
            {
                throw new InvalidOperationException("No transaction to commit.");
            }

            try
            {
                await _dbContextTransaction.CommitAsync(cancellationToken);
            }
            finally
            {
                await _dbContextTransaction.DisposeAsync();
                _dbContextTransaction = null;
            }
        }

        public async Task RollbackTransaction(CancellationToken cancellationToken)
        {
            if (_dbContextTransaction == null)
            {
                throw new InvalidOperationException("No transaction to rollback.");
            }

            try
            {
                await _dbContextTransaction.RollbackAsync(cancellationToken);
            }
            finally
            {
                await _dbContextTransaction.DisposeAsync();
                _dbContextTransaction = null;
            }
        }

        public override void Dispose()
        {
            _dbContextTransaction?.Dispose();
            base.Dispose();
        }


    }
}
