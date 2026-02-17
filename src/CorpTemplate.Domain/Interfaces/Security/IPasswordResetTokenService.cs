namespace CorpTemplate.Domain.Interfaces.Security;

public interface IPasswordResetTokenService
{
    string GenerateToken();
    string HashToken(string token);
    DateTimeOffset GetExpiresAt();
    TimeSpan GetMinRequestInterval();
    string GetAppName();
}
