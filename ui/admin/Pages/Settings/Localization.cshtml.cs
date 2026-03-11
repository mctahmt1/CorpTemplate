using Admin.Api;
using Admin.Contracts.Settings;
using Admin.Infrastructure.AdminUi;
using Admin.Localization;
using Admin.Security;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Localization;
using System.Globalization;
using System.Text.Json;

namespace Admin.Pages.Settings;

public sealed class LocalizationModel : AdminUiPageModelBase
{
    private const string FallbackCulture = "tr-TR";

    private readonly IAdminApiClient _apiClient;
    private readonly IAdminAuthService _authService;
    private readonly IAdminUiResourceCultureProvider _resourceCultureProvider;
    private readonly IStringLocalizer<SharedResource> _localizer;
    private const string TempResultTypeKey = "Localization.ResultType";
    private const string TempResultMessageKey = "Localization.ResultMessage";
    private const string TempResultDetailsKey = "Localization.ResultDetails";
    private const string TempReloadAfterModalCloseKey = "Localization.ReloadAfterModalClose";
    private const string TempRestartRequiredKey = "Localization.RestartRequired";

    public LocalizationModel(
        IAdminApiClient apiClient,
        IAdminAuthService authService,
        IAdminUiResourceCultureProvider resourceCultureProvider,
        IStringLocalizer<SharedResource> localizer)
    {
        _apiClient = apiClient;
        _authService = authService;
        _resourceCultureProvider = resourceCultureProvider;
        _localizer = localizer;
    }

    [BindProperty]
    public LocalizationInput Input { get; set; } = new();

    public IReadOnlyCollection<string> SupportedCultures => NormalizeCultures(Input.SupportedCultures);
    public IReadOnlyCollection<string> AdminSupportedCultures =>
        NormalizeCultures(SupportedCultures.Where(x => AvailableAdminResourceCulturesSet.Contains(x)));
    public IReadOnlyCollection<string> AdminDefaultCultureOptions => BuildDefaultCultureOptions(Input.Admin.EnabledCultures, AdminSupportedCultures);
    public IReadOnlyCollection<string> WebDefaultCultureOptions => BuildDefaultCultureOptions(Input.Web.EnabledCultures, SupportedCultures);

    public string? PageErrorMessage { get; private set; }

    public string? ResultMessage { get; private set; }
    public IReadOnlyCollection<string> ResultDetails { get; private set; } = Array.Empty<string>();
    public string ResultType { get; private set; } = "success";
    public bool ReloadAfterModalClose { get; private set; }
    public bool RestartRequired { get; private set; }

    public bool ShowResultModal => !string.IsNullOrWhiteSpace(ResultMessage);

    private HashSet<string> AvailableAdminResourceCulturesSet =>
        _resourceCultureProvider.GetAvailableCultures().ToHashSet(StringComparer.OrdinalIgnoreCase);

    public async Task<IActionResult> OnGetAsync(CancellationToken cancellationToken)
    {
        var authResult = EnsureAuthenticated();
        if (authResult is not null)
        {
            return authResult;
        }

        RestoreResultFromTempData();
        await LoadSettingsAsync(cancellationToken);
        return Page();
    }

    public async Task<IActionResult> OnPostSaveAdminAsync(CancellationToken cancellationToken)
    {
        var authResult = EnsureAuthenticated();
        if (authResult is not null)
        {
            return authResult;
        }

        var postedAdmin = CloneScope(Input.Admin);
        var settingsResponse = await _apiClient.GetAsync<LocalizationSettingsDto>(
            "/admin/settings/localization",
            _authService.GetAccessToken(HttpContext),
            cancellationToken);

        if (!settingsResponse.Success || settingsResponse.Data is null)
        {
            SetResultFromFailedResponse(settingsResponse);
            PersistResultToTempData();
            return RedirectToCurrentPagePreservingRouteAndQuery();
        }

        var current = settingsResponse.Data;
        var rebuilt = BuildInput(current.SupportedCultures, current.Admin, current.Web);
        var adminSupported = NormalizeCultures(rebuilt.SupportedCultures.Where(x => AvailableAdminResourceCulturesSet.Contains(x)));
        var adminSupportedKeys = adminSupported
            .Select(x => x.ToLowerInvariant())
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        NormalizeScope(postedAdmin, adminSupportedKeys, adminSupported.FirstOrDefault() ?? FallbackCulture);

        var request = new UpdateLocalizationSettingsRequest
        {
            Admin = new LocalizationScopeUpdateRequest
            {
                DefaultCulture = postedAdmin.DefaultCulture,
                EnabledCultures = postedAdmin.EnabledCultures,
                UseLanguagePrefixWhenMultiple = false,
                RowVersion = postedAdmin.RowVersion
            },
            Web = new LocalizationScopeUpdateRequest
            {
                DefaultCulture = rebuilt.Web.DefaultCulture,
                EnabledCultures = rebuilt.Web.EnabledCultures,
                UseLanguagePrefixWhenMultiple = rebuilt.Web.UseLanguagePrefixWhenMultiple,
                RowVersion = rebuilt.Web.RowVersion
            }
        };

        var updateResponse = await _apiClient.PutAsync<UpdateLocalizationSettingsRequest, LocalizationSettingsUpdateResultDto>(
            "/admin/settings/localization",
            request,
            _authService.GetAccessToken(HttpContext),
            cancellationToken);

        if (!updateResponse.Success || updateResponse.Data is null)
        {
            rebuilt.Admin = postedAdmin;
            Input = rebuilt;
            SetResultFromFailedResponse(updateResponse);
            PersistResultToTempData();
            return RedirectToCurrentPagePreservingRouteAndQuery();
        }

        Input = MapFromResponse(updateResponse.Data);
        SetResultSuccess(updateResponse.Message, reloadAfterClose: true, restartRequired: updateResponse.Data.RestartRequired);
        PersistResultToTempData();
        return RedirectToCurrentPagePreservingRouteAndQuery();
    }

