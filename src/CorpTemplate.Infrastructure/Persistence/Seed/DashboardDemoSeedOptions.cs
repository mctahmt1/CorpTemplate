namespace CorpTemplate.Infrastructure.Persistence.Seed;

public sealed class DashboardDemoSeedOptions
{
    public const string SectionName = "DashboardDemoSeed";

    public bool Enabled { get; set; }
    public int Days { get; set; } = 14;
}

