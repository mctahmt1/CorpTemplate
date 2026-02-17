namespace CorpTemplate.Domain.Interfaces.Localization;

public interface ILocalizationConfigurationProvider
{
    IReadOnlyCollection<string> SupportedCultures { get; }
}
