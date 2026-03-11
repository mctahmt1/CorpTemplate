using Admin.Configuration;
using Admin.Infrastructure.AdminUi;
using Admin.Localization;
using Admin.Security;
using Microsoft.AspNetCore.Localization;
using Microsoft.Extensions.Options;
using System.Globalization;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRouting(options =>
{
    options.LowercaseUrls = true;
    options.LowercaseQueryStrings = true;
});

builder.Services.AddAdminUiCoreServices(builder.Configuration);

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

builder.Services
    .AddRazorPages(options =>
    {
        options.Conventions.AddAdminKebabRoutes();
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
app.UseMiddleware<AdminAuthRedirectMiddleware>();

app.MapGet("/", (HttpContext context, IAdminAuthService authService) =>
    Results.Redirect(authService.IsAuthenticated(context) ? "/admin" : "/admin/login", permanent: false));

app.MapRazorPages();
app.Run();
