namespace CorpTemplate.Domain.Interfaces.Security;

public interface IPasswordResetLinkBuilder
{
    string Build(string email, string token);
}
