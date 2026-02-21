namespace CorpTemplate.Application.Settings.Localization.DTOs;

public sealed record LocalizationScopeSettingsDto(
    Guid Id,
    string Scope,
    string DefaultCulture,
    IReadOnlyCollection<string> EnabledCultures,
    bool UseLanguagePrefixWhenMultiple,
    string RowVersion);
