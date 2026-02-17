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
    public Guid Id { get; set; }
    public string DefaultCulture { get; set; } = string.Empty;
    public IReadOnlyCollection<string> EnabledCultures { get; set; } = Array.Empty<string>();
    public bool UseLanguagePrefixWhenMultiple { get; set; }
    public string RowVersion { get; set; } = string.Empty;
}

public sealed class LocalizationSettingsUpdateResultDto
{
    public Guid Id { get; set; }
    public string DefaultCulture { get; set; } = string.Empty;
    public IReadOnlyCollection<string> EnabledCultures { get; set; } = Array.Empty<string>();
    public bool UseLanguagePrefixWhenMultiple { get; set; }
    public string RowVersion { get; set; } = string.Empty;
    public bool RestartRequired { get; set; }
}
