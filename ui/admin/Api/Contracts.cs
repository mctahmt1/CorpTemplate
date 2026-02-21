namespace Admin.Api;

public sealed class AuthTokensDto
{
    public string AccessToken { get; set; } = string.Empty;
    public string RefreshToken { get; set; } = string.Empty;
    public DateTimeOffset AccessTokenExpiresAt { get; set; }
    public DateTimeOffset RefreshTokenExpiresAt { get; set; }
}

public sealed class UserDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? Phone { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset UpdatedAt { get; set; }
}

public sealed class MyProfileDto
{
    public Guid Id { get; set; }
    public string Email { get; set; } = string.Empty;
    public string DisplayName { get; set; } = string.Empty;
    public bool IsActive { get; set; }
    public IReadOnlyCollection<string> Roles { get; set; } = Array.Empty<string>();
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset UpdatedAt { get; set; }
}

public sealed class PagedResult<T>
{
    public IReadOnlyCollection<T> Items { get; set; } = Array.Empty<T>();
    public int TotalCount { get; set; }
    public int Page { get; set; }
    public int PageSize { get; set; }
}

public sealed class LocalizationSettingsDto
{
    public IReadOnlyCollection<string> SupportedCultures { get; set; } = Array.Empty<string>();
    public LocalizationScopeSettingsDto Admin { get; set; } = new();
    public LocalizationScopeSettingsDto Web { get; set; } = new();
}

public sealed class LocalizationSettingsUpdateResultDto
{
    public IReadOnlyCollection<string> SupportedCultures { get; set; } = Array.Empty<string>();
    public LocalizationScopeSettingsDto Admin { get; set; } = new();
    public LocalizationScopeSettingsDto Web { get; set; } = new();
    public bool RestartRequired { get; set; }
}

public sealed class LocalizationScopeSettingsDto
{
    public Guid Id { get; set; }
    public string Scope { get; set; } = string.Empty;
    public string DefaultCulture { get; set; } = string.Empty;
    public IReadOnlyCollection<string> EnabledCultures { get; set; } = Array.Empty<string>();
    public bool UseLanguagePrefixWhenMultiple { get; set; }
    public string RowVersion { get; set; } = string.Empty;
}

public sealed class DashboardSummaryDto
{
    public int TotalUsers { get; set; }
    public int ActiveUsers { get; set; }
    public int ApiRequestsToday { get; set; }
    public int FailedRequestsToday { get; set; }
    public int WebRequestsToday { get; set; }
    public int WebUniqueVisitorsToday { get; set; }
    public IReadOnlyCollection<DashboardDailyPointDto> DailyPoints { get; set; } = Array.Empty<DashboardDailyPointDto>();
}

public sealed class DashboardDailyPointDto
{
    public DateTime DateUtc { get; set; }
    public int TotalRequests { get; set; }
    public int FailedRequests { get; set; }
    public int WebRequests { get; set; }
    public int WebUniqueVisitors { get; set; }
}
