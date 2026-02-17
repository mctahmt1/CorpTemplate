namespace CorpTemplate.Infrastructure.Localization;

public sealed class LocalizationOptions
{
    public const string SectionName = "Localization";

    public List<string> SupportedCultures { get; set; } = ["tr-TR"];
    public string DefaultCulture { get; set; } = "tr-TR";
    public bool UseLanguagePrefixWhenMultiple { get; set; } = true;
    public string ResourcesPath { get; set; } = "Resources";
}
