using CorpTemplate.Application.Common.Messaging;
using CorpTemplate.Application.Settings.Localization.DTOs;

namespace CorpTemplate.Application.Settings.Localization.Commands.UpdateLocalizationSettings;

public sealed record UpdateLocalizationSettingsCommand(
    string DefaultCulture,
    IReadOnlyCollection<string> EnabledCultures,
    bool UseLanguagePrefixWhenMultiple,
    string RowVersion) : ICommand<LocalizationSettingsUpdateResultDto>;
