using Admin.Api;
using Admin.Security;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Admin.Pages.Profile;

public sealed class IndexModel : PageModel
{
    private readonly IAdminApiClient _apiClient;
    private readonly IAdminAuthService _authService;

    public IndexModel(IAdminApiClient apiClient, IAdminAuthService authService)
    {
        _apiClient = apiClient;
        _authService = authService;
    }

    public MyProfileDto Profile { get; private set; } = new();
    public string? ErrorMessage { get; private set; }
    public string RolesDisplay => Profile.Roles.Count == 0 ? "-" : string.Join(", ", Profile.Roles);

    [BindProperty]
    public UpdateNameInput NameInput { get; set; } = new();

    [BindProperty]
    public ChangePasswordInput PasswordInput { get; set; } = new();

    public async Task<IActionResult> OnGetAsync(CancellationToken cancellationToken)
    {
        var authResult = EnsureAuthenticated();
        if (authResult is not null)
        {
            return authResult;
        }

        await LoadProfileAsync(cancellationToken);
        return Page();
    }

    public async Task<IActionResult> OnPostUpdateNameAsync(CancellationToken cancellationToken)
    {
        var authResult = EnsureAuthenticated();
        if (authResult is not null)
        {
            return authResult;
        }

        if (!TryValidateModel(NameInput, nameof(NameInput)))
        {
            await LoadProfileAsync(cancellationToken);
            return Page();
        }

        var response = await _apiClient.PutAsync<UpdateNameRequest, MyProfileDto>(
            "/profile/me",
            new UpdateNameRequest(NameInput.DisplayName),
            _authService.GetAccessToken(HttpContext),
            cancellationToken);

        if (!response.Success || response.Data is null)
        {
            MapEnvelopeErrors(response);
            await LoadProfileAsync(cancellationToken);
            return Page();
        }

        _authService.UpdateDisplayName(HttpContext, response.Data.DisplayName);
        TempData["SuccessMessage"] = response.Message;
        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostChangePasswordAsync(CancellationToken cancellationToken)
    {
        var authResult = EnsureAuthenticated();
        if (authResult is not null)
        {
            return authResult;
        }

        if (!TryValidateModel(PasswordInput, nameof(PasswordInput)))
        {
            await LoadProfileAsync(cancellationToken);
            return Page();
        }

        var response = await _apiClient.PutAsync<ChangePasswordRequest, object?>(
            "/profile/me/password",
            new ChangePasswordRequest(PasswordInput.CurrentPassword, PasswordInput.NewPassword, PasswordInput.ConfirmNewPassword),
            _authService.GetAccessToken(HttpContext),
            cancellationToken);

        if (!response.Success)
        {
            MapEnvelopeErrors(response);
            await LoadProfileAsync(cancellationToken);
            return Page();
        }

        TempData["SuccessMessage"] = response.Message;
        return RedirectToPage();
    }

    private IActionResult? EnsureAuthenticated()
    {
        if (!_authService.IsAuthenticated(HttpContext))
        {
            return RedirectToPage("/Login");
        }

        return null;
    }

    private async Task LoadProfileAsync(CancellationToken cancellationToken)
    {
        var response = await _apiClient.GetAsync<MyProfileDto>(
            "/profile/me",
            _authService.GetAccessToken(HttpContext),
            cancellationToken);

        if (!response.Success || response.Data is null)
        {
            ErrorMessage = response.Message;
            Profile = new MyProfileDto();
            return;
        }

        Profile = response.Data;
        NameInput.DisplayName = Profile.DisplayName;
    }

    private void MapEnvelopeErrors<T>(ApiEnvelope<T> response)
    {
        if (response.Errors is not null)
        {
            foreach (var error in response.Errors)
            {
                var key = error.Code?.Trim() switch
                {
                    "DisplayName" => "NameInput.DisplayName",
                    "CurrentPassword" => "PasswordInput.CurrentPassword",
                    "NewPassword" => "PasswordInput.NewPassword",
                    "ConfirmNewPassword" => "PasswordInput.ConfirmNewPassword",
                    _ => string.Empty
                };
                ModelState.AddModelError(key, error.Message);
            }
            return;
        }

        ModelState.AddModelError(string.Empty, response.Message);
    }

    public sealed class UpdateNameInput
    {
        [Required(ErrorMessage = "Ad alani zorunludur.")]
        [StringLength(120, ErrorMessage = "Ad en fazla 120 karakter olabilir.")]
        [Display(Name = "Ad / Display Name")]
        public string DisplayName { get; set; } = string.Empty;
    }

    public sealed class ChangePasswordInput
    {
        [Required(ErrorMessage = "Mevcut sifre zorunludur.")]
        [Display(Name = "Mevcut Sifre")]
        public string CurrentPassword { get; set; } = string.Empty;

        [Required(ErrorMessage = "Yeni sifre zorunludur.")]
        [StringLength(128, MinimumLength = 8, ErrorMessage = "Sifre en az 8 karakter olmalidir.")]
        [Display(Name = "Yeni Sifre")]
        public string NewPassword { get; set; } = string.Empty;

        [Required(ErrorMessage = "Sifre tekrar alani zorunludur.")]
        [Compare(nameof(NewPassword), ErrorMessage = "Sifre tekrari eslesmiyor.")]
        [Display(Name = "Yeni Sifre Tekrar")]
        public string ConfirmNewPassword { get; set; } = string.Empty;
    }

    private sealed record UpdateNameRequest(string DisplayName);
    private sealed record ChangePasswordRequest(string CurrentPassword, string NewPassword, string ConfirmNewPassword);
}
