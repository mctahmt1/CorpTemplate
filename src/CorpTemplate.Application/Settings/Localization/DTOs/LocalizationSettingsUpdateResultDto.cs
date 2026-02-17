namespace CorpTemplate.Application.Settings.Localization.DTOs;

public sealed record LocalizationSettingsUpdateResultDto(
    Guid Id,
    string DefaultCulture,
    IReadOnlyCollection<string> EnabledCultures,
    bool UseLanguagePrefixWhenMultiple,
    string RowVersion,
    bool RestartRequired);
