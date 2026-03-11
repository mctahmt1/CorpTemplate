using Admin.Api;
using Admin.Contracts.Profile;
using Admin.Localization;
using Admin.Security;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Localization;

namespace Admin.Pages.Profile;

public sealed class IndexModel : PageModel
{
    private readonly IAdminApiClient _apiClient;
    private readonly IAdminAuthService _authService;
    private readonly IStringLocalizer<SharedResource> _localizer;

    public IndexModel(IAdminApiClient apiClient, IAdminAuthService authService, IStringLocalizer<SharedResource> localizer)
    {
        _apiClient = apiClient;
        _authService = authService;
        _localizer = localizer;
    }

    public MyProfileDto Profile { get; private set; } = new();
    public string? ErrorMessage { get; private set; }
    public string RolesDisplay => Profile.Roles.Count == 0 ? "-" : string.Join(", ", Profile.Roles);

    [BindProperty]
    public UpdateNameInput NameInput { get; set; } = new();

    public async Task<IActionResult> OnGetAsync(CancellationToken cancellationToken)
    {
        var authResult = EnsureAuthenticated();
        if (authResult is not null)
        {
            return authResult;
        }

        await LoadProfileAsync(cancellationToken);
        return Page();
    }

    public async Task<IActionResult> OnPostUpdateNameAjaxAsync([FromBody] UpdateNameRequest request, CancellationToken cancellationToken)
    {
        if (!_authService.IsAuthenticated(HttpContext))
        {
            return UnauthorizedJson();
        }

        var response = await _apiClient.PutAsync<UpdateNameRequest, MyProfileDto>(
            "/profile/me",
            request,
            _authService.GetAccessToken(HttpContext),
            cancellationToken);

        if (!response.Success || response.Data is null)
        {
            return BuildFormErrorJson(response, ["DisplayName"]);
        }

        _authService.UpdateDisplayName(HttpContext, response.Data.DisplayName);
        return new JsonResult(new
        {
            success = true,
            message = response.Message,
            data = new
            {
                displayName = response.Data.DisplayName
            }
        });
    }

    public async Task<IActionResult> OnPostChangePasswordAjaxAsync([FromBody] ChangePasswordRequest request, CancellationToken cancellationToken)
    {
        if (!_authService.IsAuthenticated(HttpContext))
        {
            return UnauthorizedJson();
        }

        var response = await _apiClient.PutAsync<ChangePasswordRequest, object?>(
            "/profile/me/password",
            request,
            _authService.GetAccessToken(HttpContext),
            cancellationToken);

        if (!response.Success)
        {
            return BuildFormErrorJson(response, ["CurrentPassword", "NewPassword", "ConfirmNewPassword"]);
        }

        return new JsonResult(new
        {
            success = true,
            message = response.Message
        });
    }

    private IActionResult? EnsureAuthenticated()
    {
        if (!_authService.IsAuthenticated(HttpContext))
        {
            return RedirectToPage("/Login");
        }

        return null;
    }

    private async Task LoadProfileAsync(CancellationToken cancellationToken)
    {
        var response = await _apiClient.GetAsync<MyProfileDto>(
            "/profile/me",
            _authService.GetAccessToken(HttpContext),
            cancellationToken);

        if (!response.Success || response.Data is null)
        {
            ErrorMessage = response.Message;
            Profile = new MyProfileDto();
            return;
        }

        Profile = response.Data;
        NameInput.DisplayName = Profile.DisplayName;
    }

    private JsonResult BuildFormErrorJson<T>(ApiEnvelope<T> response, string[] allowedFields)
    {
        var allowed = new HashSet<string>(allowedFields, StringComparer.OrdinalIgnoreCase);
        var errors = (response.Errors ?? Array.Empty<ApiEnvelopeError>())
            .Select(x =>
            {
                var normalizedField = NormalizeFieldName(x.Field);
                return new
                {
                    code = x.Code,
                    message = x.Message,
                    field = normalizedField is not null && allowed.Contains(normalizedField) ? normalizedField : null
                };
            })
            .ToArray();

        return new JsonResult(new
        {
            success = false,
            message = response.Message,
            errors
        })
        {
            StatusCode = StatusCodes.Status400BadRequest
        };
    }

    private JsonResult UnauthorizedJson()
    {
        return new JsonResult(new
        {
            success = false,
            message = _localizer["Common.UnauthorizedOperation"].Value,
            errors = Array.Empty<object>()
        })
        {
            StatusCode = StatusCodes.Status401Unauthorized
        };
    }

    private static string? NormalizeFieldName(string? field)
    {
        if (string.IsNullOrWhiteSpace(field))
        {
            return null;
        }

        return field.Trim().Split('.').LastOrDefault();
    }
}
