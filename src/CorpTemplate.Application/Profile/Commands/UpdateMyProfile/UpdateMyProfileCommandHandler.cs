using CorpTemplate.Application.Profile.DTOs;
using CorpTemplate.Domain.Interfaces.Repositories;
using CorpTemplate.Domain.Interfaces.Security;
using CorpTemplate.Domain.Interfaces.UnitOfWork;
using MediatR;

namespace CorpTemplate.Application.Profile.Commands.UpdateMyProfile;

public sealed class UpdateMyProfileCommandHandler : IRequestHandler<UpdateMyProfileCommand, MyProfileDto>
{
    private readonly ICurrentUser _currentUser;
    private readonly IUserRepository _userRepository;
    private readonly IUnitOfWork _unitOfWork;

    public UpdateMyProfileCommandHandler(ICurrentUser currentUser, IUserRepository userRepository, IUnitOfWork unitOfWork)
    {
        _currentUser = currentUser;
        _userRepository = userRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<MyProfileDto> Handle(UpdateMyProfileCommand request, CancellationToken cancellationToken)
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

        user.DisplayName = request.DisplayName.Trim();
        _userRepository.Update(user);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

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
