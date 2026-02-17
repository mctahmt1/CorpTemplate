using Admin.Api;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Admin.Pages;

public sealed class ForgotPasswordModel : PageModel
{
    private readonly IAdminApiClient _apiClient;

    public ForgotPasswordModel(IAdminApiClient apiClient)
    {
        _apiClient = apiClient;
    }

    [BindProperty]
    public ForgotPasswordInput Input { get; set; } = new();

    public string? InfoMessage { get; private set; }

    public void OnGet()
    {
    }

    public async Task<IActionResult> OnPostAsync(CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        var response = await _apiClient.PostAsync<ForgotPasswordRequest, object?>(
            "/auth/forgot-password",
            new ForgotPasswordRequest(Input.Email),
            accessToken: null,
            cancellationToken);

        if (!response.Success)
        {
            ModelState.AddModelError(string.Empty, response.Message);
            if (response.Errors is not null)
            {
                foreach (var error in response.Errors)
                {
                    ModelState.AddModelError(string.Empty, error.Message);
                }
            }

            return Page();
        }

        InfoMessage = response.Message;
        ModelState.Clear();
        Input = new ForgotPasswordInput();
        return Page();
    }

    public sealed class ForgotPasswordInput
    {
        [Required(ErrorMessage = "E-posta alani zorunludur.")]
        [EmailAddress(ErrorMessage = "Gecerli bir e-posta giriniz.")]
        [Display(Name = "E-posta")]
        public string Email { get; set; } = string.Empty;
    }

    private sealed record ForgotPasswordRequest(string Email);
}
