namespace CorpTemplate.Application.Settings.Localization.DTOs;

public sealed record LocalizationSettingsDto(
    IReadOnlyCollection<string> SupportedCultures,
    LocalizationScopeSettingsDto Admin,
    LocalizationScopeSettingsDto Web);
