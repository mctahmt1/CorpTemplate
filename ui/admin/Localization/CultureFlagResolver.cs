using System.Globalization;

namespace Admin.Localization;

public static class CultureFlagResolver
{
    private static readonly IReadOnlyDictionary<string, string> ExplicitCultureFlagCodes =
        new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            ["tr-TR"] = "tr",
            ["en-US"] = "us",
            ["en-GB"] = "gb",
            ["ar-SA"] = "sa"
        };

    public static string GetFlagCode(string culture)
    {
        if (string.IsNullOrWhiteSpace(culture))
        {
            return "tr";
        }

        if (ExplicitCultureFlagCodes.TryGetValue(culture.Trim(), out var explicitCode))
        {
            return explicitCode;
        }

        try
        {
            var cultureInfo = CultureInfo.GetCultureInfo(culture.Trim());
            var parts = cultureInfo.Name.Split('-', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

            if (parts.Length > 1 && !string.IsNullOrWhiteSpace(parts[1]))
            {
                return parts[1].ToLowerInvariant();
            }

            var language = cultureInfo.TwoLetterISOLanguageName.ToLowerInvariant();
            if (language == "en")
            {
                return "us";
            }

            return language;
        }
        catch (CultureNotFoundException)
        {
            var fallback = culture.Split('-', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries).FirstOrDefault();
            return string.IsNullOrWhiteSpace(fallback) ? "tr" : fallback.ToLowerInvariant();
        }
    }

    public static string GetFlagPath(string culture)
    {
        return $"/assets/img/flags/{GetFlagCode(culture)}.svg";
    }
}
