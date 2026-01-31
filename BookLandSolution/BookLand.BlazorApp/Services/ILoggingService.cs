namespace BookLand.BlazorApp.Services
{
    /// <summary>
    /// Defines the contract for application logging.
    /// Provides methods for logging at different severity levels.
    /// </summary>
    /// <remarks>
    /// This interface allows for different logging implementations:
    /// - ConsoleLoggingService: Logs to browser console (development)
    /// - ServerLoggingService: Sends logs to server (production)
    /// - SentryLoggingService: Integrates with error tracking services
    /// 
    /// Usage:
    /// - LogError: Critical errors, exceptions, failures
    /// - LogWarning: Non-critical issues, degraded functionality
    /// - LogInformation: Important events, state changes
    /// - LogDebug: Detailed diagnostic information
    /// </remarks>
    public interface ILoggingService
    {
        /// <summary>
        /// Logs an error message with an optional exception.
        /// </summary>
        /// <param name="exception">The exception that occurred (can be null).</param>
        /// <param name="message">A descriptive error message.</param>
        /// <param name="args">Optional format arguments for the message.</param>
        void LogError(Exception? exception, string message, params object[] args);

        /// <summary>
        /// Logs a warning message.
        /// </summary>
        /// <param name="message">The warning message.</param>
        /// <param name="args">Optional format arguments for the message.</param>
        void LogWarning(string message, params object[] args);

        /// <summary>
        /// Logs an informational message.
        /// </summary>
        /// <param name="message">The information message.</param>
        /// <param name="args">Optional format arguments for the message.</param>
        void LogInformation(string message, params object[] args);

        /// <summary>
        /// Logs a debug message (only in development mode).
        /// </summary>
        /// <param name="message">The debug message.</param>
        /// <param name="args">Optional format arguments for the message.</param>
        void LogDebug(string message, params object[] args);
    }
}
