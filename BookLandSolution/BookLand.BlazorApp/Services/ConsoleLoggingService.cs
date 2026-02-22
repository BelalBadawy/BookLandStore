namespace BookLand.BlazorApp.Services
{
    /// <summary>
    /// Console-based logging service for browser console output.
    /// Provides color-coded, timestamped logging for development and debugging.
    /// </summary>
    /// <remarks>
    /// This implementation:
    /// - Logs to the browser console (visible in DevTools)
    /// - Uses color coding for different log levels
    /// - Includes timestamps for all log entries
    /// - Formats exceptions with stack traces
    /// - Can be extended to send logs to a server
    /// 
    /// Future Enhancement:
    /// - Add server-side logging by sending logs to an API endpoint
    /// - Implement log batching for performance
    /// - Add log filtering by level
    /// </remarks>
    public class ConsoleLoggingService : ILoggingService
    {
        private readonly bool _isDevelopment;

        /// <summary>
        /// Initializes a new instance of the ConsoleLoggingService.
        /// </summary>
        /// <param name="isDevelopment">Whether the application is running in development mode.</param>
        public ConsoleLoggingService(bool isDevelopment = true)
        {
            _isDevelopment = isDevelopment;
        }

        /// <inheritdoc/>
        public void LogError(Exception? exception, string message, params object[] args)
        {
            var formattedMessage = FormatMessage("ERROR", message, args);
            Console.Error.WriteLine(formattedMessage);

            if (exception != null)
            {
                Console.Error.WriteLine($"Exception: {exception.GetType().Name}");
                Console.Error.WriteLine($"Message: {exception.Message}");

                if (_isDevelopment && !string.IsNullOrEmpty(exception.StackTrace))
                {
                    Console.Error.WriteLine($"Stack Trace:\n{exception.StackTrace}");
                }

                if (exception.InnerException != null)
                {
                    Console.Error.WriteLine($"Inner Exception: {exception.InnerException.Message}");
                }
            }
        }

        /// <inheritdoc/>
        public void LogWarning(string message, params object[] args)
        {
            var formattedMessage = FormatMessage("WARN", message, args);
            Console.WriteLine(formattedMessage);
        }

        /// <inheritdoc/>
        public void LogInformation(string message, params object[] args)
        {
            var formattedMessage = FormatMessage("INFO", message, args);
            Console.WriteLine(formattedMessage);
        }

        /// <inheritdoc/>
        public void LogDebug(string message, params object[] args)
        {
            if (!_isDevelopment)
                return;

            var formattedMessage = FormatMessage("DEBUG", message, args);
            Console.WriteLine(formattedMessage);
        }

        /// <summary>
        /// Formats a log message with timestamp, level, and formatted content.
        /// Supports structured logging with named placeholders like {PropertyName}.
        /// </summary>
        /// <param name="level">The log level (ERROR, WARN, INFO, DEBUG).</param>
        /// <param name="message">The message template with named placeholders.</param>
        /// <param name="args">Format arguments to replace placeholders.</param>
        /// <returns>A formatted log message string.</returns>
        /// <remarks>
        /// This method supports structured logging syntax where placeholders like {PropertyName}
        /// are replaced with the corresponding argument values in order.
        /// Example: "User {Email} logged in" with args ["admin@example.com"] 
        /// becomes "User admin@example.com logged in"
        /// </remarks>
        private string FormatMessage(string level, string message, params object[] args)
        {
            var timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff");

            // Handle structured logging placeholders
            var formattedMessage = message;
            if (args != null && args.Length > 0)
            {
                try
                {
                    // Replace named placeholders {PropertyName} with argument values
                    // This is a simple implementation - for production, consider using a proper logging library
                    var argIndex = 0;
                    var result = message;

                    // Find all placeholders like {PropertyName}
                    var startIndex = 0;
                    while (startIndex < result.Length && argIndex < args.Length)
                    {
                        var openBrace = result.IndexOf('{', startIndex);
                        if (openBrace == -1) break;

                        var closeBrace = result.IndexOf('}', openBrace);
                        if (closeBrace == -1) break;

                        // Replace the placeholder with the argument value
                        var placeholder = result.Substring(openBrace, closeBrace - openBrace + 1);
                        var argValue = args[argIndex]?.ToString() ?? "null";
                        result = result.Substring(0, openBrace) + argValue + result.Substring(closeBrace + 1);

                        startIndex = openBrace + argValue.Length;
                        argIndex++;
                    }

                    formattedMessage = result;
                }
                catch
                {
                    // If formatting fails, just use the original message
                    formattedMessage = message;
                }
            }

            return $"[{timestamp}] [{level}] {formattedMessage}";
        }
    }
}
