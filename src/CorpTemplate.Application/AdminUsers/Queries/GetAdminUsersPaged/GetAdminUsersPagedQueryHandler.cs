using CorpTemplate.Application.AdminUsers.DTOs;
using CorpTemplate.Application.Common.Responses;
using CorpTemplate.Domain.Interfaces.Repositories;
using CorpTemplate.Domain.Interfaces.Security;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace CorpTemplate.Application.AdminUsers.Queries.GetAdminUsersPaged;

public sealed class GetAdminUsersPagedQueryHandler : IRequestHandler<GetAdminUsersPagedQuery, PagedResult<AdminUserDto>>
{
    private readonly IUserRepository _userRepository;
    private readonly ICurrentUser _currentUser;

    public GetAdminUsersPagedQueryHandler(IUserRepository userRepository, ICurrentUser currentUser)
    {
        _userRepository = userRepository;
        _currentUser = currentUser;
    }

    public async Task<PagedResult<AdminUserDto>> Handle(GetAdminUsersPagedQuery request, CancellationToken cancellationToken)
    {
        var query = _userRepository.Query()
            .Include(x => x.UserRoles)
            .ThenInclude(x => x.Role)
            .AsQueryable();

        if (_currentUser.UserId.HasValue)
        {
            query = query.Where(x => x.Id != _currentUser.UserId.Value);
        }

        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var search = request.Search.Trim().ToLowerInvariant();
            query = query.Where(x =>
                x.Email.ToLower().Contains(search) ||
                x.DisplayName.ToLower().Contains(search) ||
                x.UserRoles.Any(r => r.Role.Name.ToLower().Contains(search)));
        }

        query = request.Sort?.ToLowerInvariant() switch
        {
            "name" => query.OrderBy(x => x.DisplayName),
            "name_desc" => query.OrderByDescending(x => x.DisplayName),
            "email" => query.OrderBy(x => x.Email),
            "email_desc" => query.OrderByDescending(x => x.Email),
            "createdat" => query.OrderBy(x => x.CreatedAt),
            "createdat_desc" => query.OrderByDescending(x => x.CreatedAt),
            _ => query.OrderByDescending(x => x.CreatedAt)
        };

        var totalCount = await query.CountAsync(cancellationToken);

        var items = await query
            .Skip((request.Page - 1) * request.PageSize)
            .Take(request.PageSize)
            .Select(x => new AdminUserDto(
                x.Id,
                x.Email,
                x.DisplayName,
                x.IsActive,
                x.UserRoles.Select(r => r.Role.Name).Distinct().ToArray(),
                x.CreatedAt,
                x.UpdatedAt))
            .ToListAsync(cancellationToken);

        return new PagedResult<AdminUserDto>
        {
            Items = items,
            TotalCount = totalCount,
            Page = request.Page,
            PageSize = request.PageSize
        };
    }
}