    public async Task<IActionResult> OnPostSaveWebAsync(CancellationToken cancellationToken)
    {
        var authResult = EnsureAuthenticated();
        if (authResult is not null)
        {
            return authResult;
        }

        var postedWeb = CloneScope(Input.Web);
        var settingsResponse = await _apiClient.GetAsync<LocalizationSettingsDto>(
            "/admin/settings/localization",
            _authService.GetAccessToken(HttpContext),
            cancellationToken);

        if (!settingsResponse.Success || settingsResponse.Data is null)
        {
            SetResultFromFailedResponse(settingsResponse);
            PersistResultToTempData();
            return RedirectToCurrentPagePreservingRouteAndQuery();
        }

        var current = settingsResponse.Data;
        var rebuilt = BuildInput(current.SupportedCultures, current.Admin, current.Web);
        var webSupportedKeys = rebuilt.SupportedCultures
            .Select(x => x.ToLowerInvariant())
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        NormalizeScope(postedWeb, webSupportedKeys, rebuilt.SupportedCultures.FirstOrDefault() ?? FallbackCulture);

        var request = new UpdateLocalizationSettingsRequest
        {
            Admin = new LocalizationScopeUpdateRequest
            {
                DefaultCulture = rebuilt.Admin.DefaultCulture,
                EnabledCultures = rebuilt.Admin.EnabledCultures,
                UseLanguagePrefixWhenMultiple = false,
                RowVersion = rebuilt.Admin.RowVersion
            },
            Web = new LocalizationScopeUpdateRequest
            {
                DefaultCulture = postedWeb.DefaultCulture,
                EnabledCultures = postedWeb.EnabledCultures,
                UseLanguagePrefixWhenMultiple = postedWeb.UseLanguagePrefixWhenMultiple,
                RowVersion = postedWeb.RowVersion
            }
        };

        var updateResponse = await _apiClient.PutAsync<UpdateLocalizationSettingsRequest, LocalizationSettingsUpdateResultDto>(
            "/admin/settings/localization",
            request,
            _authService.GetAccessToken(HttpContext),
            cancellationToken);

        if (!updateResponse.Success || updateResponse.Data is null)
        {
            rebuilt.Web = postedWeb;
            Input = rebuilt;
            SetResultFromFailedResponse(updateResponse);
            PersistResultToTempData();
            return RedirectToCurrentPagePreservingRouteAndQuery();
        }

        Input = MapFromResponse(updateResponse.Data);
        SetResultSuccess(updateResponse.Message, reloadAfterClose: updateResponse.Data.RestartRequired, restartRequired: updateResponse.Data.RestartRequired);
        PersistResultToTempData();
        return RedirectToCurrentPagePreservingRouteAndQuery();
    }

    private IActionResult? EnsureAuthenticated()
    {
        if (!_authService.IsAuthenticated(HttpContext))
        {
            return RedirectToPage("/Login");
        }

        if (!_authService.HasPermission(HttpContext, PermissionCodes.SettingsUpdate))
        {
            return RedirectToPage("/Forbidden");
        }

        return null;
    }

    private async Task LoadSettingsAsync(CancellationToken cancellationToken)
    {
        var response = await _apiClient.GetAsync<LocalizationSettingsDto>(
            "/admin/settings/localization",
            _authService.GetAccessToken(HttpContext),
            cancellationToken);

        if (!response.Success || response.Data is null)
        {
            PageErrorMessage = response.Message;
            Input = new LocalizationInput();
            return;
        }

        Input = MapFromResponse(response.Data);
    }

