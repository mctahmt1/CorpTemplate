using Admin.Api;
using Admin.Contracts.Auth;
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
        var response = await _apiClient.PostAsync<ResetPasswordRequest, object?>(
            "/auth/reset-password",
            new ResetPasswordRequest
            {
                Email = Input.Email,
                Token = Input.Token,
                NewPassword = Input.NewPassword,
                ConfirmNewPassword = Input.ConfirmNewPassword
            },
            accessToken: null,
            cancellationToken);

        if (!response.Success)
        {
            if (response.Errors is not null)
            {
                foreach (var error in response.Errors)
                {
                    var field = (error.Field ?? error.Code ?? string.Empty).Trim();
                    var key = field switch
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
        public string Email { get; set; } = string.Empty;
        public string Token { get; set; } = string.Empty;
        public string NewPassword { get; set; } = string.Empty;
        public string ConfirmNewPassword { get; set; } = string.Empty;
    }
}
