using Admin.Api;
using Admin.Contracts.Users;
using Admin.Localization;
using Admin.Security;
using Admin.ViewModels.Users;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.Extensions.Localization;

namespace Admin.Pages.Users;

public sealed class IndexModel : PageModel
{
    private readonly IAdminApiClient _apiClient;
    private readonly IAdminAuthService _authService;
    private readonly IStringLocalizer<SharedResource> _localizer;

    public IndexModel(IAdminApiClient apiClient, IAdminAuthService authService, IStringLocalizer<SharedResource> localizer)
    {
        _apiClient = apiClient;
        _authService = authService;
        _localizer = localizer;
    }

    [BindProperty]
    public CreateUserVm CreateInput { get; set; } = new();

    public IReadOnlyCollection<UserListItemDto> Users { get; private set; } = Array.Empty<UserListItemDto>();
    public IReadOnlyCollection<string> AvailableRoles { get; } = ["User", "Admin"];
    public IReadOnlyCollection<int> PageSizeOptions { get; } = [8, 10, 20, 50];
    public string? ErrorMessage { get; private set; }
    public IReadOnlyCollection<ApiEnvelopeError> Errors { get; private set; } = Array.Empty<ApiEnvelopeError>();
    public string? SuccessMessage => TempData["SuccessMessage"] as string;
    public bool CanCreate => _authService.HasPermission(HttpContext, PermissionCodes.UsersCreate);
    public bool CanUpdate => _authService.HasPermission(HttpContext, PermissionCodes.UsersUpdate);
    public bool CanDelete => _authService.HasPermission(HttpContext, PermissionCodes.UsersDelete);

    public int Page { get; private set; } = 1;
    public int PageSize { get; private set; } = 8;
    public int TotalCount { get; private set; }
    public string? Search { get; private set; }
    public string? Sort { get; private set; }

    public int TotalPages => Math.Max(1, (int)Math.Ceiling((double)TotalCount / Math.Max(1, PageSize)));
    public int StartEntry => TotalCount == 0 ? 0 : ((Page - 1) * PageSize) + 1;
    public int EndEntry => TotalCount == 0 ? 0 : Math.Min(Page * PageSize, TotalCount);

    public async Task<IActionResult> OnGetAsync(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 8,
        [FromQuery] string? sort = null,
        [FromQuery] string? search = null,
        CancellationToken cancellationToken = default)
    {
        var authResult = EnsureAuthenticated(PermissionCodes.UsersRead);
        if (authResult is not null)
        {
            return authResult;
        }

        await LoadUsersAsync(page, pageSize, sort, search, cancellationToken);
        return Page();
    }

    public async Task<IActionResult> OnPostCreateAjaxAsync([FromBody] CreateUserVm input, CancellationToken cancellationToken)
    {
        if (!_authService.IsAuthenticated(HttpContext))
        {
            return UnauthorizedJson();
        }

        if (!_authService.HasPermission(HttpContext, PermissionCodes.UsersCreate))
        {
            return ForbiddenJson();
        }

        var request = new CreateUserRequest
        {
            DisplayName = input.DisplayName,
            Email = input.Email,
            Password = input.Password,
            Role = input.Role
        };

        var response = await _apiClient.PostAsync<CreateUserRequest, CreateUserResponse>(
            "/admin/users",
            request,
            _authService.GetAccessToken(HttpContext),
            cancellationToken);

        if (!response.Success)
        {
            return new JsonResult(new
            {
                success = false,
                message = response.Message,
                errors = (response.Errors ?? Array.Empty<ApiEnvelopeError>()).Select(x => new
                {
                    code = x.Code,
                    message = x.Message,
                    field = x.Field
                })
            })
            {
                StatusCode = StatusCodes.Status400BadRequest
            };
        }

        return new JsonResult(new
        {
            success = true,
            message = response.Message
        });
    }

