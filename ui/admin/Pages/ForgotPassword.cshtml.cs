using Admin.Api;
using Admin.Contracts.Auth;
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
        var response = await _apiClient.PostAsync<ForgotPasswordRequest, object?>(
            "/auth/forgot-password",
            new ForgotPasswordRequest
            {
                Email = Input.Email
            },
            accessToken: null,
            cancellationToken);

        if (!response.Success)
        {
            var hasAnyError = false;
            if (response.Errors is not null)
            {
                foreach (var error in response.Errors)
                {
                    var field = (error.Field ?? error.Code ?? string.Empty).Trim();
                    var key = field == "Email" ? "Input.Email" : string.Empty;
                    ModelState.AddModelError(key, error.Message);
                    hasAnyError = true;
                }
            }

            if (!hasAnyError)
            {
                ModelState.AddModelError(string.Empty, response.Message);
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
        public string Email { get; set; } = string.Empty;
    }
}
