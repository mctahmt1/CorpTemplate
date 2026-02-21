using System.Globalization;

namespace Admin.Localization;

public sealed class AdminUiResourceCultureProvider : IAdminUiResourceCultureProvider
{
    private const string ResourcePrefix = "Localization.SharedResource.";
    private readonly IWebHostEnvironment _environment;
    private readonly ILogger<AdminUiResourceCultureProvider> _logger;
    private readonly Lazy<IReadOnlyCollection<string>> _availableCultures;

    public AdminUiResourceCultureProvider(
        IWebHostEnvironment environment,
        ILogger<AdminUiResourceCultureProvider> logger)
    {
        _environment = environment;
        _logger = logger;
        _availableCultures = new Lazy<IReadOnlyCollection<string>>(LoadCultures);
    }

    public IReadOnlyCollection<string> GetAvailableCultures() => _availableCultures.Value;

    private IReadOnlyCollection<string> LoadCultures()
    {
        try
        {
            var resourcesPath = Path.Combine(_environment.ContentRootPath, "Resources");
            if (!Directory.Exists(resourcesPath))
            {
                return ["tr-TR"];
            }

            var files = Directory.GetFiles(resourcesPath, $"{ResourcePrefix}*.resx", SearchOption.TopDirectoryOnly);
            var cultures = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            foreach (var file in files)
            {
                var name = Path.GetFileName(file);
                if (!name.StartsWith(ResourcePrefix, StringComparison.OrdinalIgnoreCase) ||
                    !name.EndsWith(".resx", StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }

                var culture = name[ResourcePrefix.Length..^".resx".Length].Trim();
                if (string.IsNullOrWhiteSpace(culture))
                {
                    continue;
                }

                try
                {
                    _ = CultureInfo.GetCultureInfo(culture);
                    cultures.Add(culture);
                }
                catch (CultureNotFoundException)
                {
                    _logger.LogWarning("Invalid resource culture skipped: {Culture}", culture);
                }
            }

            if (cultures.Count == 0)
            {
                cultures.Add("tr-TR");
            }

            return cultures
                .OrderBy(x => x, StringComparer.OrdinalIgnoreCase)
                .ToArray();
        }
        catch (Exception exception)
        {
            _logger.LogWarning(exception, "Admin resource cultures could not be discovered. Falling back to tr-TR.");
            return ["tr-TR"];
        }
    }
}
