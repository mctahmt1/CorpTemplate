using Admin.Api;
using Admin.Security;
using Microsoft.Extensions.Options;

namespace Admin.Localization;

public sealed class AdminUiLocalizationRuntimeProvider : IAdminUiLocalizationRuntimeProvider
{
    private readonly IAdminApiClient _apiClient;
    private readonly IAdminAuthService _authService;
    private readonly IAdminUiResourceCultureProvider _resourceCultureProvider;
    private readonly AdminUiLocalizationOptions _options;

    public AdminUiLocalizationRuntimeProvider(
        IAdminApiClient apiClient,
        IAdminAuthService authService,
        IAdminUiResourceCultureProvider resourceCultureProvider,
        IOptions<AdminUiLocalizationOptions> options)
    {
        _apiClient = apiClient;
        _authService = authService;
        _resourceCultureProvider = resourceCultureProvider;
        _options = options.Value;
    }

    public async Task<AdminUiLocalizationRuntimeSettings> GetAsync(HttpContext context, CancellationToken cancellationToken = default)
    {
        var availableCultures = _resourceCultureProvider.GetAvailableCultures();
        var availableSet = availableCultures.ToHashSet(StringComparer.OrdinalIgnoreCase);

        var accessToken = _authService.GetAccessToken(context);
        if (string.IsNullOrWhiteSpace(accessToken))
        {
            return BuildFallback(availableCultures, availableSet);
        }

        var response = await _apiClient.GetAsync<LocalizationSettingsDto>(
            "/admin/settings/localization",
            accessToken,
            cancellationToken);

        if (!response.Success || response.Data is null)
        {
            return BuildFallback(availableCultures, availableSet);
        }

        var enabled = response.Data.Admin.EnabledCultures
            .Where(x => !string.IsNullOrWhiteSpace(x))
            .Select(x => x.Trim())
            .Where(x => availableSet.Contains(x))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToArray();

        if (enabled.Length == 0)
        {
            return BuildFallback(availableCultures, availableSet);
        }

        var defaultCulture = enabled.FirstOrDefault(x =>
                                 x.Equals(response.Data.Admin.DefaultCulture, StringComparison.OrdinalIgnoreCase))
                             ?? enabled[0];

        return new AdminUiLocalizationRuntimeSettings(defaultCulture, enabled);
    }

    private AdminUiLocalizationRuntimeSettings BuildFallback(
        IReadOnlyCollection<string> availableCultures,
        HashSet<string> availableSet)
    {
        var enabled = _options.SupportedCultures
            .Where(x => !string.IsNullOrWhiteSpace(x))
            .Select(x => x.Trim())
            .Where(x => availableSet.Contains(x))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToArray();

        if (enabled.Length == 0)
        {
            enabled = availableCultures.Count > 0
                ? availableCultures.ToArray()
                : [_options.DefaultCulture];
        }

        var defaultCulture = enabled.FirstOrDefault(x => x.Equals(_options.DefaultCulture, StringComparison.OrdinalIgnoreCase))
                             ?? enabled[0];

        return new AdminUiLocalizationRuntimeSettings(defaultCulture, enabled);
    }
}
