using CorpTemplate.Application.Common.Messaging;
using CorpTemplate.Application.Users.DTOs;

namespace CorpTemplate.Application.Users.Queries.GetUserById;

public sealed record GetUserByIdQuery : IQuery<UserDto>
{
    public Guid Id { get; init; }
}
