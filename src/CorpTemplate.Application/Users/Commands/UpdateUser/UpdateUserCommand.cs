using CorpTemplate.Application.Common.Messaging;
using CorpTemplate.Application.Users.DTOs;

namespace CorpTemplate.Application.Users.Commands.UpdateUser;

public sealed record UpdateUserCommand(Guid Id, string Name, string Email, string? Phone) : ICommand<UserDto>;