    public async Task<IActionResult> OnGetUserAjaxAsync([FromQuery] Guid id, CancellationToken cancellationToken)
    {
        if (!_authService.IsAuthenticated(HttpContext))
        {
            return UnauthorizedJson();
        }

        if (!_authService.HasPermission(HttpContext, PermissionCodes.UsersRead))
        {
            return ForbiddenJson();
        }

        var response = await _apiClient.GetAsync<AdminUserDetailDto>(
            $"/admin/users/{id}",
            _authService.GetAccessToken(HttpContext),
            cancellationToken);

        if (!response.Success || response.Data is null)
        {
            return new JsonResult(new
            {
                success = false,
                message = response.Message,
                errors = (response.Errors ?? Array.Empty<ApiEnvelopeError>()).Select(x => new
                {
                    code = x.Code,
                    message = x.Message,
                    field = x.Field
                })
            })
            {
                StatusCode = StatusCodes.Status400BadRequest
            };
        }

        return new JsonResult(new
        {
            success = true,
            data = new
            {
                id = response.Data.Id,
                displayName = response.Data.DisplayName,
                email = response.Data.Email,
                role = response.Data.Roles.FirstOrDefault() ?? "User",
                isActive = response.Data.IsActive
            }
        });
    }

    public async Task<IActionResult> OnPostUpdateAjaxAsync([FromBody] UpdateUserVm input, CancellationToken cancellationToken)
    {
        if (!_authService.IsAuthenticated(HttpContext))
        {
            return UnauthorizedJson();
        }

        if (!_authService.HasPermission(HttpContext, PermissionCodes.UsersUpdate))
        {
            return ForbiddenJson();
        }

        var request = new UpdateAdminUserRequest
        {
            Id = input.Id,
            DisplayName = input.DisplayName,
            Email = input.Email,
            IsActive = input.IsActive,
            Role = input.Role,
            Password = string.IsNullOrWhiteSpace(input.Password) ? null : input.Password
        };

        var response = await _apiClient.PutAsync<UpdateAdminUserRequest, AdminUserDetailDto>(
            $"/admin/users/{input.Id}",
            request,
            _authService.GetAccessToken(HttpContext),
            cancellationToken);

        if (!response.Success)
        {
            return new JsonResult(new
            {
                success = false,
                message = response.Message,
                errors = (response.Errors ?? Array.Empty<ApiEnvelopeError>()).Select(x => new
                {
                    code = x.Code,
                    message = x.Message,
                    field = x.Field
                })
            })
            {
                StatusCode = StatusCodes.Status400BadRequest
            };
        }

        return new JsonResult(new
        {
            success = true,
            message = response.Message
        });
    }

    public async Task<IActionResult> OnPostDeleteAjaxAsync([FromBody] DeleteUserVm input, CancellationToken cancellationToken)
    {
        if (!_authService.IsAuthenticated(HttpContext))
        {
            return UnauthorizedJson();
        }

        if (!_authService.HasPermission(HttpContext, PermissionCodes.UsersDelete))
        {
            return ForbiddenJson();
        }

        var response = await _apiClient.DeleteAsync<object?>(
            $"/admin/users/{input.Id}",
            _authService.GetAccessToken(HttpContext),
            cancellationToken);

        if (!response.Success)
        {
            if (IsNotFoundResponse(response.Errors))
            {
                return new JsonResult(new
                {
                    success = true,
                    message = _localizer["Users.Message.AlreadyDeleted"].Value
                });
            }

            return new JsonResult(new
            {
                success = false,
                message = response.Message,
                errors = (response.Errors ?? Array.Empty<ApiEnvelopeError>()).Select(x => new
                {
                    code = x.Code,
                    message = x.Message,
                    field = x.Field
                })
            })
            {
                StatusCode = StatusCodes.Status400BadRequest
            };
        }

        return new JsonResult(new
        {
            success = true,
            message = response.Message
        });
    }

