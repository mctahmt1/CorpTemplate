namespace Admin.Localization;

public sealed class AdminUiLocalizationOptions
{
    public const string SectionName = "AdminLocalization";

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
    public string CultureCookieName { get; set; } = "__admin.culture";
    public int RuntimeCacheSeconds { get; set; } = 30;
}
