using CorpTemplate.Domain.Interfaces.Localization;
using FluentValidation;

namespace CorpTemplate.Application.Settings.Localization.Commands.UpdateLocalizationSettings;

public sealed class UpdateLocalizationSettingsCommandValidator : AbstractValidator<UpdateLocalizationSettingsCommand>
{
    public UpdateLocalizationSettingsCommandValidator(ILocalizationConfigurationProvider configurationProvider)
    {
        var supported = configurationProvider.SupportedCultures
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        RuleFor(x => x.Admin).NotNull();
        RuleFor(x => x.Web).NotNull();

        RuleFor(x => x.Admin.DefaultCulture).NotEmpty();
        RuleFor(x => x.Web.DefaultCulture).NotEmpty();

        RuleFor(x => x.Admin.EnabledCultures)
            .NotNull()
            .Must(x => x.Count > 0)
            .WithMessage("EnabledCultures must not be empty.");

        RuleFor(x => x.Web.EnabledCultures)
            .NotNull()
            .Must(x => x.Count > 0)
            .WithMessage("EnabledCultures must not be empty.");

        RuleFor(x => x.Admin)
            .Must(x => x.EnabledCultures.Contains(x.DefaultCulture, StringComparer.OrdinalIgnoreCase))
            .WithMessage("DefaultCulture must be included in EnabledCultures.");

        RuleFor(x => x.Web)
            .Must(x => x.EnabledCultures.Contains(x.DefaultCulture, StringComparer.OrdinalIgnoreCase))
            .WithMessage("DefaultCulture must be included in EnabledCultures.");

        RuleForEach(x => x.Admin.EnabledCultures)
            .Must(culture => supported.Contains(culture))
            .WithMessage("Culture is not in supported whitelist.");

        RuleForEach(x => x.Web.EnabledCultures)
            .Must(culture => supported.Contains(culture))
            .WithMessage("Culture is not in supported whitelist.");

        RuleFor(x => x.Admin.RowVersion).NotEmpty();
        RuleFor(x => x.Web.RowVersion).NotEmpty();
    }
}
