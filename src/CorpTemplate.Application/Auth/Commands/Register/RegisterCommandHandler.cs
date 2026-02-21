using CorpTemplate.Application.Auth.DTOs;
using CorpTemplate.Domain.Authorization;
using CorpTemplate.Domain.Entities;
using CorpTemplate.Domain.Interfaces.Repositories;
using CorpTemplate.Domain.Interfaces.Security;
using CorpTemplate.Domain.Interfaces.UnitOfWork;
using MediatR;

namespace CorpTemplate.Application.Auth.Commands.Register;

public sealed class RegisterCommandHandler : IRequestHandler<RegisterCommand, AuthTokensDto>
{
    private readonly IUserRepository _userRepository;
    private readonly IRefreshTokenRepository _refreshTokenRepository;
    private readonly IPasswordHasher _passwordHasher;
    private readonly ITokenService _tokenService;
    private readonly IUnitOfWork _unitOfWork;

    public RegisterCommandHandler(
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

    public async Task<AuthTokensDto> Handle(RegisterCommand request, CancellationToken cancellationToken)
    {
        var normalizedEmail = request.Email.Trim().ToLowerInvariant();
        var existingUser = await _userRepository.GetByEmailAsync(normalizedEmail, cancellationToken);
        if (existingUser is not null)
        {
            throw new InvalidOperationException("Auth.EmailAlreadyExists");
        }

        var user = new User
        {
            Email = normalizedEmail,
            DisplayName = BuildDisplayNameFromEmail(normalizedEmail),
            PasswordHash = _passwordHasher.Hash(request.Password),
            IsActive = true
        };

        var targetRoleName = string.IsNullOrWhiteSpace(request.Role)
            ? RoleNames.User
            : request.Role.Trim();

        var defaultRole = await _userRepository.GetRoleByNameAsync(targetRoleName, cancellationToken);
        if (defaultRole is null)
        {
            throw new InvalidOperationException("Auth.RoleNotFound");
        }

        user.UserRoles.Add(new UserRole
        {
            UserId = user.Id,
            RoleId = defaultRole.Id,
            Role = defaultRole
        });

        await _userRepository.AddAsync(user, cancellationToken);

        var refreshToken = _tokenService.GenerateRefreshToken(user.Id);
        await _refreshTokenRepository.AddAsync(refreshToken, cancellationToken);

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        var permissionCodes = user.UserRoles
            .SelectMany(x => x.Role.RolePermissions)
            .Select(x => x.Permission.Code)
            .Distinct()
            .ToArray();

        var roleNames = user.UserRoles.Select(x => x.Role.Name).Distinct().ToArray();
        var accessToken = _tokenService.GenerateAccessToken(user, roleNames, permissionCodes);

        return new AuthTokensDto(
            accessToken,
            refreshToken.Token,
            _tokenService.GetAccessTokenExpiresAt(),
            refreshToken.ExpiresAt);
    }

    private static string BuildDisplayNameFromEmail(string email)
    {
        var localPart = email.Split('@', StringSplitOptions.RemoveEmptyEntries).FirstOrDefault();
        if (string.IsNullOrWhiteSpace(localPart))
        {
            return "User";
        }

        var tokens = localPart
            .Replace('.', ' ')
            .Replace('_', ' ')
            .Replace('-', ' ')
            .Split(' ', StringSplitOptions.RemoveEmptyEntries);

        if (tokens.Length == 0)
        {
            return "User";
        }

        return string.Join(" ", tokens.Select(token =>
            char.ToUpperInvariant(token[0]) + token[1..].ToLowerInvariant()));
    }
}
