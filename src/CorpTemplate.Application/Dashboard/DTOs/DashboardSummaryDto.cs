namespace CorpTemplate.Application.Dashboard.DTOs;

public sealed class DashboardSummaryDto
{
    public int TotalUsers { get; set; }
    public int ActiveUsers { get; set; }
    public int ApiRequestsToday { get; set; }
    public int FailedRequestsToday { get; set; }
    public int WebRequestsToday { get; set; }
    public int WebUniqueVisitorsToday { get; set; }
    public IReadOnlyCollection<DashboardDailyPointDto> DailyPoints { get; set; } = Array.Empty<DashboardDailyPointDto>();
}

public sealed record DashboardDailyPointDto(
    DateTime DateUtc,
    int TotalRequests,
    int FailedRequests,
    int WebRequests,
    int WebUniqueVisitors);

