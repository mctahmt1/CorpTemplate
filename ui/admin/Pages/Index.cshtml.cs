using Admin.Api;
using Admin.Security;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Admin.Pages;

public sealed class IndexModel : PageModel
{
    private readonly IAdminApiClient _apiClient;
    private readonly IAdminAuthService _authService;

    public IndexModel(IAdminApiClient apiClient, IAdminAuthService authService)
    {
        _apiClient = apiClient;
        _authService = authService;
    }

    public DashboardSummaryDto Summary { get; private set; } = new();
    public string? ErrorMessage { get; private set; }

    public async Task<IActionResult> OnGetAsync(CancellationToken cancellationToken)
    {
        if (!_authService.IsAuthenticated(HttpContext))
        {
            return RedirectToPage("/Login");
        }

        if (!_authService.HasPermission(HttpContext, PermissionCodes.UsersRead))
        {
            return RedirectToPage("/Forbidden");
        }

        var response = await _apiClient.GetAsync<DashboardSummaryDto>(
            "/admin/dashboard/summary",
            _authService.GetAccessToken(HttpContext),
            cancellationToken);

        if (!response.Success || response.Data is null)
        {
            ErrorMessage = response.Message;
            Summary = new DashboardSummaryDto();
            return Page();
        }

        Summary = response.Data;
        return Page();
    }
}

