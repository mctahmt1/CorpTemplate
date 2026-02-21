namespace CorpTemplate.Application.Settings.Localization.Commands.UpdateLocalizationSettings;

public sealed record LocalizationScopeUpdateDto(
    string DefaultCulture,
    IReadOnlyCollection<string> EnabledCultures,
    bool UseLanguagePrefixWhenMultiple,
    string RowVersion);
