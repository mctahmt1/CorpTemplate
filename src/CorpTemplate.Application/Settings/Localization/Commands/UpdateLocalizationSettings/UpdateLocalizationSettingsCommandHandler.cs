using CorpTemplate.Application.Settings.Localization.DTOs;
using CorpTemplate.Domain.Interfaces.Repositories;
using CorpTemplate.Domain.Interfaces.UnitOfWork;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace CorpTemplate.Application.Settings.Localization.Commands.UpdateLocalizationSettings;

public sealed class UpdateLocalizationSettingsCommandHandler : IRequestHandler<UpdateLocalizationSettingsCommand, LocalizationSettingsUpdateResultDto>
{
    private readonly ILocalizationSettingsRepository _repository;
    private readonly IUnitOfWork _unitOfWork;

    public UpdateLocalizationSettingsCommandHandler(
        ILocalizationSettingsRepository repository,
        IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
    }

    public async Task<LocalizationSettingsUpdateResultDto> Handle(UpdateLocalizationSettingsCommand request, CancellationToken cancellationToken)
    {
        var settings = await _repository.GetAsync(cancellationToken)
            ?? throw new KeyNotFoundException("Settings.Localization.NotFound");

        settings.DefaultCulture = request.DefaultCulture;
        settings.EnabledCultures = request.EnabledCultures
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();
        settings.UseLanguagePrefixWhenMultiple = request.UseLanguagePrefixWhenMultiple;

        var expectedRowVersion = Convert.FromBase64String(request.RowVersion);
        if (!settings.RowVersion.AsSpan().SequenceEqual(expectedRowVersion))
        {
            throw new InvalidOperationException("Settings.Localization.ConcurrencyConflict");
        }

        try
        {
            _repository.Update(settings);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateConcurrencyException)
        {
            throw new InvalidOperationException("Settings.Localization.ConcurrencyConflict");
        }

        return new LocalizationSettingsUpdateResultDto(
            settings.Id,
            settings.DefaultCulture,
            settings.EnabledCultures,
            settings.UseLanguagePrefixWhenMultiple,
            Convert.ToBase64String(settings.RowVersion),
            true);
    }
}
