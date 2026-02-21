using CorpTemplate.Application.AdminUsers.DTOs;
using CorpTemplate.Domain.Interfaces.Repositories;
using MediatR;

namespace CorpTemplate.Application.AdminUsers.Queries.GetAdminUserById;

public sealed class GetAdminUserByIdQueryHandler : IRequestHandler<GetAdminUserByIdQuery, AdminUserDto>
{
    private readonly IUserRepository _userRepository;

    public GetAdminUserByIdQueryHandler(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    public async Task<AdminUserDto> Handle(GetAdminUserByIdQuery request, CancellationToken cancellationToken)
    {
        var user = await _userRepository.GetByIdWithRolesAsync(request.Id, cancellationToken)
            ?? throw new KeyNotFoundException("Users.NotFound");

        return new AdminUserDto(
            user.Id,
            user.Email,
            user.DisplayName,
            user.IsActive,
            user.UserRoles.Select(x => x.Role.Name).Distinct().ToArray(),
            user.CreatedAt,
            user.UpdatedAt);
    }
}
