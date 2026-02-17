using CorpTemplate.Domain.Entities;

namespace CorpTemplate.Domain.Interfaces.Repositories;

public interface IPasswordResetTokenRepository : IRepository<PasswordResetToken>
{
    Task<PasswordResetToken?> GetByUserAndHashAsync(
        Guid userId,
        string tokenHash,
        CancellationToken cancellationToken = default);

    Task<bool> HasRecentActiveRequestAsync(
        Guid userId,
        DateTimeOffset since,
        CancellationToken cancellationToken = default);
}
