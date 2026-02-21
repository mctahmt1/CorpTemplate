using CorpTemplate.Application.AdminUsers.DTOs;
using CorpTemplate.Domain.Interfaces.Repositories;
using CorpTemplate.Domain.Interfaces.Security;
using CorpTemplate.Domain.Interfaces.UnitOfWork;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace CorpTemplate.Application.AdminUsers.Commands.UpdateAdminUser;

public sealed class UpdateAdminUserCommandHandler : IRequestHandler<UpdateAdminUserCommand, AdminUserDto>
{
    private readonly IUserRepository _userRepository;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IUnitOfWork _unitOfWork;

    public UpdateAdminUserCommandHandler(
        IUserRepository userRepository,
        IPasswordHasher passwordHasher,
        IUnitOfWork unitOfWork)
    {
        _userRepository = userRepository;
        _passwordHasher = passwordHasher;
        _unitOfWork = unitOfWork;
    }

    public async Task<AdminUserDto> Handle(UpdateAdminUserCommand request, CancellationToken cancellationToken)
    {
        var user = await _userRepository.GetByIdWithRolesAsync(request.Id, cancellationToken)
            ?? throw new KeyNotFoundException("Users.NotFound");

        var normalizedEmail = request.Email.Trim().ToLowerInvariant();
        var duplicatedEmail = await _userRepository.Query()
            .AnyAsync(x => x.Id != request.Id && x.Email == normalizedEmail, cancellationToken);

        if (duplicatedEmail)
        {
            throw new InvalidOperationException("Auth.EmailAlreadyExists");
        }

        user.Email = normalizedEmail;
        user.DisplayName = request.DisplayName.Trim();
        user.IsActive = request.IsActive;

        if (!string.IsNullOrWhiteSpace(request.Password))
        {
            user.PasswordHash = _passwordHasher.Hash(request.Password.Trim());
        }

        if (!string.IsNullOrWhiteSpace(request.Role))
        {
            var role = await _userRepository.GetRoleByNameAsync(request.Role.Trim(), cancellationToken);
            if (role is null)
            {
                throw new InvalidOperationException("Auth.RoleNotFound");
            }

            var currentRoleIds = user.UserRoles.Select(x => x.RoleId).ToHashSet();
            if (!(currentRoleIds.Count == 1 && currentRoleIds.Contains(role.Id)))
            {
                user.UserRoles.Clear();
                user.UserRoles.Add(new Domain.Entities.UserRole
                {
                    UserId = user.Id,
                    RoleId = role.Id,
                    Role = role
                });
            }
        }

        _userRepository.Update(user);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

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
