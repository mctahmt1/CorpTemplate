using CorpTemplate.Domain.Models;

namespace CorpTemplate.Domain.Interfaces.Localization;

public interface ILocalizationSettingsProvider
{
    Task<LocalizationRuntimeSettings> GetAsync(CancellationToken cancellationToken = default);
}
