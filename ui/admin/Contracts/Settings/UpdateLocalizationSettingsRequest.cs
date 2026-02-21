namespace Admin.Contracts.Settings;

public sealed class UpdateLocalizationSettingsRequest
{
    public LocalizationScopeUpdateRequest Admin { get; set; } = new();
    public LocalizationScopeUpdateRequest Web { get; set; } = new();
}

public sealed class LocalizationScopeUpdateRequest
{
    public string DefaultCulture { get; set; } = string.Empty;
    public IReadOnlyCollection<string> EnabledCultures { get; set; } = Array.Empty<string>();
    public bool UseLanguagePrefixWhenMultiple { get; set; }
    public string RowVersion { get; set; } = string.Empty;
}
