using CorpTemplate.Domain.Models;

namespace CorpTemplate.Domain.Interfaces.Communication;

public interface IEmailSender
{
    Task SendAsync(EmailMessage message, CancellationToken cancellationToken = default);
}
