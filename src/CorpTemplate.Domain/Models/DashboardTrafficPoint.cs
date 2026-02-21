namespace CorpTemplate.Domain.Models;

public sealed record DashboardTrafficPoint(
    DateTime DateUtc,
    int TotalRequests,
    int FailedRequests,
    int WebRequests,
    int WebUniqueVisitors);

