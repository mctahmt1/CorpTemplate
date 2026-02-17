using CorpTemplate.Domain.Entities;

namespace CorpTemplate.Domain.Interfaces.Security;

public interface ITokenService
{
    string GenerateAccessToken(User user, IEnumerable<string> roles, IEnumerable<string> permissions);
    RefreshToken GenerateRefreshToken(Guid userId);
    DateTimeOffset GetAccessTokenExpiresAt();
}
