using CorpTemplate.Application.Common.Messaging;

namespace CorpTemplate.Application.AdminUsers.Commands.DeleteAdminUser;

public sealed record DeleteAdminUserCommand(Guid Id) : ICommand<bool>;
