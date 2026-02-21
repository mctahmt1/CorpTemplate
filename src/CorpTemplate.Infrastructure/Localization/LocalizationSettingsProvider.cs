using CorpTemplate.Domain.Interfaces.Localization;
using CorpTemplate.Domain.Models;
using CorpTemplate.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace CorpTemplate.Infrastructure.Localization;

public sealed class LocalizationSettingsProvider : ILocalizationSettingsProvider
{
    private readonly IServiceScopeFactory _serviceScopeFactory;
    private readonly LocalizationOptions _fallbackOptions;
    private readonly ILogger<LocalizationSettingsProvider> _logger;
    private readonly IMemoryCache _memoryCache;

    public LocalizationSettingsProvider(
        IServiceScopeFactory serviceScopeFactory,
        IOptions<LocalizationOptions> fallbackOptions,
        IMemoryCache memoryCache,
        ILogger<LocalizationSettingsProvider> logger)
    {
        _serviceScopeFactory = serviceScopeFactory;
        _fallbackOptions = fallbackOptions.Value;
        _memoryCache = memoryCache;
        _logger = logger;
    }

    public async Task<LocalizationRuntimeSettings> GetAsync(string scope, CancellationToken cancellationToken = default)
    {
        var normalizedScope = string.IsNullOrWhiteSpace(scope) ? "Web" : scope.Trim();
        var cacheKey = $"LocalizationRuntimeSettings::{normalizedScope}";

        if (_memoryCache.TryGetValue(cacheKey, out LocalizationRuntimeSettings? cached) && cached is not null)
        {
            return cached;
        }

        var loaded = await LoadAsync(normalizedScope, cancellationToken);
        _memoryCache.Set(cacheKey, loaded, TimeSpan.FromSeconds(Math.Max(1, _fallbackOptions.RuntimeCacheSeconds)));
        return loaded;
    }

    private async Task<LocalizationRuntimeSettings> LoadAsync(string scope, CancellationToken cancellationToken)
    {
        try
        {
            using var scopeContainer = _serviceScopeFactory.CreateScope();
            var dbContext = scopeContainer.ServiceProvider.GetRequiredService<AppDbContext>();

            if (!await dbContext.Database.CanConnectAsync(cancellationToken))
            {
                return BuildFallback(scope);
            }

            if (!await LocalizationSettingsTableExistsAsync(dbContext, cancellationToken))
            {
                return BuildFallback(scope);
            }

            var dbSettings = await dbContext.LocalizationSettings
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Scope == scope, cancellationToken);

            if (dbSettings is null || dbSettings.EnabledCultures.Count == 0)
            {
                return BuildFallback(scope);
            }

            return new LocalizationRuntimeSettings(
                dbSettings.Scope,
                dbSettings.DefaultCulture,
                dbSettings.EnabledCultures.Distinct(StringComparer.OrdinalIgnoreCase).ToArray(),
                dbSettings.UseLanguagePrefixWhenMultiple);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Localization settings could not be loaded from database for scope {Scope}. Falling back to appsettings.", scope);
            return BuildFallback(scope);
        }
    }

    private LocalizationRuntimeSettings BuildFallback(string scope)
    {
        var enabledCultures = _fallbackOptions.SupportedCultures.Count > 0
            ? _fallbackOptions.SupportedCultures.Distinct(StringComparer.OrdinalIgnoreCase).ToArray()
            : [_fallbackOptions.DefaultCulture];

        return new LocalizationRuntimeSettings(
            scope,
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
