namespace CorpTemplate.Infrastructure.Persistence.Seed;

public sealed class AdminSeedOptions
{
    public const string SectionName = "AdminSeed";

    public string Email { get; set; } = "admin@local.test";
    public string Password { get; set; } = "ChangeMe123!";
    public string DisplayName { get; set; } = "System Admin";
}
