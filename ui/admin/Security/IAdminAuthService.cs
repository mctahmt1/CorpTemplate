namespace Admin.Security;

public interface IAdminAuthService
{
    bool IsAuthenticated(HttpContext context);
    AdminAuthSession? GetSession(HttpContext context);
    void SignIn(HttpContext context, string accessToken, string refreshToken, DateTimeOffset accessTokenExpiresAt, DateTimeOffset refreshTokenExpiresAt);
    void SignOut(HttpContext context);
    bool HasPermission(HttpContext context, string permissionCode);
    string? GetAccessToken(HttpContext context);
    void UpdateDisplayName(HttpContext context, string displayName);
}
