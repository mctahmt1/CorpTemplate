using CorpTemplate.Domain.Models;

namespace CorpTemplate.Domain.Interfaces.Repositories;

public interface IRequestAnalyticsRepository
{
    Task RecordRequestAsync(
        DateTime dateUtc,
        string channel,
        string visitorHash,
        bool isFailed,
        CancellationToken cancellationToken = default);

    Task<DashboardTrafficSnapshot> GetTrafficSnapshotAsync(
        DateTime fromDateUtc,
        DateTime toDateUtc,
        CancellationToken cancellationToken = default);
}

