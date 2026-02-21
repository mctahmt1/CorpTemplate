using CorpTemplate.Application.Settings.Localization.DTOs;
using CorpTemplate.Domain.Constants;
using CorpTemplate.Domain.Interfaces.Localization;
using CorpTemplate.Domain.Interfaces.Repositories;
using MediatR;

namespace CorpTemplate.Application.Settings.Localization.Queries.GetLocalizationSettings;

public sealed class GetLocalizationSettingsQueryHandler : IRequestHandler<GetLocalizationSettingsQuery, LocalizationSettingsDto>
{
    private readonly ILocalizationSettingsRepository _repository;
    private readonly ILocalizationConfigurationProvider _configurationProvider;

    public GetLocalizationSettingsQueryHandler(
        ILocalizationSettingsRepository repository,
        ILocalizationConfigurationProvider configurationProvider)
    {
        _repository = repository;
        _configurationProvider = configurationProvider;
    }

    public async Task<LocalizationSettingsDto> Handle(GetLocalizationSettingsQuery request, CancellationToken cancellationToken)
    {
        var allSettings = await _repository.GetAllAsync(cancellationToken);

        var adminSettings = allSettings.FirstOrDefault(x => x.Scope == LocalizationScopes.Admin)
            ?? throw new KeyNotFoundException("Settings.Localization.NotFound");
        var webSettings = allSettings.FirstOrDefault(x => x.Scope == LocalizationScopes.Web)
            ?? throw new KeyNotFoundException("Settings.Localization.NotFound");

        return new LocalizationSettingsDto(
            _configurationProvider.SupportedCultures,
            new LocalizationScopeSettingsDto(
                adminSettings.Id,
                adminSettings.Scope,
                adminSettings.DefaultCulture,
                adminSettings.EnabledCultures,
                adminSettings.UseLanguagePrefixWhenMultiple,
                Convert.ToBase64String(adminSettings.RowVersion)),
            new LocalizationScopeSettingsDto(
                webSettings.Id,
                webSettings.Scope,
                webSettings.DefaultCulture,
                webSettings.EnabledCultures,
                webSettings.UseLanguagePrefixWhenMultiple,
                Convert.ToBase64String(webSettings.RowVersion)));
    }
}
