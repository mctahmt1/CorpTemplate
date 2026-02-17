namespace CorpTemplate.Domain.Entities;

public sealed class PasswordResetToken
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid UserId { get; set; }
    public string TokenHash { get; set; } = string.Empty;
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset ExpiresAt { get; set; }
    public DateTimeOffset? UsedAt { get; set; }
    public string? RequestedIp { get; set; }

    public User User { get; set; } = null!;

    public bool IsActive => UsedAt is null && ExpiresAt > DateTimeOffset.UtcNow;
}
