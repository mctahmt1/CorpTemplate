using CorpTemplate.Application.AdminUsers.DTOs;
using CorpTemplate.Domain.Entities;
using CorpTemplate.Domain.Interfaces.Repositories;
using CorpTemplate.Domain.Interfaces.Security;
using CorpTemplate.Domain.Interfaces.UnitOfWork;
using MediatR;

namespace CorpTemplate.Application.AdminUsers.Commands.CreateAdminUser;

public sealed class CreateAdminUserCommandHandler : IRequestHandler<CreateAdminUserCommand, AdminUserDto>
{
    private readonly IUserRepository _userRepository;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IUnitOfWork _unitOfWork;

    public CreateAdminUserCommandHandler(
        IUserRepository userRepository,
        IPasswordHasher passwordHasher,
        IUnitOfWork unitOfWork)
    {
        _userRepository = userRepository;
        _passwordHasher = passwordHasher;
        _unitOfWork = unitOfWork;
    }

    public async Task<AdminUserDto> Handle(CreateAdminUserCommand request, CancellationToken cancellationToken)
    {
        var normalizedEmail = request.Email.Trim().ToLowerInvariant();
        var existingUser = await _userRepository.GetByEmailAsync(normalizedEmail, cancellationToken);
        if (existingUser is not null)
        {
            throw new InvalidOperationException("Auth.EmailAlreadyExists");
        }

        var role = await _userRepository.GetRoleByNameAsync(request.Role.Trim(), cancellationToken);
        if (role is null)
        {
            throw new InvalidOperationException("Auth.RoleNotFound");
        }

        var user = new User
        {
            Email = normalizedEmail,
            DisplayName = request.DisplayName.Trim(),
            PasswordHash = _passwordHasher.Hash(request.Password),
            IsActive = true
        };

        user.UserRoles.Add(new UserRole
        {
            UserId = user.Id,
            RoleId = role.Id,
            Role = role
        });

        await _userRepository.AddAsync(user, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return new AdminUserDto(
            user.Id,
            user.Email,
            user.DisplayName,
            user.IsActive,
            [role.Name],
            user.CreatedAt,
            user.UpdatedAt);
    }
}
