using CorpTemplate.Domain.Entities;

namespace CorpTemplate.Domain.Interfaces.Repositories;

public interface ILocalizationSettingsRepository : IRepository<LocalizationSettings>
{
    Task<LocalizationSettings?> GetAsync(CancellationToken cancellationToken = default);
    Task<LocalizationSettings?> GetByScopeAsync(string scope, CancellationToken cancellationToken = default);
    Task<IReadOnlyCollection<LocalizationSettings>> GetAllAsync(CancellationToken cancellationToken = default);
}
