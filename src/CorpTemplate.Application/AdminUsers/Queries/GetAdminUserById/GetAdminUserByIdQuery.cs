using CorpTemplate.Application.AdminUsers.DTOs;
using CorpTemplate.Application.Common.Messaging;

namespace CorpTemplate.Application.AdminUsers.Queries.GetAdminUserById;

public sealed record GetAdminUserByIdQuery(Guid Id) : IQuery<AdminUserDto>;