    public async Task<IActionResult> OnPostDeleteSelectedAjaxAsync([FromBody] DeleteSelectedUsersVm input, CancellationToken cancellationToken)
    {
        if (!_authService.IsAuthenticated(HttpContext))
        {
            return UnauthorizedJson();
        }

        if (!_authService.HasPermission(HttpContext, PermissionCodes.UsersDelete))
        {
            return ForbiddenJson();
        }

        var ids = (input.Ids ?? Array.Empty<Guid>())
            .Where(x => x != Guid.Empty)
            .Distinct()
            .ToArray();

        if (ids.Length == 0)
        {
            return new JsonResult(new
            {
                success = false,
                message = _localizer["Users.Message.NoSelection"].Value,
                errors = Array.Empty<object>()
            })
            {
                StatusCode = StatusCodes.Status400BadRequest
            };
        }

        var errors = new List<object>();
        var deletedCount = 0;
        var alreadyDeletedCount = 0;

        foreach (var id in ids)
        {
            var response = await _apiClient.DeleteAsync<object?>(
                $"/admin/users/{id}",
                _authService.GetAccessToken(HttpContext),
                cancellationToken);

            if (response.Success)
            {
                deletedCount++;
                continue;
            }

            var responseErrors = response.Errors ?? Array.Empty<ApiEnvelopeError>();
            if (IsNotFoundResponse(responseErrors))
            {
                alreadyDeletedCount++;
                continue;
            }

            if (!response.Success)
            {
                var detailText = responseErrors.Count > 0
                    ? string.Join(" | ", responseErrors.Select(x => $"{x.Code}: {x.Message}"))
                    : response.Message;

                errors.Add(new
                {
                    code = $"DeleteFailed({id})",
                    message = detailText,
                    field = string.Empty
                });
            }
        }

        if (errors.Count > 0)
        {
            return new JsonResult(new
            {
                success = false,
                message = _localizer["Users.Message.BulkDeletePartialFailed"].Value,
                errors
            })
            {
                StatusCode = StatusCodes.Status400BadRequest
            };
        }

        string successMessage;
        if (deletedCount > 0 && alreadyDeletedCount > 0)
        {
            successMessage = _localizer["Users.Message.DeletedWithSkipped", deletedCount, alreadyDeletedCount].Value;
        }
        else if (deletedCount > 0)
        {
            successMessage = _localizer["Users.Message.DeletedCount", deletedCount].Value;
        }
        else
        {
            successMessage = _localizer["Users.Message.AlreadyDeletedMany", alreadyDeletedCount].Value;
        }

        return new JsonResult(new
        {
            success = true,
            message = successMessage
        });
    }

    public async Task<IActionResult> OnGetTableAsync(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 8,
        [FromQuery] string? sort = null,
        [FromQuery] string? search = null,
        CancellationToken cancellationToken = default)
    {
        var authResult = EnsureAuthenticated(PermissionCodes.UsersRead);
        if (authResult is not null)
        {
            return authResult;
        }

        await LoadUsersAsync(page, pageSize, sort, search, cancellationToken);
        return new PartialViewResult
        {
            ViewName = "_UsersTable",
            ViewData = new ViewDataDictionary<IndexModel>(ViewData, this)
        };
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

    private async Task LoadUsersAsync(int page, int pageSize, string? sort, string? search, CancellationToken cancellationToken)
    {
        Page = page < 1 ? 1 : page;
        PageSize = pageSize < 1 ? 8 : pageSize;
        Search = string.IsNullOrWhiteSpace(search) ? null : search.Trim();
        Sort = string.IsNullOrWhiteSpace(sort) ? null : sort.Trim();

        var sortQuery = string.IsNullOrWhiteSpace(Sort) ? string.Empty : $"&sort={Uri.EscapeDataString(Sort)}";
        var searchQuery = string.IsNullOrWhiteSpace(Search) ? string.Empty : $"&search={Uri.EscapeDataString(Search)}";

        var response = await _apiClient.GetAsync<PagedResult<UserListItemDto>>(
            $"/admin/users?page={Page}&pageSize={PageSize}{sortQuery}{searchQuery}",
            _authService.GetAccessToken(HttpContext),
            cancellationToken);

        if (!response.Success || response.Data is null)
        {
            ErrorMessage = response.Message;
            Errors = response.Errors ?? Array.Empty<ApiEnvelopeError>();
            Users = Array.Empty<UserListItemDto>();
            TotalCount = 0;
            return;
        }

        Users = response.Data.Items;
        TotalCount = response.Data.TotalCount;
        Page = response.Data.Page;
        PageSize = response.Data.PageSize;
    }

    private JsonResult UnauthorizedJson()
    {
        return new JsonResult(new
        {
            success = false,
            message = _localizer["Common.UnauthorizedOperation"].Value,
            errors = Array.Empty<object>()
        })
        {
            StatusCode = StatusCodes.Status401Unauthorized
        };
    }

    private JsonResult ForbiddenJson()
    {
        return new JsonResult(new
        {
            success = false,
            message = _localizer["Common.ForbiddenOperation"].Value,
            errors = Array.Empty<object>()
        })
        {
            StatusCode = StatusCodes.Status403Forbidden
        };
    }

    private static bool IsNotFoundResponse(IReadOnlyCollection<ApiEnvelopeError>? errors)
    {
        return (errors ?? Array.Empty<ApiEnvelopeError>())
            .Any(x => string.Equals(x.Code, "NotFound", StringComparison.OrdinalIgnoreCase));
    }
}
