using CorpTemplate.Domain.Entities;
using CorpTemplate.Domain.Interfaces.Repositories;
using Microsoft.EntityFrameworkCore;

namespace CorpTemplate.Infrastructure.Persistence.Repositories;

public sealed class PasswordResetTokenRepository : Repository<PasswordResetToken>, IPasswordResetTokenRepository
{
    private readonly AppDbContext _dbContext;

    public PasswordResetTokenRepository(AppDbContext dbContext) : base(dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<PasswordResetToken?> GetByUserAndHashAsync(
        Guid userId,
        string tokenHash,
        CancellationToken cancellationToken = default)
    {
        return await _dbContext.PasswordResetTokens
            .OrderByDescending(x => x.CreatedAt)
            .FirstOrDefaultAsync(x => x.UserId == userId && x.TokenHash == tokenHash, cancellationToken);
    }

    public async Task<bool> HasRecentActiveRequestAsync(
        Guid userId,
        DateTimeOffset since,
        CancellationToken cancellationToken = default)
    {
        return await _dbContext.PasswordResetTokens
            .AnyAsync(x => x.UserId == userId
                           && x.CreatedAt >= since
                           && x.UsedAt == null
                           && x.ExpiresAt > DateTimeOffset.UtcNow, cancellationToken);
    }
}
