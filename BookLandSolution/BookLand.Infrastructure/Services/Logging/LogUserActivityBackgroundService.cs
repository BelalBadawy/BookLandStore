using BookLand.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace BookLand.Infrastructure.Services.Logging;

/// <summary>
/// Background service that processes user activity logs from the queue.
/// </summary>
public class LogUserActivityBackgroundService : BackgroundService
{
    private readonly ILogUserActivityQueue _queue;
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<LogUserActivityBackgroundService> _logger;
    private readonly int _batchSize;
    private readonly TimeSpan _batchInterval;

    public LogUserActivityBackgroundService(
        ILogUserActivityQueue queue,
        IServiceScopeFactory scopeFactory,
        ILogger<LogUserActivityBackgroundService> logger,
        int batchSize = 100,
        int batchIntervalSeconds = 5)
    {
        _queue = queue;
        _scopeFactory = scopeFactory;
        _logger = logger;
        _batchSize = batchSize;
        _batchInterval = TimeSpan.FromSeconds(batchIntervalSeconds);
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("LogUserActivity Background Service is starting.");

        var batch = new List<LogUserActivity>(_batchSize);

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                // Wait for items or timeout
                using var cts = CancellationTokenSource.CreateLinkedTokenSource(stoppingToken);
                cts.CancelAfter(_batchInterval);

                var entry = await _queue.DequeueAsync(cts.Token);
                batch.Add(entry);

                // Process batch if full
                if (batch.Count >= _batchSize)
                {
                    await ProcessBatchAsync(batch, stoppingToken);
                    batch.Clear();
                }
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                // Application is shutting down - exit gracefully without logging error
                _logger.LogInformation("LogUserActivity Background Service received shutdown signal.");
                break;
            }
            catch (OperationCanceledException) when (batch.Count > 0)
            {
                // Timeout occurred, process remaining items
                await ProcessBatchAsync(batch, stoppingToken);
                batch.Clear();
            }
            catch (OperationCanceledException)
            {
                // Timeout with empty batch - just continue
                continue;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error processing user activity log batch.");
            }
        }

        // Process any remaining items on shutdown
        if (batch.Count > 0)
        {
            await ProcessBatchAsync(batch, stoppingToken);
        }

        _logger.LogInformation("LogUserActivity Background Service is stopping.");
    }

    private async Task ProcessBatchAsync(List<LogUserActivity> batch, CancellationToken cancellationToken)
    {
        if (batch.Count == 0) return;

        try
        {
            using var scope = _scopeFactory.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<IApplicationDbContext>();

            await context.LogUserActivities.AddRangeAsync(batch, cancellationToken);
            await context.SaveChangesAsync(cancellationToken);

            _logger.LogDebug("Processed {Count} user activity log entries.", batch.Count);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error saving user activity log batch to database.");
        }
    }
}