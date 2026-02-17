using CorpTemplate.Domain.Interfaces.Communication;
using CorpTemplate.Domain.Models;
using Microsoft.Extensions.Logging;

namespace CorpTemplate.Infrastructure.Email;

public sealed class ConsoleEmailSender : IEmailSender
{
    private readonly ILogger<ConsoleEmailSender> _logger;

    public ConsoleEmailSender(ILogger<ConsoleEmailSender> logger)
    {
        _logger = logger;
    }

    public Task SendAsync(EmailMessage message, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation(
            "Console email sender -> To: {ToEmail}, Subject: {Subject}, BodyLength: {BodyLength}",
            message.ToEmail,
            message.Subject,
            message.HtmlBody.Length);

        return Task.CompletedTask;
    }
}
