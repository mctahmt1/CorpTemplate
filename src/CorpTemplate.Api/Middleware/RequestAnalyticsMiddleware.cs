using System.Security.Cryptography;
using System.Text;
using CorpTemplate.Domain.Constants;
using CorpTemplate.Domain.Interfaces.Repositories;

namespace CorpTemplate.Api.Middleware;

public sealed class RequestAnalyticsMiddleware
{
    private const string ClientAppHeaderName = "X-Client-App";
    private readonly RequestDelegate _next;
    private readonly ILogger<RequestAnalyticsMiddleware> _logger;

    public RequestAnalyticsMiddleware(RequestDelegate next, ILogger<RequestAnalyticsMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context, IRequestAnalyticsRepository analyticsRepository)
    {
        var path = context.Request.Path.Value ?? string.Empty;
        if (!ShouldTrack(path))
        {
            await _next(context);
            return;
        }

        await _next(context);

        try
        {
            var channel = ResolveChannel(context);
            var visitorHash = BuildVisitorHash(context);
            var isFailed = context.Response.StatusCode >= StatusCodes.Status400BadRequest;

            await analyticsRepository.RecordRequestAsync(
                DateTime.UtcNow,
                channel,
                visitorHash,
                isFailed,
                context.RequestAborted);
        }
        catch (Exception exception)
        {
            _logger.LogWarning(exception, "Request analytics could not be recorded.");
        }
    }

    private static bool ShouldTrack(string path)
    {
        if (string.IsNullOrWhiteSpace(path))
        {
            return false;
        }

        if (path.Contains("/swagger", StringComparison.OrdinalIgnoreCase))
        {
            return false;
        }

        return path.Contains("/api/", StringComparison.OrdinalIgnoreCase);
    }

    private static string ResolveChannel(HttpContext context)
    {
        var headerValue = context.Request.Headers[ClientAppHeaderName].ToString();
        if (headerValue.Equals("admin", StringComparison.OrdinalIgnoreCase))
        {
            return AnalyticsChannels.Admin;
        }

        if (headerValue.Equals("web", StringComparison.OrdinalIgnoreCase))
        {
            return AnalyticsChannels.Web;
        }

        var path = context.Request.Path.Value ?? string.Empty;
        return path.Contains("/api/admin", StringComparison.OrdinalIgnoreCase)
            ? AnalyticsChannels.Admin
            : AnalyticsChannels.Web;
    }

    private static string BuildVisitorHash(HttpContext context)
    {
        var forwarded = context.Request.Headers["X-Forwarded-For"].ToString();
        var ip = !string.IsNullOrWhiteSpace(forwarded)
            ? forwarded.Split(',')[0].Trim()
            : context.Connection.RemoteIpAddress?.ToString() ?? "unknown";

        var userAgent = context.Request.Headers.UserAgent.ToString();
        var raw = $"{ip}|{userAgent}";
        var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(raw));
        return Convert.ToHexString(bytes);
    }
}

