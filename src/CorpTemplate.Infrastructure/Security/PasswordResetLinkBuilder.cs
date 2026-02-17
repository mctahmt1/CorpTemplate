using CorpTemplate.Domain.Interfaces.Security;
using Microsoft.Extensions.Options;

namespace CorpTemplate.Infrastructure.Security;

public sealed class PasswordResetLinkBuilder : IPasswordResetLinkBuilder
{
    private readonly PasswordResetOptions _options;

    public PasswordResetLinkBuilder(IOptions<PasswordResetOptions> options)
    {
        _options = options.Value;
    }

    public string Build(string email, string token)
    {
        var template = _options.ResetUrlTemplate;
        return template
            .Replace("{{email}}", Uri.EscapeDataString(email), StringComparison.Ordinal)
            .Replace("{{token}}", Uri.EscapeDataString(token), StringComparison.Ordinal);
    }
}
