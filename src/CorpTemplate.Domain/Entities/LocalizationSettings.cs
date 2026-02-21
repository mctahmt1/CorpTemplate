namespace CorpTemplate.Domain.Entities;

public sealed class LocalizationSettings
{
    public Guid Id { get; set; }
    public string Scope { get; set; } = "Web";
    public string DefaultCulture { get; set; } = "tr-TR";
    public List<string> EnabledCultures { get; set; } = ["tr-TR"];
    public bool UseLanguagePrefixWhenMultiple { get; set; } = true;
    public byte[] RowVersion { get; set; } = [];
}
