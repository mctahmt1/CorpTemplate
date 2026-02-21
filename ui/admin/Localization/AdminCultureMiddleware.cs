using System.Globalization;
using Microsoft.Extensions.Options;

namespace Admin.Localization;

public sealed class AdminCultureMiddleware
{
    private readonly RequestDelegate _next;
    private readonly IAdminUiLocalizationRuntimeProvider _runtimeProvider;
    private readonly AdminUiLocalizationOptions _options;

    public AdminCultureMiddleware(
        RequestDelegate next,
        IAdminUiLocalizationRuntimeProvider runtimeProvider,
        IOptions<AdminUiLocalizationOptions> options)
    {
        _next = next;
        _runtimeProvider = runtimeProvider;
        _options = options.Value;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var runtime = await _runtimeProvider.GetAsync(context, context.RequestAborted);
        var enabled = runtime.EnabledCultures
            .Select(x => x.Trim())
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToArray();

        var selected = ResolveRequestedCulture(context, runtime, enabled);
        ApplyCulture(selected);

        context.Items["Admin.EnabledCultures"] = enabled;
        context.Items["Admin.CurrentCulture"] = selected;

        await _next(context);
    }

    private string ResolveRequestedCulture(
        HttpContext context,
        AdminUiLocalizationRuntimeSettings runtime,
        IReadOnlyCollection<string> enabledCultures)
    {
        var queryCulture = context.Request.Query["culture"].FirstOrDefault();
        var cookieCulture = context.Request.Cookies[_options.CultureCookieName];

        var selected = queryCulture ?? cookieCulture;
        if (string.IsNullOrWhiteSpace(selected) || !enabledCultures.Contains(selected, StringComparer.OrdinalIgnoreCase))
        {
            selected = runtime.DefaultCulture;
        }

        context.Response.Cookies.Append(
            _options.CultureCookieName,
            selected,
            new CookieOptions
            {
                HttpOnly = true,
                IsEssential = true,
                SameSite = SameSiteMode.Lax,
                Expires = DateTimeOffset.UtcNow.AddYears(1)
            });

        return selected;
    }

    private static void ApplyCulture(string cultureName)
    {
        var culture = new CultureInfo(cultureName);
        CultureInfo.CurrentCulture = culture;
        CultureInfo.CurrentUICulture = culture;
    }
}
