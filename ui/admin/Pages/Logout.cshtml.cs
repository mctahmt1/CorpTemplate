using Admin.Api;
using Admin.Contracts.Auth;
using Admin.Security;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Admin.Pages;

public sealed class LogoutModel : PageModel
{
    private readonly IAdminApiClient _apiClient;
    private readonly IAdminAuthService _authService;

    public LogoutModel(IAdminApiClient apiClient, IAdminAuthService authService)
    {
        _apiClient = apiClient;
        _authService = authService;
    }

    public async Task<IActionResult> OnGetAsync(CancellationToken cancellationToken)
    {
        var session = _authService.GetSession(HttpContext);
        if (session is not null && !string.IsNullOrWhiteSpace(session.AccessToken))
        {
            await _apiClient.PostAsync<LogoutRequest, object?>(
                "/auth/logout",
                new LogoutRequest
                {
                    RefreshToken = session.RefreshToken
                },
                session.AccessToken,
                cancellationToken);
        }

        _authService.SignOut(HttpContext);
        return RedirectToPage("/Login");
    }
}
