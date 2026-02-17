using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Globalization;
using System.Text.Json;

namespace Admin.Security;

public sealed class AdminAuthService : IAdminAuthService
{
    private const string SessionKey = "AdminAuthSession";
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    public bool IsAuthenticated(HttpContext context)
    {
        var session = GetSession(context);
        return session is not null && session.AccessTokenExpiresAt > DateTimeOffset.UtcNow;
    }

    public AdminAuthSession? GetSession(HttpContext context)
    {
        var json = context.Session.GetString(SessionKey);
        if (string.IsNullOrWhiteSpace(json))
        {
            return null;
        }

        return JsonSerializer.Deserialize<AdminAuthSession>(json, JsonOptions);
    }

    public void SignIn(
        HttpContext context,
        string accessToken,
        string refreshToken,
        DateTimeOffset accessTokenExpiresAt,
        DateTimeOffset refreshTokenExpiresAt)
    {
        var token = new JwtSecurityTokenHandler().ReadJwtToken(accessToken);
        var permissions = token.Claims
            .Where(claim => claim.Type == "permission")
            .Select(claim => claim.Value)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToArray();

        var roles = token.Claims
            .Where(claim => claim.Type == ClaimTypes.Role || claim.Type == "role")
            .Select(claim => claim.Value)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToArray();

        var email = token.Claims.FirstOrDefault(claim =>
            claim.Type == JwtRegisteredClaimNames.Email || claim.Type == ClaimTypes.Email)?.Value;

        var nameFromToken = token.Claims.FirstOrDefault(claim =>
            claim.Type == ClaimTypes.Name || claim.Type == JwtRegisteredClaimNames.Name || claim.Type == "name")?.Value;

        var displayName = !string.IsNullOrWhiteSpace(nameFromToken)
            ? nameFromToken
            : BuildDisplayNameFromEmail(email);

        var session = new AdminAuthSession
        {
            AccessToken = accessToken,
            RefreshToken = refreshToken,
            AccessTokenExpiresAt = accessTokenExpiresAt,
            RefreshTokenExpiresAt = refreshTokenExpiresAt,
            DisplayName = displayName,
            Email = email,
            Roles = roles,
            Permissions = permissions
        };

        context.Session.SetString(SessionKey, JsonSerializer.Serialize(session, JsonOptions));
    }

    public void SignOut(HttpContext context)
    {
        context.Session.Remove(SessionKey);
    }

    public bool HasPermission(HttpContext context, string permissionCode)
    {
        var session = GetSession(context);
        return session?.Permissions.Contains(permissionCode, StringComparer.OrdinalIgnoreCase) == true;
    }

    public string? GetAccessToken(HttpContext context)
    {
        return GetSession(context)?.AccessToken;
    }

    public void UpdateDisplayName(HttpContext context, string displayName)
    {
        var session = GetSession(context);
        if (session is null)
        {
            return;
        }

        session.DisplayName = displayName;
        context.Session.SetString(SessionKey, JsonSerializer.Serialize(session, JsonOptions));
    }

    private static string BuildDisplayNameFromEmail(string? email)
    {
        if (string.IsNullOrWhiteSpace(email))
        {
            return "Kullanici";
        }

        var localPart = email.Split('@', StringSplitOptions.RemoveEmptyEntries).FirstOrDefault();
        if (string.IsNullOrWhiteSpace(localPart))
        {
            return "Kullanici";
        }

        var tokens = localPart
            .Replace('.', ' ')
            .Replace('_', ' ')
            .Replace('-', ' ')
            .Split(' ', StringSplitOptions.RemoveEmptyEntries);

        if (tokens.Length == 0)
        {
            return "Kullanici";
        }

        var textInfo = CultureInfo.GetCultureInfo("tr-TR").TextInfo;
        var normalized = tokens.Select(token => textInfo.ToTitleCase(token.ToLowerInvariant()));
        return string.Join(" ", normalized);
    }
}
