using BookLand.Domain.Entities;
using System.Threading.Channels;

namespace BookLand.Infrastructure.Services.Logging;

/// <summary>
/// Thread-safe queue for user activity logs.
/// </summary>
public interface ILogUserActivityQueue
{
    /// <summary>
    /// Enqueues a user activity log entry.
    /// </summary>
    ValueTask EnqueueAsync(LogUserActivity entry, CancellationToken cancellationToken = default);

    /// <summary>
    /// Dequeues a user activity log entry.
    /// </summary>
    ValueTask<LogUserActivity> DequeueAsync(CancellationToken cancellationToken);
}

/// <summary>
/// Implementation of the user activity log queue using System.Threading.Channels.
/// </summary>
public class LogUserActivityQueue : ILogUserActivityQueue
{
    private readonly Channel<LogUserActivity> _channel;

    public LogUserActivityQueue(int capacity = 1000)
    {
        var options = new BoundedChannelOptions(capacity)
        {
            FullMode = BoundedChannelFullMode.Wait,
            SingleReader = true,
            SingleWriter = false
        };
        _channel = Channel.CreateBounded<LogUserActivity>(options);
    }

    public async ValueTask EnqueueAsync(LogUserActivity entry, CancellationToken cancellationToken = default)
    {
        await _channel.Writer.WriteAsync(entry, cancellationToken);
    }

    public async ValueTask<LogUserActivity> DequeueAsync(CancellationToken cancellationToken)
    {
        return await _channel.Reader.ReadAsync(cancellationToken);
    }
}