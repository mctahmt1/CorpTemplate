using System.Security.Cryptography;
using System.Text;
using CorpTemplate.Domain.Interfaces.Security;
using Microsoft.Extensions.Options;

namespace CorpTemplate.Infrastructure.Security;

public sealed class PasswordResetTokenService : IPasswordResetTokenService
{
    private readonly PasswordResetOptions _options;

    public PasswordResetTokenService(IOptions<PasswordResetOptions> options)
    {
        _options = options.Value;
    }

    public string GenerateToken()
    {
        var bytes = RandomNumberGenerator.GetBytes(48);
        return Convert.ToBase64String(bytes)
            .Replace("+", "-")
            .Replace("/", "_")
            .Replace("=", string.Empty);
    }

    public string HashToken(string token)
    {
        var normalized = token.Trim();
        var hash = SHA256.HashData(Encoding.UTF8.GetBytes(normalized));
        return Convert.ToHexString(hash);
    }

    public DateTimeOffset GetExpiresAt()
    {
        return DateTimeOffset.UtcNow.AddMinutes(_options.TokenExpiryMinutes);
    }

    public TimeSpan GetMinRequestInterval()
    {
        return TimeSpan.FromSeconds(_options.MinRequestIntervalSeconds);
    }

    public string GetAppName()
    {
        return _options.AppName;
    }
}
