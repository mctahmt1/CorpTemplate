using CorpTemplate.Domain.Constants;
using CorpTemplate.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace CorpTemplate.Infrastructure.Persistence.Seed;

public sealed class DashboardDemoDataSeeder
{
    private readonly AppDbContext _dbContext;
    private readonly DashboardDemoSeedOptions _options;
    private readonly ILogger<DashboardDemoDataSeeder> _logger;

    public DashboardDemoDataSeeder(
        AppDbContext dbContext,
        IOptions<DashboardDemoSeedOptions> options,
        ILogger<DashboardDemoDataSeeder> logger)
    {
        _dbContext = dbContext;
        _options = options.Value;
        _logger = logger;
    }

    public async Task SeedAsync(CancellationToken cancellationToken = default)
    {
        if (!_options.Enabled)
        {
            return;
        }

        var days = Math.Clamp(_options.Days, 7, 60);
        var today = DateTime.UtcNow.Date;
        var fromDate = today.AddDays(-(days - 1));
        var random = new Random(20260221);
        var metrics = new List<DailyRequestMetric>(days * 2);
        var visitors = new List<DailyRequestVisitor>(days * 20);

        var existingMetricKeys = await _dbContext.DailyRequestMetrics
            .Where(x => x.DateUtc >= fromDate && x.DateUtc <= today)
            .Select(x => new { x.DateUtc, x.Channel })
            .ToListAsync(cancellationToken);

        var existingVisitorChannelKeys = await _dbContext.DailyRequestVisitors
            .Where(x => x.DateUtc >= fromDate && x.DateUtc <= today)
            .Select(x => new { x.DateUtc, x.Channel })
            .Distinct()
            .ToListAsync(cancellationToken);

        var metricKeySet = existingMetricKeys
            .Select(x => BuildKey(x.DateUtc, x.Channel))
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        var visitorChannelKeySet = existingVisitorChannelKeys
            .Select(x => BuildKey(x.DateUtc, x.Channel))
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        for (var i = days - 1; i >= 0; i--)
        {
            var date = today.AddDays(-i);
            var webRequests = random.Next(450, 1400);
            var webFailures = random.Next(6, 45);
            var webVisitors = Math.Clamp(webRequests / 4 + random.Next(-25, 30), 90, 520);

            var adminRequests = random.Next(80, 260);
            var adminFailures = random.Next(1, 12);
            var adminVisitors = Math.Clamp(adminRequests / 7 + random.Next(-5, 8), 10, 60);

            var webMetricKey = BuildKey(date, AnalyticsChannels.Web);
            if (!metricKeySet.Contains(webMetricKey))
            {
                metrics.Add(new DailyRequestMetric
                {
                    DateUtc = date,
                    Channel = AnalyticsChannels.Web,
                    TotalRequests = webRequests,
                    FailedRequests = webFailures,
                    UniqueVisitors = webVisitors,
                    UpdatedAt = DateTimeOffset.UtcNow
                });
            }

            var adminMetricKey = BuildKey(date, AnalyticsChannels.Admin);
            if (!metricKeySet.Contains(adminMetricKey))
            {
                metrics.Add(new DailyRequestMetric
                {
                    DateUtc = date,
                    Channel = AnalyticsChannels.Admin,
                    TotalRequests = adminRequests,
                    FailedRequests = adminFailures,
                    UniqueVisitors = adminVisitors,
                    UpdatedAt = DateTimeOffset.UtcNow
                });
            }

            if (!visitorChannelKeySet.Contains(webMetricKey))
            {
                for (var v = 0; v < webVisitors; v++)
                {
                    visitors.Add(new DailyRequestVisitor
                    {
                        DateUtc = date,
                        Channel = AnalyticsChannels.Web,
                        VisitorHash = $"seed-web-{date:yyyyMMdd}-{v:D4}",
                        FirstSeenAt = DateTimeOffset.UtcNow
                    });
                }
            }

            if (!visitorChannelKeySet.Contains(adminMetricKey))
            {
                for (var v = 0; v < adminVisitors; v++)
                {
                    visitors.Add(new DailyRequestVisitor
                    {
                        DateUtc = date,
                        Channel = AnalyticsChannels.Admin,
                        VisitorHash = $"seed-admin-{date:yyyyMMdd}-{v:D4}",
                        FirstSeenAt = DateTimeOffset.UtcNow
                    });
                }
            }
        }

        if (metrics.Count == 0 && visitors.Count == 0)
        {
            return;
        }

        if (metrics.Count > 0)
        {
            await _dbContext.DailyRequestMetrics.AddRangeAsync(metrics, cancellationToken);
        }

        if (visitors.Count > 0)
        {
            await _dbContext.DailyRequestVisitors.AddRangeAsync(visitors, cancellationToken);
        }

        await _dbContext.SaveChangesAsync(cancellationToken);

        _logger.LogInformation(
            "Dashboard demo analytics seeded. Added metrics: {MetricCount}, added visitors: {VisitorCount}, window: {Days} days.",
            metrics.Count,
            visitors.Count,
            days);
    }

    private static string BuildKey(DateTime dateUtc, string channel)
    {
        return $"{dateUtc:yyyyMMdd}:{channel.ToLowerInvariant()}";
    }
}
