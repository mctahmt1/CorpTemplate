using Admin.Api;
using Admin.Security;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Admin.Pages.Settings;

public sealed class LocalizationModel : PageModel
{
    private static readonly string[] SupportedCultureValues = ["tr-TR", "en-US"];

    private readonly IAdminApiClient _apiClient;
    private readonly IAdminAuthService _authService;

    public LocalizationModel(IAdminApiClient apiClient, IAdminAuthService authService)
    {
        _apiClient = apiClient;
        _authService = authService;
    }

    [BindProperty]
    public LocalizationInput Input { get; set; } = new();

    public IReadOnlyCollection<string> SupportedCultures => SupportedCultureValues;
    public string? ErrorMessage { get; private set; }
    public IReadOnlyCollection<ApiEnvelopeError> Errors { get; private set; } = Array.Empty<ApiEnvelopeError>();
    public string? SuccessMessage { get; private set; }
    public bool ShowRestartRequired { get; private set; }

    public async Task<IActionResult> OnGetAsync(CancellationToken cancellationToken)
    {
        var authResult = EnsureAuthenticated();
        if (authResult is not null)
        {
            return authResult;
        }

        await LoadSettingsAsync(cancellationToken);
        return Page();
    }

    public async Task<IActionResult> OnPostAsync(CancellationToken cancellationToken)
    {
        var authResult = EnsureAuthenticated();
        if (authResult is not null)
        {
            return authResult;
        }

        var request = new UpdateLocalizationSettingsRequest(
            Input.DefaultCulture,
            Input.EnabledCultures,
            Input.UseLanguagePrefixWhenMultiple,
            Input.RowVersion);

        var response = await _apiClient.PutAsync<UpdateLocalizationSettingsRequest, LocalizationSettingsUpdateResultDto>(
            "/admin/settings/localization",
            request,
            _authService.GetAccessToken(HttpContext),
            cancellationToken);

        if (!response.Success || response.Data is null)
        {
            ErrorMessage = response.Message;
            Errors = response.Errors ?? Array.Empty<ApiEnvelopeError>();
            return Page();
        }

        SuccessMessage = response.Message;
        ShowRestartRequired = response.Data.RestartRequired;

        Input = new LocalizationInput
        {
            DefaultCulture = response.Data.DefaultCulture,
            EnabledCultures = response.Data.EnabledCultures.ToList(),
            UseLanguagePrefixWhenMultiple = response.Data.UseLanguagePrefixWhenMultiple,
            RowVersion = response.Data.RowVersion
        };

        return Page();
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
            ErrorMessage = response.Message;
            Errors = response.Errors ?? Array.Empty<ApiEnvelopeError>();
            return;
        }

        Input = new LocalizationInput
        {
            DefaultCulture = response.Data.DefaultCulture,
            EnabledCultures = response.Data.EnabledCultures.ToList(),
            UseLanguagePrefixWhenMultiple = response.Data.UseLanguagePrefixWhenMultiple,
            RowVersion = response.Data.RowVersion
        };
    }

    public sealed class LocalizationInput
    {
        public string DefaultCulture { get; set; } = "tr-TR";
        public List<string> EnabledCultures { get; set; } = ["tr-TR"];
        public bool UseLanguagePrefixWhenMultiple { get; set; }
        public string RowVersion { get; set; } = string.Empty;
    }

    private sealed record UpdateLocalizationSettingsRequest(
        string DefaultCulture,
        IReadOnlyCollection<string> EnabledCultures,
        bool UseLanguagePrefixWhenMultiple,
        string RowVersion);
}
