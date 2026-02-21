namespace CorpTemplate.Domain.Models;

public sealed record LocalizationRuntimeSettings(
    string Scope,
    string DefaultCulture,
    IReadOnlyCollection<string> EnabledCultures,
    bool UseLanguagePrefixWhenMultiple);
