using Admin.Api;
using Admin.Configuration;
using Admin.Localization;
using Admin.Security;
using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.Mvc.ApplicationModels;
using Microsoft.Extensions.Options;
using System.Globalization;

var builder = WebApplication.CreateBuilder(args);

builder.Services.Configure<AdminApiOptions>(builder.Configuration.GetSection(AdminApiOptions.SectionName));
builder.Services.Configure<AdminUiLocalizationOptions>(builder.Configuration.GetSection(AdminUiLocalizationOptions.SectionName));
builder.Services.AddHttpClient<IAdminApiClient, AdminApiClient>();
builder.Services.AddSingleton<IAdminAuthService, AdminAuthService>();
builder.Services.AddSingleton<IAdminUiResourceCultureProvider, AdminUiResourceCultureProvider>();
builder.Services.AddSingleton<IAdminUiLocalizationRuntimeProvider, AdminUiLocalizationRuntimeProvider>();
builder.Services.AddLocalization(options => options.ResourcesPath = "Resources");
builder.Services.AddMemoryCache();

var localizationOptions = builder.Configuration.GetSection(AdminUiLocalizationOptions.SectionName).Get<AdminUiLocalizationOptions>()
                         ?? new AdminUiLocalizationOptions();
var supportedCultureNames = localizationOptions.SupportedCultures
    .Where(x => !string.IsNullOrWhiteSpace(x))
    .Distinct(StringComparer.OrdinalIgnoreCase)
    .ToArray();
if (supportedCultureNames.Length == 0)
{
    supportedCultureNames = [localizationOptions.DefaultCulture];
}

var supportedCultures = supportedCultureNames
    .Select(x => new CultureInfo(x))
    .ToArray();

var defaultCulture = supportedCultures.FirstOrDefault(x =>
    x.Name.Equals(localizationOptions.DefaultCulture, StringComparison.OrdinalIgnoreCase))
    ?? supportedCultures[0];

builder.Services.Configure<RequestLocalizationOptions>(options =>
{
    options.DefaultRequestCulture = new RequestCulture(defaultCulture);
    options.SupportedCultures = supportedCultures;
    options.SupportedUICultures = supportedCultures;
});

builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.Cookie.Name = "__admin.session";
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
    options.IdleTimeout = TimeSpan.FromHours(12);
});

builder.Services
    .AddRazorPages(options =>
    {
        options.Conventions.AddFolderRouteModelConvention("/", model =>
        {
            foreach (var selector in model.Selectors)
            {
                selector.AttributeRouteModel!.Template = AttributeRouteModel.CombineTemplates(
                    "admin",
                    selector.AttributeRouteModel!.Template);
            }
        });
    })
    .AddViewLocalization()
    .AddDataAnnotationsLocalization();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();

var requestLocalizationOptions = app.Services.GetRequiredService<IOptions<RequestLocalizationOptions>>().Value;
app.UseRequestLocalization(requestLocalizationOptions);

app.UseSession();
app.UseMiddleware<AdminCultureMiddleware>();

app.UseAuthorization();

app.Use(async (context, next) =>
{
    if (context.Request.Path.StartsWithSegments("/admin", out var remainingPath)
        && !remainingPath.StartsWithSegments("/login")
        && !remainingPath.StartsWithSegments("/forgot-password")
        && !remainingPath.StartsWithSegments("/reset-password")
        && !remainingPath.StartsWithSegments("/logout")
        && !remainingPath.StartsWithSegments("/forbidden"))
    {
        var authService = context.RequestServices.GetRequiredService<IAdminAuthService>();
        if (!authService.IsAuthenticated(context))
        {
            context.Response.Redirect("/admin/login");
            return;
        }
    }

    await next();
});

app.MapGet("/", (HttpContext context, IAdminAuthService authService) =>
    Results.Redirect(authService.IsAuthenticated(context) ? "/admin" : "/admin/login", permanent: false));
app.MapRazorPages();

app.Run();
