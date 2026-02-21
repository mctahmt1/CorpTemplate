using CorpTemplate.Domain.Constants;
using CorpTemplate.Domain.Entities;
using CorpTemplate.Domain.Interfaces.Repositories;
using Microsoft.EntityFrameworkCore;

namespace CorpTemplate.Infrastructure.Persistence.Repositories;

public sealed class LocalizationSettingsRepository : Repository<LocalizationSettings>, ILocalizationSettingsRepository
{
    private readonly AppDbContext _dbContext;

    public LocalizationSettingsRepository(AppDbContext dbContext) : base(dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<LocalizationSettings?> GetAsync(CancellationToken cancellationToken = default)
    {
        return await GetByScopeAsync(LocalizationScopes.Web, cancellationToken);
    }

    public async Task<LocalizationSettings?> GetByScopeAsync(string scope, CancellationToken cancellationToken = default)
    {
        return await _dbContext.LocalizationSettings
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Scope == scope, cancellationToken);
    }

    public async Task<IReadOnlyCollection<LocalizationSettings>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _dbContext.LocalizationSettings
            .AsNoTracking()
            .OrderBy(x => x.Scope)
            .ToArrayAsync(cancellationToken);
    }
}
