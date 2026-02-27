using BookLand.Application.Interfaces.Common;
using BookLand.Domain.Entities;
using Mediator;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using System.Reflection;
using System.Text.Json;

namespace BookLand.Infrastructure.Services.Outbox
{
    /// <summary>
    /// Background dispatcher that publishes queued notifications from the outbox table.
    /// </summary>
    public class OutboxPublisherBackgroundService : BackgroundService
    {
        private const int MaxErrorLength = 4000;
        private static readonly JsonSerializerOptions SerializerOptions = new(JsonSerializerDefaults.Web);
        private static readonly MethodInfo PublishMethod = typeof(IMediator)
            .GetMethods()
            .First(method =>
                method.Name == nameof(IMediator.Publish) &&
                method.IsGenericMethodDefinition &&
                method.GetGenericArguments().Length == 1 &&
                method.GetParameters().Length == 2);

        private readonly IServiceScopeFactory _scopeFactory;
        private readonly ILogger<OutboxPublisherBackgroundService> _logger;
        private readonly TimeSpan _pollInterval;
        private readonly int _batchSize;

        public OutboxPublisherBackgroundService(
            IServiceScopeFactory scopeFactory,
            ILogger<OutboxPublisherBackgroundService> logger,
            int batchSize = 50,
            int pollIntervalSeconds = 5)
        {
            _scopeFactory = scopeFactory;
            _logger = logger;
            _batchSize = batchSize;
            _pollInterval = TimeSpan.FromSeconds(pollIntervalSeconds);
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("Outbox publisher background service is starting.");

            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    var processedCount = await ProcessBatchAsync(stoppingToken);

                    if (processedCount == 0)
                    {
                        await Task.Delay(_pollInterval, stoppingToken);
                    }
                }
                catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
                {
                    break;
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Unexpected error while processing outbox messages.");
                    await Task.Delay(_pollInterval, stoppingToken);
                }
            }

            _logger.LogInformation("Outbox publisher background service is stopping.");
        }

        private async Task<int> ProcessBatchAsync(CancellationToken cancellationToken)
        {
            using var scope = _scopeFactory.CreateScope();
            var dbContext = scope.ServiceProvider.GetRequiredService<IApplicationDbContext>();
            var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();
            var utcNow = DateTime.UtcNow;

            var messages = await dbContext.OutboxMessages
                .Where(message =>
                    message.ProcessedOnUtc == null &&
                    (message.NextRetryOnUtc == null || message.NextRetryOnUtc <= utcNow))
                .OrderBy(message => message.Id)
                .Take(_batchSize)
                .ToListAsync(cancellationToken);

            if (messages.Count == 0)
            {
                return 0;
            }

            foreach (var message in messages)
            {
                await DispatchMessageAsync(message, mediator, cancellationToken);
            }

            await dbContext.SaveChangesAsync(cancellationToken);
            return messages.Count;
        }

        private async Task DispatchMessageAsync(OutboxMessage message, IMediator mediator, CancellationToken cancellationToken)
        {
            var utcNow = DateTime.UtcNow;

            try
            {
                var notificationType = Type.GetType(message.Type, throwOnError: false);
                if (notificationType == null)
                {
                    throw new InvalidOperationException($"Unable to resolve type '{message.Type}'.");
                }

                var notification = JsonSerializer.Deserialize(message.Payload, notificationType, SerializerOptions);
                if (notification == null)
                {
                    throw new InvalidOperationException($"Unable to deserialize outbox payload for message {message.Id}.");
                }

                if (notification is not INotification domainNotification)
                {
                    throw new InvalidOperationException(
                        $"Outbox notification type '{notificationType.FullName}' does not implement {nameof(INotification)}.");
                }

                await PublishAsync(mediator, domainNotification, notificationType, cancellationToken);

                message.ProcessedOnUtc = utcNow;
                message.NextRetryOnUtc = null;
                message.Error = null;
            }
            catch (Exception ex)
            {
                message.RetryCount += 1;
                message.NextRetryOnUtc = utcNow.Add(GetRetryDelay(message.RetryCount));
                message.Error = Truncate(ex.ToString(), MaxErrorLength);

                _logger.LogError(
                    ex,
                    "Failed to dispatch outbox message {MessageId} of type {MessageType}. RetryCount={RetryCount}.",
                    message.Id,
                    message.Type,
                    message.RetryCount);
            }
        }

        private static async Task PublishAsync(
            IMediator mediator,
            INotification notification,
            Type notificationType,
            CancellationToken cancellationToken)
        {
            var genericPublish = PublishMethod.MakeGenericMethod(notificationType);
            var result = genericPublish.Invoke(mediator, [notification, cancellationToken]);

            if (result is ValueTask valueTask)
            {
                await valueTask;
                return;
            }

            if (result is Task task)
            {
                await task;
                return;
            }

            if (result != null)
            {
                var asTask = result.GetType().GetMethod("AsTask", Type.EmptyTypes)?.Invoke(result, null) as Task;
                if (asTask != null)
                {
                    await asTask;
                    return;
                }
            }

            throw new InvalidOperationException($"Unexpected publish return type for '{notificationType.FullName}'.");
        }

        private static TimeSpan GetRetryDelay(int retryCount)
        {
            var seconds = Math.Min(Math.Pow(2, retryCount), 300);
            return TimeSpan.FromSeconds(seconds);
        }

        private static string Truncate(string text, int maxLength)
        {
            return text.Length <= maxLength ? text : text[..maxLength];
        }
    }
}
