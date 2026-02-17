using Admin.Api;
using Admin.Security;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Admin.Pages;

public sealed class RegisterModel : PageModel
{
    private readonly IAdminApiClient _apiClient;
    private readonly IAdminAuthService _authService;

    public RegisterModel(IAdminApiClient apiClient, IAdminAuthService authService)
    {
        _apiClient = apiClient;
        _authService = authService;
    }

    [BindProperty]
    public RegisterInput Input { get; set; } = new();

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
        if (!ModelState.IsValid)
        {
            return Page();
        }

        var response = await _apiClient.PostAsync<RegisterRequest, AuthTokensDto>(
            "/auth/register",
            new RegisterRequest(Input.Email, Input.Password),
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

    public sealed class RegisterInput
    {
        [Required(ErrorMessage = "E-posta alani zorunludur.")]
        [EmailAddress(ErrorMessage = "Gecerli bir e-posta giriniz.")]
        [Display(Name = "E-posta")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Sifre alani zorunludur.")]
        [StringLength(128, MinimumLength = 8, ErrorMessage = "Sifre en az 8 karakter olmalidir.")]
        [Display(Name = "Sifre")]
        public string Password { get; set; } = string.Empty;

        [Required(ErrorMessage = "Sifre tekrar alani zorunludur.")]
        [Compare(nameof(Password), ErrorMessage = "Sifre tekrari eslesmiyor.")]
        [Display(Name = "Sifre Tekrar")]
        public string ConfirmPassword { get; set; } = string.Empty;
    }

    private sealed record RegisterRequest(string Email, string Password);

    private void AddApiErrorsToModelState<TResponse>(ApiEnvelope<TResponse> response)
    {
        var hasMappedError = false;

        if (response.Errors is not null)
        {
            foreach (var error in response.Errors)
            {
                var key = error.Code?.Trim() switch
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
