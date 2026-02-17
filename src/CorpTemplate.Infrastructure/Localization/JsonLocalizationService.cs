using System.Globalization;
using System.Text.Json;
using CorpTemplate.Domain.Interfaces.Localization;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace CorpTemplate.Infrastructure.Localization;

public sealed class JsonLocalizationService : ILocalizationService
{
    private readonly LocalizationOptions _options;
    private readonly ILogger<JsonLocalizationService> _logger;
    private readonly Dictionary<string, Dictionary<string, string>> _translations;

    public JsonLocalizationService(
        IOptions<LocalizationOptions> options,
        IHostEnvironment hostEnvironment,
        ILogger<JsonLocalizationService> logger)
    {
        _options = options.Value;
        _logger = logger;
        _translations = LoadTranslations(hostEnvironment.ContentRootPath);
    }

    public string GetString(string key)
    {
        if (string.IsNullOrWhiteSpace(key))
        {
            return string.Empty;
        }

        var currentCulture = CultureInfo.CurrentUICulture.Name;
        if (_translations.TryGetValue(currentCulture, out var cultureValues) &&
            cultureValues.TryGetValue(key, out var localizedValue))
        {
            return localizedValue;
        }

        var neutralCulture = CultureInfo.CurrentUICulture.TwoLetterISOLanguageName;
        var fallbackCulture = _translations.Keys
            .FirstOrDefault(x => x.StartsWith(neutralCulture, StringComparison.OrdinalIgnoreCase));

        if (fallbackCulture is not null &&
            _translations[fallbackCulture].TryGetValue(key, out localizedValue))
        {
            return localizedValue;
        }

        if (_translations.TryGetValue(_options.DefaultCulture, out var defaultValues) &&
            defaultValues.TryGetValue(key, out localizedValue))
        {
            return localizedValue;
        }

        return key;
    }

    private Dictionary<string, Dictionary<string, string>> LoadTranslations(string contentRootPath)
    {
        var result = new Dictionary<string, Dictionary<string, string>>(StringComparer.OrdinalIgnoreCase);
        var resourcesPath = Path.Combine(contentRootPath, _options.ResourcesPath);

        if (!Directory.Exists(resourcesPath))
        {
            _logger.LogWarning("Localization resources folder was not found: {ResourcesPath}", resourcesPath);
            return result;
        }

        foreach (var filePath in Directory.EnumerateFiles(resourcesPath, "*.json", SearchOption.TopDirectoryOnly))
        {
            try
            {
                var cultureName = Path.GetFileNameWithoutExtension(filePath);
                var json = File.ReadAllText(filePath);
                var parsed = JsonSerializer.Deserialize<Dictionary<string, string>>(json);
                if (parsed is null)
                {
                    continue;
                }

                result[cultureName] = new Dictionary<string, string>(parsed, StringComparer.OrdinalIgnoreCase);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to load localization file: {FilePath}", filePath);
            }
        }

        return result;
    }
}
