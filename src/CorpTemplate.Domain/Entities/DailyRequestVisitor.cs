namespace CorpTemplate.Domain.Entities;

public sealed class DailyRequestVisitor
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public DateTime DateUtc { get; set; }
    public string Channel { get; set; } = string.Empty;
    public string VisitorHash { get; set; } = string.Empty;
    public DateTimeOffset FirstSeenAt { get; set; }
}

