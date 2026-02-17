using System.Globalization;
using System.Text;
using CorpTemplate.Api.Authorization;
using CorpTemplate.Api.Middleware;
using CorpTemplate.Api.Routing;
using CorpTemplate.Application;
using CorpTemplate.Domain.Interfaces.Localization;
using CorpTemplate.Domain.Models;
using CorpTemplate.Infrastructure;
using CorpTemplate.Infrastructure.Localization;
using CorpTemplate.Infrastructure.Persistence.Seed;
using CorpTemplate.Infrastructure.Security;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.Localization.Routing;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

builder.Host.UseSerilog((context, services, loggerConfiguration) =>
{
    loggerConfiguration
        .ReadFrom.Configuration(context.Configuration)
        .ReadFrom.Services(services)
        .Enrich.FromLogContext();
});

var localizationSection = builder.Configuration.GetSection(LocalizationOptions.SectionName);
var localizationOptions = localizationSection.Get<LocalizationOptions>() ?? new LocalizationOptions();

builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);

var runtimeLocalizationSettings = await ResolveRuntimeLocalizationSettingsAsync(builder.Services, localizationOptions);

var runtimeSupportedCultures = runtimeLocalizationSettings.EnabledCultures
    .Select(culture => new CultureInfo(culture))
    .ToList();

var useLanguagePrefix = runtimeLocalizationSettings.UseLanguagePrefixWhenMultiple && runtimeSupportedCultures.Count > 1;
var languageCodes = runtimeSupportedCultures
    .Select(x => x.TwoLetterISOLanguageName.ToLowerInvariant())
    .Distinct(StringComparer.OrdinalIgnoreCase)
    .ToArray();

builder.Services.AddControllers(options =>
{
    if (useLanguagePrefix)
    {
        options.Conventions.Insert(0, new ConditionalCultureControllerConvention(languageCodes));
    }
});

builder.Services.Configure<RequestLocalizationOptions>(options =>
{
    options.DefaultRequestCulture = new RequestCulture(runtimeLocalizationSettings.DefaultCulture);
    options.SupportedCultures = runtimeSupportedCultures;
    options.SupportedUICultures = runtimeSupportedCultures;

    if (useLanguagePrefix)
    {
        options.RequestCultureProviders.Insert(0, new RouteDataRequestCultureProvider
        {
            RouteDataStringKey = "culture",
            UIRouteDataStringKey = "culture"
        });
    }
});

var jwtOptions = builder.Configuration.GetSection(JwtOptions.SectionName).Get<JwtOptions>()
    ?? throw new InvalidOperationException("Jwt configuration is missing.");

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateIssuerSigningKey = true,
            ValidateLifetime = true,
            ValidIssuer = jwtOptions.Issuer,
            ValidAudience = jwtOptions.Audience,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtOptions.SigningKey)),
            ClockSkew = TimeSpan.FromMinutes(1)
        };
    });

builder.Services.AddAuthorization(options => options.AddPermissionPolicies());

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "CorpTemplate API",
        Version = "v1"
    });

    var securityScheme = new OpenApiSecurityScheme
    {
        Name = "Authorization",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        Description = "Input your Bearer token in this format: Bearer {token}"
    };

    options.AddSecurityDefinition("Bearer", securityScheme);
    options.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        [securityScheme] = []
    });
});

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    try
    {
        var seeder = scope.ServiceProvider.GetRequiredService<AdminUserSeeder>();
        await seeder.SeedAsync();
    }
    catch (Exception exception)
    {
        var logger = scope.ServiceProvider.GetRequiredService<ILoggerFactory>().CreateLogger("AdminUserSeeder");
        logger.LogWarning(exception, "Admin seed could not be completed during startup.");
    }
}

app.UseMiddleware<CorrelationIdMiddleware>();

app.UseSerilogRequestLogging(options =>
{
    options.MessageTemplate = "HTTP {RequestMethod} {RequestPath} responded {StatusCode} in {Elapsed:0.0000} ms";
});

app.UseMiddleware<ExceptionHandlingMiddleware>();

var requestLocalizationOptions = app.Services.GetRequiredService<IOptions<RequestLocalizationOptions>>().Value;
app.UseRequestLocalization(requestLocalizationOptions);

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();

static async Task<LocalizationRuntimeSettings> ResolveRuntimeLocalizationSettingsAsync(
    IServiceCollection services,
    LocalizationOptions fallbackOptions)
{
#pragma warning disable ASP0000
    using var provider = services.BuildServiceProvider();
#pragma warning restore ASP0000
    var settingsProvider = provider.GetRequiredService<ILocalizationSettingsProvider>();
    var dbSettings = await settingsProvider.GetAsync();

    var whitelist = fallbackOptions.SupportedCultures
        .ToHashSet(StringComparer.OrdinalIgnoreCase);

    var enabledCultures = dbSettings.EnabledCultures
        .Where(culture => whitelist.Contains(culture))
        .Distinct(StringComparer.OrdinalIgnoreCase)
        .ToList();

    if (enabledCultures.Count == 0)
    {
        enabledCultures.Add(fallbackOptions.DefaultCulture);
    }

    var defaultCulture = whitelist.Contains(dbSettings.DefaultCulture)
        ? dbSettings.DefaultCulture
        : fallbackOptions.DefaultCulture;

    if (!enabledCultures.Contains(defaultCulture, StringComparer.OrdinalIgnoreCase))
    {
        enabledCultures.Add(defaultCulture);
    }

    return new LocalizationRuntimeSettings(
        defaultCulture,
        enabledCultures,
        dbSettings.UseLanguagePrefixWhenMultiple);
}
