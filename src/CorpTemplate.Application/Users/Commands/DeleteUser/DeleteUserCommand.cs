using CorpTemplate.Application.Common.Messaging;

namespace CorpTemplate.Application.Users.Commands.DeleteUser;

public sealed record DeleteUserCommand : ICommand<bool>
{
    public Guid Id { get; init; }
}