    private LocalizationInput MapFromResponse(LocalizationSettingsDto data)
    {
        return BuildInput(data.SupportedCultures, data.Admin, data.Web);
    }

    private LocalizationInput MapFromResponse(LocalizationSettingsUpdateResultDto data)
    {
        return BuildInput(data.SupportedCultures, data.Admin, data.Web);
    }

    private LocalizationInput BuildInput(
        IReadOnlyCollection<string> supportedCultures,
        LocalizationScopeSettingsDto admin,
        LocalizationScopeSettingsDto web)
    {
        var normalizedSupported = NormalizeCultures(supportedCultures);
        if (!normalizedSupported.Any())
        {
            normalizedSupported = [FallbackCulture];
        }

        var adminAvailableSet = AvailableAdminResourceCulturesSet;
        var adminEnabled = NormalizeCultures(admin.EnabledCultures)
            .Where(x => adminAvailableSet.Contains(x))
            .ToList();

        if (!adminEnabled.Any())
        {
            adminEnabled = [adminAvailableSet.FirstOrDefault() ?? FallbackCulture];
        }

        var adminDefault = adminEnabled.Contains(admin.DefaultCulture, StringComparer.OrdinalIgnoreCase)
            ? adminEnabled.First(x => x.Equals(admin.DefaultCulture, StringComparison.OrdinalIgnoreCase))
            : adminEnabled[0];

        var webEnabled = NormalizeCultures(web.EnabledCultures)
            .Where(x => normalizedSupported.Contains(x, StringComparer.OrdinalIgnoreCase))
            .ToList();

        if (!webEnabled.Any())
        {
            webEnabled = [normalizedSupported.FirstOrDefault() ?? FallbackCulture];
        }

        var webDefault = webEnabled.Contains(web.DefaultCulture, StringComparer.OrdinalIgnoreCase)
            ? webEnabled.First(x => x.Equals(web.DefaultCulture, StringComparison.OrdinalIgnoreCase))
            : webEnabled[0];

        return new LocalizationInput
        {
            SupportedCultures = normalizedSupported,
            Admin = new ScopeInput
            {
                DefaultCulture = adminDefault,
                EnabledCultures = adminEnabled,
                UseLanguagePrefixWhenMultiple = false,
                RowVersion = admin.RowVersion
            },
            Web = new ScopeInput
            {
                DefaultCulture = webDefault,
                EnabledCultures = webEnabled,
                UseLanguagePrefixWhenMultiple = web.UseLanguagePrefixWhenMultiple,
                RowVersion = web.RowVersion
            }
        };
    }

    public string GetCultureFlagPath(string culture)
    {
        return CultureFlagResolver.GetFlagPath(culture);
    }

    public string GetCultureLabel(string culture)
    {
        if (string.IsNullOrWhiteSpace(culture))
        {
            return culture;
        }

        try
        {
            var info = CultureInfo.GetCultureInfo(culture);
            var nativeName = CultureInfo.CurrentUICulture.TextInfo.ToTitleCase(info.NativeName);
            return $"{nativeName} ({info.Name})";
        }
        catch (CultureNotFoundException)
        {
            return culture;
        }
    }

    private static ScopeInput CloneScope(ScopeInput source)
    {
        return new ScopeInput
        {
            DefaultCulture = source.DefaultCulture,
            EnabledCultures = NormalizeCultures(source.EnabledCultures),
            UseLanguagePrefixWhenMultiple = source.UseLanguagePrefixWhenMultiple,
            RowVersion = source.RowVersion
        };
    }

    private static IReadOnlyCollection<string> BuildDefaultCultureOptions(
        IEnumerable<string> enabledCultures,
        IReadOnlyCollection<string> allowedCultures)
    {
        return NormalizeCultures(enabledCultures)
            .Where(enabled => allowedCultures.Contains(enabled, StringComparer.OrdinalIgnoreCase))
            .ToArray();
    }

    private static void NormalizeScope(
        ScopeInput scopeInput,
        HashSet<string> supportedCultureKeys,
        string fallbackCulture)
    {
        scopeInput.EnabledCultures = NormalizeCultures(scopeInput.EnabledCultures)
            .Where(enabled => supportedCultureKeys.Contains(enabled.ToLowerInvariant()))
            .ToList();

        if (!scopeInput.EnabledCultures.Any())
        {
            scopeInput.EnabledCultures = [fallbackCulture];
        }

        if (!scopeInput.EnabledCultures.Contains(scopeInput.DefaultCulture, StringComparer.OrdinalIgnoreCase))
        {
            scopeInput.DefaultCulture = scopeInput.EnabledCultures.First();
        }
        else
        {
            scopeInput.DefaultCulture = scopeInput.EnabledCultures
                .First(x => x.Equals(scopeInput.DefaultCulture, StringComparison.OrdinalIgnoreCase));
        }
    }

