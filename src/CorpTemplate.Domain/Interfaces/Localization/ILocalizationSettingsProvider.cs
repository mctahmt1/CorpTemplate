using CorpTemplate.Domain.Models;

namespace CorpTemplate.Domain.Interfaces.Localization;

public interface ILocalizationSettingsProvider
{
    Task<LocalizationRuntimeSettings> GetAsync(string scope, CancellationToken cancellationToken = default);
}
