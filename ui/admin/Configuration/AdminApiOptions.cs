namespace Admin.Configuration;

public sealed class AdminApiOptions
{
    public const string SectionName = "Api";

    public string BaseUrl { get; set; } = "https://localhost:7001";
    public string BasePath { get; set; } = "/api";
}
