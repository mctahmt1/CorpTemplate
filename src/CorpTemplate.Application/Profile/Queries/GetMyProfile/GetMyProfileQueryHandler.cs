using CorpTemplate.Application.Profile.DTOs;
using CorpTemplate.Domain.Interfaces.Repositories;
using CorpTemplate.Domain.Interfaces.Security;
using MediatR;

namespace CorpTemplate.Application.Profile.Queries.GetMyProfile;

public sealed class GetMyProfileQueryHandler : IRequestHandler<GetMyProfileQuery, MyProfileDto>
{
    private readonly ICurrentUser _currentUser;
    private readonly IUserRepository _userRepository;

    public GetMyProfileQueryHandler(ICurrentUser currentUser, IUserRepository userRepository)
    {
        _currentUser = currentUser;
        _userRepository = userRepository;
    }

    public async Task<MyProfileDto> Handle(GetMyProfileQuery request, CancellationToken cancellationToken)
    {
        if (!_currentUser.IsAuthenticated || !_currentUser.UserId.HasValue)
        {
            throw new UnauthorizedAccessException("Auth.InvalidCredentials");
        }

        var user = await _userRepository.GetByIdWithRolesAsync(_currentUser.UserId.Value, cancellationToken);
        if (user is null)
        {
            throw new KeyNotFoundException("Profile.NotFound");
        }

        var roles = user.UserRoles.Select(x => x.Role.Name).Distinct().ToArray();

        return new MyProfileDto(
            user.Id,
            user.Email,
            user.DisplayName,
            user.IsActive,
            roles,
            user.CreatedAt,
            user.UpdatedAt);
    }
}
