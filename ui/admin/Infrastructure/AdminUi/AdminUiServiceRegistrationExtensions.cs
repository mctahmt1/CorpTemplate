using Admin.Api;
using Admin.Configuration;
using Admin.Localization;
using Admin.Security;

namespace Admin.Infrastructure.AdminUi;

public static class AdminUiServiceRegistrationExtensions
{
    public static IServiceCollection AddAdminUiCoreServices(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<AdminApiOptions>(configuration.GetSection(AdminApiOptions.SectionName));
        services.Configure<AdminUiLocalizationOptions>(configuration.GetSection(AdminUiLocalizationOptions.SectionName));

        services.AddHttpClient<IAdminApiClient, AdminApiClient>();

        services.AddSingleton<IAdminAuthService, AdminAuthService>();
        services.AddSingleton<IAdminUiResourceCultureProvider, AdminUiResourceCultureProvider>();
        services.AddSingleton<IAdminUiLocalizationRuntimeProvider, AdminUiLocalizationRuntimeProvider>();

        services.AddLocalization(options => options.ResourcesPath = "Resources");
        services.AddMemoryCache();
        services.AddDistributedMemoryCache();

        services.AddSession(options =>
        {
            options.Cookie.Name = "__admin.session";
            options.Cookie.HttpOnly = true;
            options.Cookie.IsEssential = true;
            options.IdleTimeout = TimeSpan.FromHours(12);
        });

        return services;
    }
}

