using Admin.Api;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Admin.Pages;

public sealed class ResetPasswordModel : PageModel
{
    private readonly IAdminApiClient _apiClient;

    public ResetPasswordModel(IAdminApiClient apiClient)
    {
        _apiClient = apiClient;
    }

    [BindProperty]
    public ResetPasswordInput Input { get; set; } = new();

    public string? SuccessMessage { get; private set; }

    public void OnGet([FromQuery] string? email, [FromQuery] string? token)
    {
        if (!string.IsNullOrWhiteSpace(email))
        {
            Input.Email = email;
        }

        if (!string.IsNullOrWhiteSpace(token))
        {
            Input.Token = token;
        }
    }

    public async Task<IActionResult> OnPostAsync(CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        var response = await _apiClient.PostAsync<ResetPasswordRequest, object?>(
            "/auth/reset-password",
            new ResetPasswordRequest(Input.Email, Input.Token, Input.NewPassword, Input.ConfirmNewPassword),
            accessToken: null,
            cancellationToken);

        if (!response.Success)
        {
            if (response.Errors is not null)
            {
                foreach (var error in response.Errors)
                {
                    var key = error.Code?.Trim() switch
                    {
                        "Email" => "Input.Email",
                        "Token" => "Input.Token",
                        "NewPassword" => "Input.NewPassword",
                        "ConfirmNewPassword" => "Input.ConfirmNewPassword",
                        _ => string.Empty
                    };
                    ModelState.AddModelError(key, error.Message);
                }
            }
            else
            {
                ModelState.AddModelError(string.Empty, response.Message);
            }

            return Page();
        }

        SuccessMessage = response.Message;
        ModelState.Clear();
        Input = new ResetPasswordInput();
        return Page();
    }

    public sealed class ResetPasswordInput
    {
        [Required(ErrorMessage = "E-posta alani zorunludur.")]
        [EmailAddress(ErrorMessage = "Gecerli bir e-posta giriniz.")]
        [Display(Name = "E-posta")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Token alani zorunludur.")]
        [Display(Name = "Token")]
        public string Token { get; set; } = string.Empty;

        [Required(ErrorMessage = "Yeni sifre zorunludur.")]
        [StringLength(128, MinimumLength = 8, ErrorMessage = "Sifre en az 8 karakter olmalidir.")]
        [Display(Name = "Yeni Sifre")]
        public string NewPassword { get; set; } = string.Empty;

        [Required(ErrorMessage = "Sifre tekrar alani zorunludur.")]
        [Compare(nameof(NewPassword), ErrorMessage = "Sifre tekrari eslesmiyor.")]
        [Display(Name = "Yeni Sifre Tekrar")]
        public string ConfirmNewPassword { get; set; } = string.Empty;
    }

    private sealed record ResetPasswordRequest(
        string Email,
        string Token,
        string NewPassword,
        string ConfirmNewPassword);
}
