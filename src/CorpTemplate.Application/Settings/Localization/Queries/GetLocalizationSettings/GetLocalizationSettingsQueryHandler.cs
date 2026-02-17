using CorpTemplate.Application.Settings.Localization.DTOs;
using CorpTemplate.Domain.Interfaces.Repositories;
using MediatR;

namespace CorpTemplate.Application.Settings.Localization.Queries.GetLocalizationSettings;

public sealed class GetLocalizationSettingsQueryHandler : IRequestHandler<GetLocalizationSettingsQuery, LocalizationSettingsDto>
{
    private readonly ILocalizationSettingsRepository _repository;

    public GetLocalizationSettingsQueryHandler(ILocalizationSettingsRepository repository)
    {
        _repository = repository;
    }

    public async Task<LocalizationSettingsDto> Handle(GetLocalizationSettingsQuery request, CancellationToken cancellationToken)
    {
        var settings = await _repository.GetAsync(cancellationToken)
            ?? throw new KeyNotFoundException("Settings.Localization.NotFound");

        return new LocalizationSettingsDto(
            settings.Id,
            settings.DefaultCulture,
            settings.EnabledCultures,
            settings.UseLanguagePrefixWhenMultiple,
            Convert.ToBase64String(settings.RowVersion));
    }
}
