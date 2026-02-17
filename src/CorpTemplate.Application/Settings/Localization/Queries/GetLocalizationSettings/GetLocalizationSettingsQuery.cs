using CorpTemplate.Application.Common.Messaging;
using CorpTemplate.Application.Settings.Localization.DTOs;

namespace CorpTemplate.Application.Settings.Localization.Queries.GetLocalizationSettings;

public sealed record GetLocalizationSettingsQuery : IQuery<LocalizationSettingsDto>;
