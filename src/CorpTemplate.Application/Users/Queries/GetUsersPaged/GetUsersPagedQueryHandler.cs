using CorpTemplate.Application.Common.Responses;
using CorpTemplate.Application.Users.DTOs;
using CorpTemplate.Domain.Interfaces.Repositories;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace CorpTemplate.Application.Users.Queries.GetUsersPaged;

public sealed class GetUsersPagedQueryHandler : IRequestHandler<GetUsersPagedQuery, PagedResult<UserDto>>
{
    private readonly IManagedUserRepository _managedUserRepository;

    public GetUsersPagedQueryHandler(IManagedUserRepository managedUserRepository)
    {
        _managedUserRepository = managedUserRepository;
    }

    public async Task<PagedResult<UserDto>> Handle(GetUsersPagedQuery request, CancellationToken cancellationToken)
    {
        var query = _managedUserRepository.Query();

        query = request.Sort?.ToLowerInvariant() switch
        {
            "name_desc" => query.OrderByDescending(x => x.Name),
            "email" => query.OrderBy(x => x.Email),
            "email_desc" => query.OrderByDescending(x => x.Email),
            _ => query.OrderBy(x => x.Name)
        };

        var totalCount = await query.CountAsync(cancellationToken);

        var items = await query
            .Skip((request.Page - 1) * request.PageSize)
            .Take(request.PageSize)
            .Select(x => new UserDto(x.Id, x.Name, x.Email, x.Phone, x.CreatedAt, x.UpdatedAt))
            .ToListAsync(cancellationToken);

        return new PagedResult<UserDto>
        {
            Items = items,
            TotalCount = totalCount,
            Page = request.Page,
            PageSize = request.PageSize
        };
    }
}
