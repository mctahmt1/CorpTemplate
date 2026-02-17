namespace CorpTemplate.Application.Settings.Localization.DTOs;

public sealed record LocalizationSettingsDto(
    Guid Id,
    string DefaultCulture,
    IReadOnlyCollection<string> EnabledCultures,
    bool UseLanguagePrefixWhenMultiple,
    string RowVersion);
