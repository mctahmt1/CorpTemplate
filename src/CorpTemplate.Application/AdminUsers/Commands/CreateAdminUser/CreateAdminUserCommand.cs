using CorpTemplate.Application.AdminUsers.DTOs;
using CorpTemplate.Application.Common.Messaging;

namespace CorpTemplate.Application.AdminUsers.Commands.CreateAdminUser;

public sealed record CreateAdminUserCommand(
    string DisplayName,
    string Email,
    string Password,
    string Role) : ICommand<AdminUserDto>;
