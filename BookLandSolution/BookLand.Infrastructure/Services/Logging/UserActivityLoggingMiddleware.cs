using BookLand.Domain.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using System.Diagnostics;
using System.Text.Json;

namespace BookLand.Infrastructure.Services.Logging;

/// <summary>
/// Middleware that logs user activity to the background queue.
/// </summary>
public class UserActivityLoggingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<UserActivityLoggingMiddleware> _logger;

    // Paths to exclude from logging
    private static readonly string[] ExcludedPaths = new[]
    {
        "/health",
        "/openapi",
        "/scalar",
        "/_blazor",
        "/css",
        "/js",
        "/images",
        "/lib",
        "/favicon"
    };

    public UserActivityLoggingMiddleware(RequestDelegate next, ILogger<UserActivityLoggingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context, ILogUserActivityQueue queue)
    {
        // Skip logging for excluded paths
        var path = context.Request.Path.Value ?? string.Empty;
        if (ExcludedPaths.Any(p => path.StartsWith(p, StringComparison.OrdinalIgnoreCase)))
        {
            await _next(context);
            return;
        }

        // Skip logging for static files
        if (context.Request.Method.Equals("GET", StringComparison.OrdinalIgnoreCase) &&
            (path.Contains(".", StringComparison.OrdinalIgnoreCase)))
        {
            await _next(context);
            return;
        }

        var stopwatch = Stopwatch.StartNew();

        try
        {
            await _next(context);
        }
        finally
        {
            stopwatch.Stop();

            try
            {
                var userId = GetUserId(context);
                var activity = new LogUserActivity
                {
                    UserId = userId,
                    UrlData = $"{context.Request.Method} {path}{context.Request.QueryString}",
                    IPAddress = GetIpAddress(context),
                    Browser = GetUserAgent(context),
                    HttpMethod = context.Request.Method,
                    UserData = GetUserData(context)
                };

                await queue.EnqueueAsync(activity);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Failed to enqueue user activity log.");
            }
        }
    }

    private static int GetUserId(HttpContext context)
    {
        var userIdClaim = context.User?.FindFirst("uid")?.Value
                         ?? context.User?.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;

        if (int.TryParse(userIdClaim, out var userId))
        {
            return userId;
        }

        // Return 0 for anonymous users
        return 0;
    }

    private static string GetIpAddress(HttpContext context)
    {
        var ipAddress = context.Connection.RemoteIpAddress?.ToString()
                       ?? context.Request.Headers["X-Forwarded-For"].FirstOrDefault()
                       ?? "Unknown";

        // Truncate if too long
        return ipAddress.Length > 50 ? ipAddress.Substring(0, 50) : ipAddress;
    }

    private static string GetUserAgent(HttpContext context)
    {
        var userAgent = context.Request.Headers.UserAgent.ToString();

        if (string.IsNullOrEmpty(userAgent))
            return "Unknown";

        // Truncate if too long
        return userAgent.Length > 500 ? userAgent.Substring(0, 500) : userAgent;
    }

    private static string? GetUserData(HttpContext context)
    {
        try
        {
            var user = context.User;
            if (user?.Identity?.IsAuthenticated != true)
                return null;

            var userData = new
            {
                UserName = user.Identity.Name,
                Roles = user.FindAll(System.Security.Claims.ClaimTypes.Role).Select(c => c.Value).ToList(),
                Email = user.FindFirst(System.Security.Claims.ClaimTypes.Email)?.Value
            };

            var json = JsonSerializer.Serialize(userData);
            return json.Length > 4000 ? json.Substring(0, 4000) : json;
        }
        catch
        {
            return null;
        }
    }
}