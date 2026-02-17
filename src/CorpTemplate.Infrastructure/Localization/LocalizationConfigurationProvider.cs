using CorpTemplate.Domain.Interfaces.Localization;
using Microsoft.Extensions.Options;

namespace CorpTemplate.Infrastructure.Localization;

public sealed class LocalizationConfigurationProvider : ILocalizationConfigurationProvider
{
    private readonly LocalizationOptions _options;

    public LocalizationConfigurationProvider(IOptions<LocalizationOptions> options)
    {
        _options = options.Value;
    }

    public IReadOnlyCollection<string> SupportedCultures => _options.SupportedCultures;
}
