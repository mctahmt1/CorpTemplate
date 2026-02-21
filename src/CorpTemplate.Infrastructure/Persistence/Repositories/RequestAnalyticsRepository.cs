using CorpTemplate.Domain.Constants;
using CorpTemplate.Domain.Entities;
using CorpTemplate.Domain.Interfaces.Repositories;
using CorpTemplate.Domain.Models;
using Microsoft.EntityFrameworkCore;

namespace CorpTemplate.Infrastructure.Persistence.Repositories;

public sealed class RequestAnalyticsRepository : IRequestAnalyticsRepository
{
    private readonly AppDbContext _dbContext;

    public RequestAnalyticsRepository(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task RecordRequestAsync(
        DateTime dateUtc,
        string channel,
        string visitorHash,
        bool isFailed,
        CancellationToken cancellationToken = default)
    {
        var date = dateUtc.Date;
        var normalizedChannel = NormalizeChannel(channel);
        var now = DateTimeOffset.UtcNow;

        var metric = await _dbContext.DailyRequestMetrics
            .FirstOrDefaultAsync(x => x.DateUtc == date && x.Channel == normalizedChannel, cancellationToken);

        if (metric is null)
        {
            metric = new DailyRequestMetric
            {
                DateUtc = date,
                Channel = normalizedChannel,
                TotalRequests = 0,
                FailedRequests = 0,
                UniqueVisitors = 0,
                UpdatedAt = now
            };

            await _dbContext.DailyRequestMetrics.AddAsync(metric, cancellationToken);
        }

        metric.TotalRequests++;
        if (isFailed)
        {
            metric.FailedRequests++;
        }

        var hasVisitor = await _dbContext.DailyRequestVisitors.AnyAsync(
            x => x.DateUtc == date && x.Channel == normalizedChannel && x.VisitorHash == visitorHash,
            cancellationToken);

        if (!hasVisitor)
        {
            await _dbContext.DailyRequestVisitors.AddAsync(new DailyRequestVisitor
            {
                DateUtc = date,
                Channel = normalizedChannel,
                VisitorHash = visitorHash,
                FirstSeenAt = now
            }, cancellationToken);

            metric.UniqueVisitors++;
        }

        metric.UpdatedAt = now;

        await _dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task<DashboardTrafficSnapshot> GetTrafficSnapshotAsync(
        DateTime fromDateUtc,
        DateTime toDateUtc,
        CancellationToken cancellationToken = default)
    {
        var fromDate = fromDateUtc.Date;
        var toDate = toDateUtc.Date;
        var today = DateTime.UtcNow.Date;

        var metrics = await _dbContext.DailyRequestMetrics
            .Where(x => x.DateUtc >= fromDate && x.DateUtc <= toDate)
            .ToListAsync(cancellationToken);

        var todayMetrics = metrics.Where(x => x.DateUtc == today).ToArray();

        var allDates = Enumerable.Range(0, Math.Max(1, (toDate - fromDate).Days + 1))
            .Select(offset => fromDate.AddDays(offset))
            .ToArray();

        var points = allDates
            .Select(date =>
            {
                var dateMetrics = metrics.Where(x => x.DateUtc == date).ToArray();
                return new DashboardTrafficPoint(
                    DateUtc: date,
                    TotalRequests: dateMetrics.Sum(x => x.TotalRequests),
                    FailedRequests: dateMetrics.Sum(x => x.FailedRequests),
                    WebRequests: dateMetrics.Where(x => x.Channel == AnalyticsChannels.Web).Sum(x => x.TotalRequests),
                    WebUniqueVisitors: dateMetrics.Where(x => x.Channel == AnalyticsChannels.Web).Sum(x => x.UniqueVisitors));
            })
            .ToArray();

        return new DashboardTrafficSnapshot
        {
            ApiRequestsToday = todayMetrics.Sum(x => x.TotalRequests),
            FailedRequestsToday = todayMetrics.Sum(x => x.FailedRequests),
            WebRequestsToday = todayMetrics
                .Where(x => x.Channel == AnalyticsChannels.Web)
                .Sum(x => x.TotalRequests),
            WebUniqueVisitorsToday = todayMetrics
                .Where(x => x.Channel == AnalyticsChannels.Web)
                .Sum(x => x.UniqueVisitors),
            DailyPoints = points
        };
    }

    private static string NormalizeChannel(string channel)
    {
        if (string.Equals(channel, AnalyticsChannels.Admin, StringComparison.OrdinalIgnoreCase))
        {
            return AnalyticsChannels.Admin;
        }

        return AnalyticsChannels.Web;
    }
}

