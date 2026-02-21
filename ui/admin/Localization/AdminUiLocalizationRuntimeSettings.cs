namespace Admin.Localization;

public sealed record AdminUiLocalizationRuntimeSettings(
    string DefaultCulture,
    IReadOnlyCollection<string> EnabledCultures);
