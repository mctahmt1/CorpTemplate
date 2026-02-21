namespace CorpTemplate.Infrastructure.Localization;

public sealed class LocalizationOptions
{
    public const string SectionName = "Localization";

    public List<string> SupportedCultures { get; set; } =
    [
        "tr-TR",
        "en-US",
        "ar-SA",
        "de-DE",
        "fr-FR",
        "es-ES",
        "it-IT",
        "ru-RU",
        "ja-JP",
        "zh-CN"
    ];
    public string DefaultCulture { get; set; } = "tr-TR";
    public bool UseLanguagePrefixWhenMultiple { get; set; } = true;
    public string ResourcesPath { get; set; } = "Resources";
    public int RuntimeCacheSeconds { get; set; } = 30;
}
