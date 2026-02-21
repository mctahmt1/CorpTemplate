using CorpTemplate.Application.AdminUsers.DTOs;
using CorpTemplate.Application.Common.Messaging;
using CorpTemplate.Application.Common.Pagination;
using CorpTemplate.Application.Common.Responses;

namespace CorpTemplate.Application.AdminUsers.Queries.GetAdminUsersPaged;

public sealed class GetAdminUsersPagedQuery : PageRequest, IQuery<PagedResult<AdminUserDto>>
{
    public string? Search { get; set; }
}
