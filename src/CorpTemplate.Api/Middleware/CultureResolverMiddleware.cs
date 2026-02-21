using System.Globalization;
using CorpTemplate.Domain.Constants;
using CorpTemplate.Domain.Interfaces.Localization;

namespace CorpTemplate.Api.Middleware;

public sealed class CultureResolverMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILocalizationSettingsProvider _localizationSettingsProvider;

    public CultureResolverMiddleware(
        RequestDelegate next,
        ILocalizationSettingsProvider localizationSettingsProvider)
    {
        _next = next;
        _localizationSettingsProvider = localizationSettingsProvider;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var runtimeSettings = await _localizationSettingsProvider.GetAsync(LocalizationScopes.Web, context.RequestAborted);
        var enabledCultures = runtimeSettings.EnabledCultures
            .Select(name => new CultureInfo(name))
            .ToArray();

        var defaultCulture = enabledCultures.FirstOrDefault(culture =>
                                 culture.Name.Equals(runtimeSettings.DefaultCulture, StringComparison.OrdinalIgnoreCase))
                             ?? new CultureInfo(runtimeSettings.DefaultCulture);
        var defaultShortCode = defaultCulture.TwoLetterISOLanguageName.ToLowerInvariant();
        var shortCodeMap = BuildShortCodeMap(enabledCultures);

        var routeCulture = context.Request.RouteValues["culture"]?.ToString();
        CultureInfo selectedCulture;

        if (string.IsNullOrWhiteSpace(routeCulture))
        {
            selectedCulture = defaultCulture;
        }
        else
        {
            var shortCode = routeCulture.Trim().ToLowerInvariant();
            if (shortCode == defaultShortCode || !shortCodeMap.TryGetValue(shortCode, out selectedCulture!))
            {
                context.Response.StatusCode = StatusCodes.Status404NotFound;
                return;
            }
        }

        CultureInfo.CurrentCulture = selectedCulture;
        CultureInfo.CurrentUICulture = selectedCulture;

        await _next(context);
    }

    private static Dictionary<string, CultureInfo> BuildShortCodeMap(IEnumerable<CultureInfo> enabledCultures)
    {
        var map = new Dictionary<string, CultureInfo>(StringComparer.OrdinalIgnoreCase);
        foreach (var culture in enabledCultures)
        {
            var shortCode = culture.TwoLetterISOLanguageName.ToLowerInvariant();
            if (!map.ContainsKey(shortCode))
            {
                map[shortCode] = culture;
            }
        }

        return map;
    }
}
