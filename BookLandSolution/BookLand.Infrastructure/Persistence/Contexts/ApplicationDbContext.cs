using BookLand.Infrastructure.Extensions;
using BookLand.Infrastructure.Identity.Models;
using Microsoft.EntityFrameworkCore.Storage;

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
        private IDbContextTransaction? _dbContextTransaction;

        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options,
            IConfiguration configuration,
            ICurrentUserService currentUserService)
            : base(options)
        {
            _configuration = configuration;
            _currentUserService = currentUserService;
        }

        public DbSet<Menu> Menus => Set<Menu>();
        public DbSet<Category> Categories => Set<Category>();


        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {

            // optionsBuilder.UseLoggerFactory(_loggerFactory);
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
            await _dbContextTransaction.CommitAsync(cancellationToken);
        }

        public async Task RollbackTransaction(CancellationToken cancellationToken)
        {
            if (_dbContextTransaction == null)
            {
                throw new InvalidOperationException("No transaction to rollback.");
            }
            await _dbContextTransaction.RollbackAsync(cancellationToken);
        }

        public override void Dispose()
        {
            _dbContextTransaction?.Dispose();
            base.Dispose();
        }


    }
}
