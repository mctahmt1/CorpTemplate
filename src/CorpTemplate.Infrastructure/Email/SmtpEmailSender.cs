using System.Net;
using System.Net.Mail;
using CorpTemplate.Domain.Interfaces.Communication;
using CorpTemplate.Domain.Models;
using Microsoft.Extensions.Options;

namespace CorpTemplate.Infrastructure.Email;

public sealed class SmtpEmailSender : IEmailSender
{
    private readonly EmailOptions _options;

    public SmtpEmailSender(IOptions<EmailOptions> options)
    {
        _options = options.Value;
    }

    public async Task SendAsync(EmailMessage message, CancellationToken cancellationToken = default)
    {
        using var smtp = new SmtpClient(_options.Host, _options.Port)
        {
            EnableSsl = _options.UseSsl
        };

        if (!string.IsNullOrWhiteSpace(_options.Username))
        {
            smtp.Credentials = new NetworkCredential(_options.Username, _options.Password);
        }

        using var mailMessage = new MailMessage
        {
            From = new MailAddress(_options.FromEmail, _options.FromName),
            Subject = message.Subject,
            Body = message.HtmlBody,
            IsBodyHtml = message.IsHtml
        };
        mailMessage.To.Add(message.ToEmail);

        cancellationToken.ThrowIfCancellationRequested();
        await smtp.SendMailAsync(mailMessage, cancellationToken);
    }
}
