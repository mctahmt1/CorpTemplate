using Admin.Api;
using Admin.Contracts.Users;
using Admin.Security;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Admin.Pages.Users;

public sealed class EditModel : PageModel
{
    private readonly IAdminApiClient _apiClient;
    private readonly IAdminAuthService _authService;

    public EditModel(IAdminApiClient apiClient, IAdminAuthService authService)
    {
        _apiClient = apiClient;
        _authService = authService;
    }

    [BindProperty]
    public UpdateAdminUserRequest Input { get; set; } = new();

    public string? ErrorMessage { get; private set; }
    public IReadOnlyCollection<ApiEnvelopeError> Errors { get; private set; } = Array.Empty<ApiEnvelopeError>();
    public string? SuccessMessage => TempData["SuccessMessage"] as string;
    public bool CanUpdate => _authService.HasPermission(HttpContext, PermissionCodes.UsersUpdate);
    public string RolesDisplay { get; private set; } = "-";

    public async Task<IActionResult> OnGetAsync([FromRoute] Guid id, CancellationToken cancellationToken)
    {
        var authResult = EnsureAuthenticated(PermissionCodes.UsersRead);
        if (authResult is not null)
        {
            return authResult;
        }

        var response = await _apiClient.GetAsync<AdminUserDetailDto>(
            $"/admin/users/{id}",
            _authService.GetAccessToken(HttpContext),
            cancellationToken);

        if (!response.Success || response.Data is null)
        {
            ErrorMessage = response.Message;
            Errors = response.Errors ?? Array.Empty<ApiEnvelopeError>();
            return Page();
        }

        Input = new UpdateAdminUserRequest
        {
            Id = response.Data.Id,
            Email = response.Data.Email,
            DisplayName = response.Data.DisplayName,
            IsActive = response.Data.IsActive
        };
        RolesDisplay = response.Data.Roles.Count == 0 ? "-" : string.Join(", ", response.Data.Roles);

        return Page();
    }

    public async Task<IActionResult> OnPostAsync(CancellationToken cancellationToken)
    {
        var authResult = EnsureAuthenticated(PermissionCodes.UsersUpdate);
        if (authResult is not null)
        {
            return authResult;
        }

        var response = await _apiClient.PutAsync<UpdateAdminUserRequest, AdminUserDetailDto>(
            $"/admin/users/{Input.Id}",
            Input,
            _authService.GetAccessToken(HttpContext),
            cancellationToken);

        if (!response.Success)
        {
            ErrorMessage = response.Message;
            Errors = response.Errors ?? Array.Empty<ApiEnvelopeError>();
            return Page();
        }

        TempData["SuccessMessage"] = response.Message;
        return RedirectToPage(new { id = Input.Id });
    }

    private IActionResult? EnsureAuthenticated(string permissionCode)
    {
        if (!_authService.IsAuthenticated(HttpContext))
        {
            return RedirectToPage("/Login");
        }

        if (!_authService.HasPermission(HttpContext, permissionCode))
        {
            return RedirectToPage("/Forbidden");
        }

        return null;
    }
}
