using CorpTemplate.Application.Auth.DTOs;
using CorpTemplate.Domain.Interfaces.Repositories;
using CorpTemplate.Domain.Interfaces.Security;
using CorpTemplate.Domain.Interfaces.UnitOfWork;
using MediatR;

namespace CorpTemplate.Application.Auth.Commands.Login;

public sealed class LoginCommandHandler : IRequestHandler<LoginCommand, AuthTokensDto>
{
    private readonly IUserRepository _userRepository;
    private readonly IRefreshTokenRepository _refreshTokenRepository;
    private readonly IPasswordHasher _passwordHasher;
    private readonly ITokenService _tokenService;
    private readonly IUnitOfWork _unitOfWork;

    public LoginCommandHandler(
        IUserRepository userRepository,
        IRefreshTokenRepository refreshTokenRepository,
        IPasswordHasher passwordHasher,
        ITokenService tokenService,
        IUnitOfWork unitOfWork)
    {
        _userRepository = userRepository;
        _refreshTokenRepository = refreshTokenRepository;
        _passwordHasher = passwordHasher;
        _tokenService = tokenService;
        _unitOfWork = unitOfWork;
    }

    public async Task<AuthTokensDto> Handle(LoginCommand request, CancellationToken cancellationToken)
    {
        var normalizedEmail = request.Email.Trim().ToLowerInvariant();
        var user = await _userRepository.GetByEmailAsync(normalizedEmail, cancellationToken);
        if (user is null || !_passwordHasher.Verify(request.Password, user.PasswordHash) || !user.IsActive)
        {
            throw new UnauthorizedAccessException("Auth.InvalidCredentials");
        }

        var loadedUser = await _userRepository.GetByIdWithRolesAsync(user.Id, cancellationToken) ?? user;

        var roles = loadedUser.UserRoles.Select(x => x.Role.Name).Distinct().ToArray();
        var permissions = loadedUser.UserRoles
            .SelectMany(x => x.Role.RolePermissions)
            .Select(x => x.Permission.Code)
            .Distinct()
            .ToArray();

        var accessToken = _tokenService.GenerateAccessToken(loadedUser, roles, permissions);

        var refreshToken = _tokenService.GenerateRefreshToken(loadedUser.Id);
        await _refreshTokenRepository.AddAsync(refreshToken, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return new AuthTokensDto(
            accessToken,
            refreshToken.Token,
            _tokenService.GetAccessTokenExpiresAt(),
            refreshToken.ExpiresAt);
    }
}
