using Admin.Api;
using Admin.Configuration;
using Admin.Security;
using Microsoft.AspNetCore.Mvc.ApplicationModels;

var builder = WebApplication.CreateBuilder(args);

builder.Services.Configure<AdminApiOptions>(builder.Configuration.GetSection(AdminApiOptions.SectionName));
builder.Services.AddHttpClient<IAdminApiClient, AdminApiClient>();
builder.Services.AddSingleton<IAdminAuthService, AdminAuthService>();
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.Cookie.Name = "__admin.session";
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
    options.IdleTimeout = TimeSpan.FromHours(12);
});

builder.Services.AddRazorPages(options =>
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
});

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseSession();

app.UseAuthorization();

app.Use(async (context, next) =>
{
    if (context.Request.Path.StartsWithSegments("/admin", out var remainingPath)
        && !remainingPath.StartsWithSegments("/login")
        && !remainingPath.StartsWithSegments("/register")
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
