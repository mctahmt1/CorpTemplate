using Admin.Api;
using Admin.Contracts.Auth;
using Admin.Security;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Admin.Pages;

public sealed class LoginModel : PageModel
{
    private readonly IAdminApiClient _apiClient;
    private readonly IAdminAuthService _authService;

    public LoginModel(IAdminApiClient apiClient, IAdminAuthService authService)
    {
        _apiClient = apiClient;
        _authService = authService;
    }

    [BindProperty]
    public LoginInput Input { get; set; } = new();

    public string? FallbackErrorMessage { get; private set; }

    public IActionResult OnGet()
    {
        if (_authService.IsAuthenticated(HttpContext))
        {
            return RedirectToPage("/Index");
        }

        return Page();
    }

    public async Task<IActionResult> OnPostAsync(CancellationToken cancellationToken)
    {
        var response = await _apiClient.PostAsync<LoginRequest, AuthTokensDto>(
            "/auth/login",
            new LoginRequest
            {
                Email = Input.Email,
                Password = Input.Password
            },
            accessToken: null,
            cancellationToken);

        if (!response.Success || response.Data is null)
        {
            AddApiErrorsToModelState(response);
            return Page();
        }

        _authService.SignIn(
            HttpContext,
            response.Data.AccessToken,
            response.Data.RefreshToken,
            response.Data.AccessTokenExpiresAt,
            response.Data.RefreshTokenExpiresAt);

        return RedirectToPage("/Index");
    }

    public sealed class LoginInput
    {
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }

    private void AddApiErrorsToModelState<TResponse>(ApiEnvelope<TResponse> response)
    {
        var hasMappedError = false;

        if (response.Errors is not null)
        {
            foreach (var error in response.Errors)
            {
                var field = (error.Field ?? error.Code ?? string.Empty).Trim();
                var key = field switch
                {
                    "Email" => "Input.Email",
                    "Password" => "Input.Password",
                    _ => string.Empty
                };

                ModelState.AddModelError(key, error.Message);
                hasMappedError = true;
            }
        }

        if (!hasMappedError && !string.IsNullOrWhiteSpace(response.Message))
        {
            FallbackErrorMessage = response.Message;
        }
    }
}
