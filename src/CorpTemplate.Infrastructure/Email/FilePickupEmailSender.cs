using CorpTemplate.Domain.Interfaces.Communication;
using CorpTemplate.Domain.Models;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;

namespace CorpTemplate.Infrastructure.Email;

public sealed class FilePickupEmailSender : IEmailSender
{
    private readonly EmailOptions _options;
    private readonly IHostEnvironment _hostEnvironment;

    public FilePickupEmailSender(IOptions<EmailOptions> options, IHostEnvironment hostEnvironment)
    {
        _options = options.Value;
        _hostEnvironment = hostEnvironment;
    }

    public async Task SendAsync(EmailMessage message, CancellationToken cancellationToken = default)
    {
        var pickupPath = _options.FilePickupPath;
        if (!Path.IsPathRooted(pickupPath))
        {
            pickupPath = Path.GetFullPath(Path.Combine(_hostEnvironment.ContentRootPath, pickupPath));
        }

        Directory.CreateDirectory(pickupPath);

        var fileName = $"{DateTimeOffset.UtcNow:yyyyMMddHHmmss}_{Guid.NewGuid():N}.html";
        var fullPath = Path.Combine(pickupPath, fileName);
        var content = $"""
                       <!-- To: {message.ToEmail} -->
                       <!-- Subject: {message.Subject} -->
                       {message.HtmlBody}
                       """;

        await File.WriteAllTextAsync(fullPath, content, cancellationToken);
    }
}
