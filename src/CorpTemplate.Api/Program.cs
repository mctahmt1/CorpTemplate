using System.Globalization;
using System.Text;
using CorpTemplate.Api.Authorization;
using CorpTemplate.Api.Middleware;
using CorpTemplate.Api.Routing;
using CorpTemplate.Application;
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

builder.Services.AddMemoryCache();

var localizationSection = builder.Configuration.GetSection(LocalizationOptions.SectionName);
var localizationOptions = localizationSection.Get<LocalizationOptions>() ?? new LocalizationOptions();

var configuredCultureNames = localizationOptions.SupportedCultures
    .Where(culture => !string.IsNullOrWhiteSpace(culture))
    .Distinct(StringComparer.OrdinalIgnoreCase)
    .ToList();

if (configuredCultureNames.Count == 0)
{
    configuredCultureNames.Add(localizationOptions.DefaultCulture);
}

if (!configuredCultureNames.Contains(localizationOptions.DefaultCulture, StringComparer.OrdinalIgnoreCase))
{
    configuredCultureNames.Add(localizationOptions.DefaultCulture);
}

var defaultCultureName = configuredCultureNames.Contains(localizationOptions.DefaultCulture, StringComparer.OrdinalIgnoreCase)
    ? localizationOptions.DefaultCulture
    : configuredCultureNames[0];

var supportedCultures = configuredCultureNames
    .Select(cultureName => new CultureInfo(cultureName))
    .ToArray();

var defaultCulture = supportedCultures
    .FirstOrDefault(culture => culture.Name.Equals(defaultCultureName, StringComparison.OrdinalIgnoreCase))
    ?? supportedCultures[0];

var routeCultureCodes = supportedCultures
    .Select(culture => culture.TwoLetterISOLanguageName.ToLowerInvariant())
    .Distinct(StringComparer.OrdinalIgnoreCase)
    .ToArray();

builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);

builder.Services.AddControllers(options =>
{
    if (routeCultureCodes.Length > 0)
    {
        options.Conventions.Insert(0, new ConditionalCultureControllerConvention(routeCultureCodes));
    }
});

builder.Services.Configure<RequestLocalizationOptions>(options =>
{
    options.DefaultRequestCulture = new RequestCulture(defaultCulture);
    options.SupportedCultures = supportedCultures;
    options.SupportedUICultures = supportedCultures;
    options.RequestCultureProviders.Insert(0, new RouteDataRequestCultureProvider
    {
        RouteDataStringKey = "culture",
        UIRouteDataStringKey = "culture"
    });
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
        var dashboardDemoSeeder = scope.ServiceProvider.GetRequiredService<DashboardDemoDataSeeder>();
        await dashboardDemoSeeder.SeedAsync();
    }
    catch (Exception exception)
    {
        var logger = scope.ServiceProvider.GetRequiredService<ILoggerFactory>().CreateLogger("AdminUserSeeder");
        logger.LogWarning(exception, "Seed operations could not be completed during startup.");
    }
}

app.UseMiddleware<CorrelationIdMiddleware>();

app.UseSerilogRequestLogging(options =>
{
    options.MessageTemplate = "HTTP {RequestMethod} {RequestPath} responded {StatusCode} in {Elapsed:0.0000} ms";
});

app.UseMiddleware<ExceptionHandlingMiddleware>();
app.UseRouting();

var requestLocalizationOptions = app.Services.GetRequiredService<IOptions<RequestLocalizationOptions>>().Value;
app.UseRequestLocalization(requestLocalizationOptions);
app.UseMiddleware<CultureResolverMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseMiddleware<RequestAnalyticsMiddleware>();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
