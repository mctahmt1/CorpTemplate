using Admin.Api;
using Admin.Security;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Admin.Pages.Users;

public sealed class IndexModel : PageModel
{
    private readonly IAdminApiClient _apiClient;
    private readonly IAdminAuthService _authService;

    public IndexModel(IAdminApiClient apiClient, IAdminAuthService authService)
    {
        _apiClient = apiClient;
        _authService = authService;
    }

    [BindProperty]
    public CreateUserInput CreateInput { get; set; } = new();

    public IReadOnlyCollection<UserDto> Users { get; private set; } = Array.Empty<UserDto>();
    public string? ErrorMessage { get; private set; }
    public IReadOnlyCollection<ApiEnvelopeError> Errors { get; private set; } = Array.Empty<ApiEnvelopeError>();
    public string? SuccessMessage => TempData["SuccessMessage"] as string;
    public bool CanCreate => _authService.HasPermission(HttpContext, PermissionCodes.UsersCreate);
    public bool CanUpdate => _authService.HasPermission(HttpContext, PermissionCodes.UsersUpdate);
    public bool CanDelete => _authService.HasPermission(HttpContext, PermissionCodes.UsersDelete);

    public async Task<IActionResult> OnGetAsync([FromQuery] int page = 1, [FromQuery] int pageSize = 20, [FromQuery] string? sort = null, CancellationToken cancellationToken = default)
    {
        var authResult = EnsureAuthenticated(PermissionCodes.UsersRead);
        if (authResult is not null)
        {
            return authResult;
        }

        await LoadUsersAsync(page, pageSize, sort, cancellationToken);
        return Page();
    }

    public async Task<IActionResult> OnPostCreateAsync(CancellationToken cancellationToken)
    {
        var authResult = EnsureAuthenticated(PermissionCodes.UsersCreate);
        if (authResult is not null)
        {
            return authResult;
        }

        var response = await _apiClient.PostAsync<CreateUserInput, UserDto>(
            "/users",
            CreateInput,
            _authService.GetAccessToken(HttpContext),
            cancellationToken);

        if (!response.Success)
        {
            ErrorMessage = response.Message;
            Errors = response.Errors ?? Array.Empty<ApiEnvelopeError>();
            await LoadUsersAsync(1, 20, null, cancellationToken);
            return Page();
        }

        TempData["SuccessMessage"] = response.Message;
        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostDeleteAsync(Guid id, CancellationToken cancellationToken)
    {
        var authResult = EnsureAuthenticated(PermissionCodes.UsersDelete);
        if (authResult is not null)
        {
            return authResult;
        }

        var response = await _apiClient.DeleteAsync<object?>(
            $"/users/{id}",
            _authService.GetAccessToken(HttpContext),
            cancellationToken);

        if (!response.Success)
        {
            ErrorMessage = response.Message;
            Errors = response.Errors ?? Array.Empty<ApiEnvelopeError>();
            await LoadUsersAsync(1, 20, null, cancellationToken);
            return Page();
        }

        TempData["SuccessMessage"] = response.Message;
        return RedirectToPage();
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

    private async Task LoadUsersAsync(int page, int pageSize, string? sort, CancellationToken cancellationToken)
    {
        var sortQuery = string.IsNullOrWhiteSpace(sort) ? string.Empty : $"&sort={Uri.EscapeDataString(sort)}";
        var response = await _apiClient.GetAsync<PagedResult<UserDto>>(
            $"/users?page={page}&pageSize={pageSize}{sortQuery}",
            _authService.GetAccessToken(HttpContext),
            cancellationToken);

        if (!response.Success || response.Data is null)
        {
            ErrorMessage = response.Message;
            Errors = response.Errors ?? Array.Empty<ApiEnvelopeError>();
            Users = Array.Empty<UserDto>();
            return;
        }

        Users = response.Data.Items;
    }

    public sealed class CreateUserInput
    {
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string? Phone { get; set; }
    }
}
