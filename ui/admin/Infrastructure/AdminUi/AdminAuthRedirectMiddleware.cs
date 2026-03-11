using Admin.Security;

namespace Admin.Infrastructure.AdminUi;

public sealed class AdminAuthRedirectMiddleware
{
    private readonly RequestDelegate _next;

    public AdminAuthRedirectMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context, IAdminAuthService authService)
    {
        if (context.Request.Path.StartsWithSegments("/admin", out var remainingPath)
            && !IsPublicAdminPath(remainingPath)
            && !authService.IsAuthenticated(context))
        {
            context.Response.Redirect("/admin/login");
            return;
        }

        await _next(context);
    }

    private static bool IsPublicAdminPath(PathString path)
    {
        return path.StartsWithSegments("/login")
               || path.StartsWithSegments("/forgot-password")
               || path.StartsWithSegments("/forgotpassword")
               || path.StartsWithSegments("/reset-password")
               || path.StartsWithSegments("/resetpassword")
               || path.StartsWithSegments("/logout")
               || path.StartsWithSegments("/forbidden");
    }
}

