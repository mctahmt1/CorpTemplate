using CorpTemplate.Domain.Entities;

namespace CorpTemplate.Domain.Interfaces.Repositories;

public interface ILocalizationSettingsRepository : IRepository<LocalizationSettings>
{
    Task<LocalizationSettings?> GetAsync(CancellationToken cancellationToken = default);
}
