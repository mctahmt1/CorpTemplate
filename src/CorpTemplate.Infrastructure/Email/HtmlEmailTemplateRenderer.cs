using CorpTemplate.Domain.Interfaces.Communication;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;

namespace CorpTemplate.Infrastructure.Email;

public sealed class HtmlEmailTemplateRenderer : IEmailTemplateRenderer
{
    private readonly EmailOptions _options;
    private readonly IHostEnvironment _hostEnvironment;

    public HtmlEmailTemplateRenderer(IOptions<EmailOptions> options, IHostEnvironment hostEnvironment)
    {
        _options = options.Value;
        _hostEnvironment = hostEnvironment;
    }

    public async Task<string> RenderAsync(
        string templateName,
        IReadOnlyDictionary<string, string> placeholders,
        CancellationToken cancellationToken = default)
    {
        var templatesRoot = _options.TemplatesPath;
        if (!Path.IsPathRooted(templatesRoot))
        {
            templatesRoot = Path.GetFullPath(Path.Combine(_hostEnvironment.ContentRootPath, templatesRoot));
        }

        var templatePath = Path.Combine(templatesRoot, templateName);
        if (!File.Exists(templatePath))
        {
            throw new FileNotFoundException($"Email template file was not found: {templatePath}", templatePath);
        }

        var html = await File.ReadAllTextAsync(templatePath, cancellationToken);
        foreach (var placeholder in placeholders)
        {
            html = html.Replace($"{{{{{placeholder.Key}}}}}", placeholder.Value, StringComparison.Ordinal);
        }

        return html;
    }
}
