namespace CorpTemplate.Application.Settings.Localization.DTOs;

public sealed record LocalizationSettingsUpdateResultDto(
    IReadOnlyCollection<string> SupportedCultures,
    LocalizationScopeSettingsDto Admin,
    LocalizationScopeSettingsDto Web,
    bool RestartRequired);
