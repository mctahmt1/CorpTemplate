using CorpTemplate.Domain.Interfaces.Localization;
using CorpTemplate.Domain.Models;
using CorpTemplate.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace CorpTemplate.Infrastructure.Localization;

public sealed class LocalizationSettingsProvider : ILocalizationSettingsProvider
{
    private readonly IServiceScopeFactory _serviceScopeFactory;
    private readonly LocalizationOptions _fallbackOptions;
    private readonly ILogger<LocalizationSettingsProvider> _logger;

    public LocalizationSettingsProvider(
        IServiceScopeFactory serviceScopeFactory,
        IOptions<LocalizationOptions> fallbackOptions,
        ILogger<LocalizationSettingsProvider> logger)
    {
        _serviceScopeFactory = serviceScopeFactory;
        _fallbackOptions = fallbackOptions.Value;
        _logger = logger;
    }

    public async Task<LocalizationRuntimeSettings> GetAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            using var scope = _serviceScopeFactory.CreateScope();
            var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();

            if (!await dbContext.Database.CanConnectAsync(cancellationToken))
            {
                return BuildFallback();
            }

            if (!await LocalizationSettingsTableExistsAsync(dbContext, cancellationToken))
            {
                return BuildFallback();
            }

            var dbSettings = await dbContext.LocalizationSettings
                .AsNoTracking()
                .OrderBy(x => x.Id)
                .FirstOrDefaultAsync(cancellationToken);

            if (dbSettings is null || dbSettings.EnabledCultures.Count == 0)
            {
                return BuildFallback();
            }

            return new LocalizationRuntimeSettings(
                dbSettings.DefaultCulture,
                dbSettings.EnabledCultures.Distinct(StringComparer.OrdinalIgnoreCase).ToArray(),
                dbSettings.UseLanguagePrefixWhenMultiple);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Localization settings could not be loaded from database. Falling back to appsettings.");
            return BuildFallback();
        }
    }

    private LocalizationRuntimeSettings BuildFallback()
    {
        var enabledCultures = _fallbackOptions.SupportedCultures.Count > 0
            ? _fallbackOptions.SupportedCultures.Distinct(StringComparer.OrdinalIgnoreCase).ToArray()
            : [_fallbackOptions.DefaultCulture];

        return new LocalizationRuntimeSettings(
            _fallbackOptions.DefaultCulture,
            enabledCultures,
            _fallbackOptions.UseLanguagePrefixWhenMultiple);
    }

    private static async Task<bool> LocalizationSettingsTableExistsAsync(AppDbContext dbContext, CancellationToken cancellationToken)
    {
        var connection = dbContext.Database.GetDbConnection();
        if (connection.State != System.Data.ConnectionState.Open)
        {
            await connection.OpenAsync(cancellationToken);
        }

        await using var command = connection.CreateCommand();
        command.CommandText =
            "SELECT 1 FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_SCHEMA = 'dbo' AND TABLE_NAME = 'LocalizationSettings'";

        var result = await command.ExecuteScalarAsync(cancellationToken);
        return result is not null;
    }
}
