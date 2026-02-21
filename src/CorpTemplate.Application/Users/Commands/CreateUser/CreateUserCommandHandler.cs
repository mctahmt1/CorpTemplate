using CorpTemplate.Application.Users.DTOs;
using CorpTemplate.Domain.Authorization;
using CorpTemplate.Domain.Entities;
using CorpTemplate.Domain.Interfaces.Repositories;
using CorpTemplate.Domain.Interfaces.Security;
using CorpTemplate.Domain.Interfaces.UnitOfWork;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography;

namespace CorpTemplate.Application.Users.Commands.CreateUser;

public sealed class CreateUserCommandHandler : IRequestHandler<CreateUserCommand, UserDto>
{
    private readonly IUserRepository _userRepository;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IUnitOfWork _unitOfWork;

    public CreateUserCommandHandler(IUserRepository userRepository, IPasswordHasher passwordHasher, IUnitOfWork unitOfWork)
    {
        _userRepository = userRepository;
        _passwordHasher = passwordHasher;
        _unitOfWork = unitOfWork;
    }

    public async Task<UserDto> Handle(CreateUserCommand request, CancellationToken cancellationToken)
    {
        var normalizedEmail = request.Email.Trim().ToLowerInvariant();
        var exists = await _userRepository.Query().AnyAsync(x => x.Email == normalizedEmail, cancellationToken);
        if (exists)
        {
            throw new InvalidOperationException("Users.EmailAlreadyExists");
        }

        var role = await _userRepository.GetRoleByNameAsync(RoleNames.User, cancellationToken)
            ?? throw new InvalidOperationException("Auth.RoleNotFound");

        var user = new User
        {
            DisplayName = request.Name.Trim(),
            Email = normalizedEmail,
            PasswordHash = _passwordHasher.Hash(CreateTemporaryPassword()),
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

        return new UserDto(user.Id, user.DisplayName, user.Email, null, user.CreatedAt, user.UpdatedAt);
    }

    private static string CreateTemporaryPassword()
    {
        var bytes = RandomNumberGenerator.GetBytes(24);
        return $"Tmp!{Convert.ToBase64String(bytes)}";
    }
}
