using CorpTemplate.Application.Common.Messaging;
using CorpTemplate.Application.Users.DTOs;

namespace CorpTemplate.Application.Users.Commands.CreateUser;

public sealed record CreateUserCommand(string Name, string Email, string? Phone) : ICommand<UserDto>;
