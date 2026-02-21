using CorpTemplate.Domain.Interfaces.Communication;
using CorpTemplate.Domain.Interfaces.Localization;
using CorpTemplate.Domain.Interfaces.Repositories;
using CorpTemplate.Domain.Interfaces.Security;
using CorpTemplate.Domain.Interfaces.UnitOfWork;
using CorpTemplate.Infrastructure.Email;
using CorpTemplate.Infrastructure.Localization;
using CorpTemplate.Infrastructure.Persistence;
using CorpTemplate.Infrastructure.Persistence.Interceptors;
using CorpTemplate.Infrastructure.Persistence.Repositories;
using CorpTemplate.Infrastructure.Persistence.Seed;
using CorpTemplate.Infrastructure.Security;
using CorpTemplate.Infrastructure.UnitOfWork;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace CorpTemplate.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddScoped<AuditableEntityInterceptor>();

        services.AddDbContext<AppDbContext>((serviceProvider, options) =>
        {
            options.UseSqlServer(configuration.GetConnectionString("DefaultConnection"));
            options.AddInterceptors(serviceProvider.GetRequiredService<AuditableEntityInterceptor>());
        });

        services.Configure<JwtOptions>(configuration.GetSection(JwtOptions.SectionName));
        services.Configure<LocalizationOptions>(configuration.GetSection(LocalizationOptions.SectionName));
        services.Configure<AdminSeedOptions>(configuration.GetSection(AdminSeedOptions.SectionName));
        services.Configure<DashboardDemoSeedOptions>(configuration.GetSection(DashboardDemoSeedOptions.SectionName));
        services.Configure<PasswordResetOptions>(configuration.GetSection(PasswordResetOptions.SectionName));
        services.Configure<EmailOptions>(configuration.GetSection(EmailOptions.SectionName));

        services.AddHttpContextAccessor();

        services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IRefreshTokenRepository, RefreshTokenRepository>();
        services.AddScoped<IPasswordResetTokenRepository, PasswordResetTokenRepository>();
        services.AddScoped<IRequestAnalyticsRepository, RequestAnalyticsRepository>();
        services.AddScoped<ILocalizationSettingsRepository, LocalizationSettingsRepository>();

        services.AddScoped<IUnitOfWork, EfUnitOfWork>();
        services.AddScoped<IPasswordHasher, Pbkdf2PasswordHasher>();
        services.AddScoped<ITokenService, TokenService>();
        services.AddScoped<IPasswordResetTokenService, PasswordResetTokenService>();
        services.AddScoped<IPasswordResetLinkBuilder, PasswordResetLinkBuilder>();
        services.AddScoped<ICurrentUser, CurrentUser>();
        services.AddScoped<AdminUserSeeder>();
        services.AddScoped<DashboardDemoDataSeeder>();
        services.AddSingleton<ILocalizationConfigurationProvider, LocalizationConfigurationProvider>();
        services.AddSingleton<ILocalizationSettingsProvider, LocalizationSettingsProvider>();
        services.AddSingleton<ILocalizationService, JsonLocalizationService>();
        services.AddScoped<IEmailTemplateRenderer, HtmlEmailTemplateRenderer>();
        services.AddScoped<IEmailSender>(serviceProvider =>
        {
            var options = serviceProvider.GetRequiredService<Microsoft.Extensions.Options.IOptions<EmailOptions>>().Value;
            return options.Provider.Trim().ToLowerInvariant() switch
            {
                "smtp" => ActivatorUtilities.CreateInstance<SmtpEmailSender>(serviceProvider),
                "filepickup" => ActivatorUtilities.CreateInstance<FilePickupEmailSender>(serviceProvider),
                _ => ActivatorUtilities.CreateInstance<ConsoleEmailSender>(serviceProvider)
            };
        });

        return services;
    }
}
