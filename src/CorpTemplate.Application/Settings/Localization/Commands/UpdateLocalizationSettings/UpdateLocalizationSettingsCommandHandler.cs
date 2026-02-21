using CorpTemplate.Application.Settings.Localization.DTOs;
using CorpTemplate.Domain.Constants;
using CorpTemplate.Domain.Entities;
using CorpTemplate.Domain.Interfaces.Localization;
using CorpTemplate.Domain.Interfaces.Repositories;
using CorpTemplate.Domain.Interfaces.UnitOfWork;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace CorpTemplate.Application.Settings.Localization.Commands.UpdateLocalizationSettings;

public sealed class UpdateLocalizationSettingsCommandHandler : IRequestHandler<UpdateLocalizationSettingsCommand, LocalizationSettingsUpdateResultDto>
{
    private readonly ILocalizationSettingsRepository _repository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILocalizationConfigurationProvider _configurationProvider;

    public UpdateLocalizationSettingsCommandHandler(
        ILocalizationSettingsRepository repository,
        ILocalizationConfigurationProvider configurationProvider,
        IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _configurationProvider = configurationProvider;
        _unitOfWork = unitOfWork;
    }

    public async Task<LocalizationSettingsUpdateResultDto> Handle(UpdateLocalizationSettingsCommand request, CancellationToken cancellationToken)
    {
        var adminSettings = await _repository.GetByScopeAsync(LocalizationScopes.Admin, cancellationToken)
            ?? throw new KeyNotFoundException("Settings.Localization.NotFound");
        var webSettings = await _repository.GetByScopeAsync(LocalizationScopes.Web, cancellationToken)
            ?? throw new KeyNotFoundException("Settings.Localization.NotFound");

        var expectedAdminRowVersion = Convert.FromBase64String(request.Admin.RowVersion);
        if (!adminSettings.RowVersion.AsSpan().SequenceEqual(expectedAdminRowVersion))
        {
            throw new InvalidOperationException("Settings.Localization.ConcurrencyConflict");
        }

        var expectedWebRowVersion = Convert.FromBase64String(request.Web.RowVersion);
        if (!webSettings.RowVersion.AsSpan().SequenceEqual(expectedWebRowVersion))
        {
            throw new InvalidOperationException("Settings.Localization.ConcurrencyConflict");
        }

        var webRestartRequired = webSettings.DefaultCulture != request.Web.DefaultCulture
            || webSettings.UseLanguagePrefixWhenMultiple != request.Web.UseLanguagePrefixWhenMultiple
            || !webSettings.EnabledCultures.SequenceEqual(request.Web.EnabledCultures, StringComparer.OrdinalIgnoreCase);

        ApplyScopeUpdate(adminSettings, request.Admin);
        ApplyScopeUpdate(webSettings, request.Web);

        try
        {
            _repository.Update(adminSettings);
            _repository.Update(webSettings);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateConcurrencyException)
        {
            throw new InvalidOperationException("Settings.Localization.ConcurrencyConflict");
        }

        return new LocalizationSettingsUpdateResultDto(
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
                Convert.ToBase64String(webSettings.RowVersion)),
            webRestartRequired);
    }

    private static void ApplyScopeUpdate(LocalizationSettings target, LocalizationScopeUpdateDto source)
    {
        target.DefaultCulture = source.DefaultCulture;
        target.EnabledCultures = source.EnabledCultures
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();
        target.UseLanguagePrefixWhenMultiple = source.UseLanguagePrefixWhenMultiple;
    }
}
