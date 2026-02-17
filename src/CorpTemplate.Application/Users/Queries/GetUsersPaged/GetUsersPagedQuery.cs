using CorpTemplate.Application.Common.Messaging;
using CorpTemplate.Application.Common.Pagination;
using CorpTemplate.Application.Common.Responses;
using CorpTemplate.Application.Users.DTOs;

namespace CorpTemplate.Application.Users.Queries.GetUsersPaged;

public sealed class GetUsersPagedQuery : PageRequest, IQuery<PagedResult<UserDto>>
{
}
