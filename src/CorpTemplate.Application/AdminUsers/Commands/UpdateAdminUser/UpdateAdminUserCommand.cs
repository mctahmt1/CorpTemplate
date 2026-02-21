using CorpTemplate.Application.AdminUsers.DTOs;
using CorpTemplate.Application.Common.Messaging;

namespace CorpTemplate.Application.AdminUsers.Commands.UpdateAdminUser;

public sealed record UpdateAdminUserCommand(
    Guid Id,
    string Email,
    string DisplayName,
    bool IsActive,
    string Role,
    string? Password) : ICommand<AdminUserDto>;
