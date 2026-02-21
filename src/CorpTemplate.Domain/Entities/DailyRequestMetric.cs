namespace CorpTemplate.Domain.Entities;

public sealed class DailyRequestMetric
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public DateTime DateUtc { get; set; }
    public string Channel { get; set; } = string.Empty;
    public int TotalRequests { get; set; }
    public int FailedRequests { get; set; }
    public int UniqueVisitors { get; set; }
    public DateTimeOffset UpdatedAt { get; set; }
}

