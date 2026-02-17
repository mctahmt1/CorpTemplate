namespace CorpTemplate.Infrastructure.Email;

public sealed class EmailOptions
{
    public const string SectionName = "Email";

    public string Provider { get; set; } = "Console";
    public string Host { get; set; } = "localhost";
    public int Port { get; set; } = 25;
    public string Username { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string FromName { get; set; } = "CorpTemplate";
    public string FromEmail { get; set; } = "no-reply@corp-template.local";
    public bool UseSsl { get; set; } = true;
    public string FilePickupPath { get; set; } = "logs/emails";
    public string TemplatesPath { get; set; } = "../templates/emails";
}
