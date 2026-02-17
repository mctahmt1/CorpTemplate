using CorpTemplate.Domain.Interfaces.Localization;
using FluentValidation;

namespace CorpTemplate.Application.Settings.Localization.Commands.UpdateLocalizationSettings;

public sealed class UpdateLocalizationSettingsCommandValidator : AbstractValidator<UpdateLocalizationSettingsCommand>
{
    public UpdateLocalizationSettingsCommandValidator(ILocalizationConfigurationProvider configurationProvider)
    {
        var supported = configurationProvider.SupportedCultures
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        RuleFor(x => x.DefaultCulture)
            .NotEmpty();

        RuleFor(x => x.EnabledCultures)
            .NotNull()
            .Must(x => x.Count > 0)
            .WithMessage("EnabledCultures must not be empty.");

        RuleFor(x => x)
            .Must(x => x.EnabledCultures.Contains(x.DefaultCulture, StringComparer.OrdinalIgnoreCase))
            .WithMessage("DefaultCulture must be included in EnabledCultures.");

        RuleForEach(x => x.EnabledCultures)
            .Must(culture => supported.Contains(culture))
            .WithMessage("Culture is not in supported whitelist.");

        RuleFor(x => x.RowVersion).NotEmpty();
    }
}
