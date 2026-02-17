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
        return await _dbContext.LocalizationSettings.AsNoTracking().FirstOrDefaultAsync(cancellationToken);
    }
}
