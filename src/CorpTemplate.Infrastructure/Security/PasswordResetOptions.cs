namespace CorpTemplate.Infrastructure.Security;

public sealed class PasswordResetOptions
{
    public const string SectionName = "PasswordReset";

    public int TokenExpiryMinutes { get; set; } = 60;
    public int MinRequestIntervalSeconds { get; set; } = 120;
    public string ResetUrlTemplate { get; set; } = "https://localhost:5271/admin/reset-password?email={{email}}&token={{token}}";
    public string AppName { get; set; } = "CorpTemplate";
}