    private void SetResultSuccess(string message, bool reloadAfterClose, bool restartRequired)
    {
        ResultType = restartRequired ? "warning" : "success";
        ResultMessage = string.IsNullOrWhiteSpace(message)
            ? _localizer["Common.Save"].Value
            : message;
        ReloadAfterModalClose = reloadAfterClose;
        RestartRequired = restartRequired;

        if (restartRequired)
        {
            ResultDetails = [_localizer["Settings.Localization.RestartRequired"].Value];
        }
        else
        {
            ResultDetails = Array.Empty<string>();
        }
    }

    private void SetResultFromFailedResponse<T>(ApiEnvelope<T> response)
    {
        ResultType = "error";
        ResultMessage = string.IsNullOrWhiteSpace(response.Message)
            ? _localizer["Common.OperationFailed"].Value
            : response.Message;

        var normalizedMainMessage = NormalizeErrorMessage(ResultMessage);
        var details = (response.Errors ?? Array.Empty<ApiEnvelopeError>())
            .Select(x => NormalizeErrorMessage(x.Message))
            .Where(x => !string.IsNullOrWhiteSpace(x))
            .Where(x => !x.Equals(normalizedMainMessage, StringComparison.OrdinalIgnoreCase))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToArray();

        ResultDetails = details;
        ReloadAfterModalClose = false;
        RestartRequired = false;
    }

    private static string NormalizeErrorMessage(string? message)
    {
        var value = (message ?? string.Empty).Trim();
        if (string.IsNullOrWhiteSpace(value))
        {
            return string.Empty;
        }

        var separatorIndex = value.IndexOf(':');
        if (separatorIndex <= 0 || separatorIndex >= value.Length - 1)
        {
            return value;
        }

        var prefix = value[..separatorIndex].Trim();
        if (prefix.Length > 0 && prefix.All(char.IsLetter))
        {
            return value[(separatorIndex + 1)..].Trim();
        }

        return value;
    }

    private static List<string> NormalizeCultures(IEnumerable<string> cultures)
    {
        return cultures
            .Where(x => !string.IsNullOrWhiteSpace(x))
            .Select(x => x.Trim())
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();
    }

    private void PersistResultToTempData()
    {
        TempData[TempResultTypeKey] = ResultType;
        TempData[TempResultMessageKey] = ResultMessage ?? string.Empty;
        TempData[TempResultDetailsKey] = JsonSerializer.Serialize(ResultDetails);
        TempData[TempReloadAfterModalCloseKey] = ReloadAfterModalClose;
        TempData[TempRestartRequiredKey] = RestartRequired;
    }

    private void RestoreResultFromTempData()
    {
        ResultType = TempData[TempResultTypeKey] as string ?? ResultType;
        ResultMessage = TempData[TempResultMessageKey] as string;
        ReloadAfterModalClose = ParseTempDataBool(TempData[TempReloadAfterModalCloseKey]);
        RestartRequired = ParseTempDataBool(TempData[TempRestartRequiredKey]);

        var detailsRaw = TempData[TempResultDetailsKey] as string;
        if (string.IsNullOrWhiteSpace(detailsRaw))
        {
            ResultDetails = Array.Empty<string>();
            return;
        }

        try
        {
            ResultDetails = JsonSerializer.Deserialize<string[]>(detailsRaw) ?? Array.Empty<string>();
        }
        catch (JsonException)
        {
            ResultDetails = Array.Empty<string>();
        }
    }

    private static bool ParseTempDataBool(object? value)
    {
        return value switch
        {
            bool boolValue => boolValue,
            string textValue when bool.TryParse(textValue, out var parsed) => parsed,
            _ => false
        };
    }

    public sealed class LocalizationInput
    {
        public List<string> SupportedCultures { get; set; } = [];

        public ScopeInput Admin { get; set; } = new()
        {
            DefaultCulture = FallbackCulture,
            EnabledCultures = [FallbackCulture],
            UseLanguagePrefixWhenMultiple = false
        };

        public ScopeInput Web { get; set; } = new()
        {
            DefaultCulture = FallbackCulture,
            EnabledCultures = [FallbackCulture],
            UseLanguagePrefixWhenMultiple = true
        };
    }

    public sealed class ScopeInput
    {
        public string DefaultCulture { get; set; } = FallbackCulture;
        public List<string> EnabledCultures { get; set; } = [FallbackCulture];
        public bool UseLanguagePrefixWhenMultiple { get; set; } = true;
        public string RowVersion { get; set; } = string.Empty;
    }
}
