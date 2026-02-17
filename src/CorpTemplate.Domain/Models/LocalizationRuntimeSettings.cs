namespace CorpTemplate.Domain.Models;

public sealed record LocalizationRuntimeSettings(
    string DefaultCulture,
    IReadOnlyCollection<string> EnabledCultures,
    bool UseLanguagePrefixWhenMultiple);
