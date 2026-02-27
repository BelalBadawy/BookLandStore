using BookLand.Application.Dtos.Cache;
using BookLand.Application.Dtos.Email;
using BookLand.Application.Interfaces.Common;
using BookLand.Application.Interfaces.Common.Common;
using BookLand.Infrastructure.Identity;
using BookLand.Infrastructure.Persistence.DbInitializers;
using BookLand.Infrastructure.Services;
using BookLand.Infrastructure.Services.Common;
using BookLand.Infrastructure.Services.Logging;
using BookLand.Infrastructure.Services.Outbox;
using EShop.Infrastructure.Common;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;

namespace BookLand.Infrastructure
{
    /// <summary>
    /// Extension methods for setting up infrastructure-specific services in an <see cref="IServiceCollection"/>.
    /// </summary>
    public static class ServiceCollectionExtensions
    {
        /// <summary>
        /// Registers all infrastructure services including database, identity, and feature services.
        /// </summary>
        /// <param name="services">The service collection.</param>
        /// <param name="configuration">Application configuration.</param>
        /// <returns>The modified service collection.</returns>
        public static IServiceCollection AddInfrastructureServices(this IServiceCollection services, IConfiguration configuration)
        {
            return services
                .AddDatabase(configuration)
                .AddIdentityServices(configuration)
                .AddPermissions()
                .AddJwtAuthentication(configuration)
                .Configure<EmailConfiguration>(configuration.GetSection("EmailConfiguration"))
                .Configure<CacheConfiguration>(configuration.GetSection("CacheConfiguration"))
                .AddMemoryCache()
                .AddDistributedMemoryCache()
                .AddScoped<IEmailService, MailSenderService>()
                .AddScoped<IFileStorageService, LocalFileStorageService>()
                .AddScoped<IDateTimeService, DateTimeService>()
                .AddScoped<ISessionWrapper, InMemorySessionWrapper>()
                .AddScoped<ICacheService, DistributedCacheService>()
                .AddUserActivityLogging()
                .AddOutboxProcessing();
        }

        /// <summary>
        /// Registers user activity logging services.
        /// </summary>
        private static IServiceCollection AddUserActivityLogging(this IServiceCollection services)
        {
            services.AddSingleton<ILogUserActivityQueue, LogUserActivityQueue>();
            services.AddHostedService<LogUserActivityBackgroundService>();
            return services;
        }

        private static IServiceCollection AddOutboxProcessing(this IServiceCollection services)
        {
            services.AddHostedService<OutboxPublisherBackgroundService>();
            return services;
        }



        internal static IServiceCollection AddDatabase(this IServiceCollection services, IConfiguration config)
        {
            return services
                .AddDbContext<ApplicationDbContext>(options =>
                {
                    options
                    .UseSqlServer(config.GetConnectionString("DefaultConnection"), builder =>
                    {
                        builder.MigrationsHistoryTable("Migrations", "EFCore");
                        builder.EnableRetryOnFailure(maxRetryCount: 3, maxRetryDelay: new TimeSpan(0, 0, 0, 100), errorNumbersToAdd: [1]);
                    });

                })
                .AddTransient<ApplicationDbSeeder>()
                .AddTransient<FeaturesDbSeeder>()
                .AddScoped<IApplicationDbContext, ApplicationDbContext>();
        }

        public static async Task<IApplicationBuilder> UseInfrastructureAsync(this IApplicationBuilder app)
        {
            //  Run migration & seeder at startup
            using (var scope = app.ApplicationServices.CreateScope())
            {
                var seeder = scope.ServiceProvider.GetRequiredService<ApplicationDbSeeder>();
                await seeder.SeedApplicationDatabaseAsync();
            }

            return app
                .UseAuthentication()
                .UseCurrentUser()
                .UseAuthorization();
        }

    }
}
