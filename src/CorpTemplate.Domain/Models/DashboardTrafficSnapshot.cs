namespace CorpTemplate.Domain.Models;

public sealed class DashboardTrafficSnapshot
{
    public int ApiRequestsToday { get; set; }
    public int FailedRequestsToday { get; set; }
    public int WebRequestsToday { get; set; }
    public int WebUniqueVisitorsToday { get; set; }
    public IReadOnlyCollection<DashboardTrafficPoint> DailyPoints { get; set; } = Array.Empty<DashboardTrafficPoint>();
}

