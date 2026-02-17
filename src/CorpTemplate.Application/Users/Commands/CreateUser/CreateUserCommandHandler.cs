using CorpTemplate.Application.Users.DTOs;
using CorpTemplate.Domain.Entities;
using CorpTemplate.Domain.Interfaces.Repositories;
using CorpTemplate.Domain.Interfaces.UnitOfWork;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace CorpTemplate.Application.Users.Commands.CreateUser;

public sealed class CreateUserCommandHandler : IRequestHandler<CreateUserCommand, UserDto>
{
    private readonly IManagedUserRepository _managedUserRepository;
    private readonly IUnitOfWork _unitOfWork;

    public CreateUserCommandHandler(IManagedUserRepository managedUserRepository, IUnitOfWork unitOfWork)
    {
        _managedUserRepository = managedUserRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<UserDto> Handle(CreateUserCommand request, CancellationToken cancellationToken)
    {
        var normalizedEmail = request.Email.Trim().ToLowerInvariant();
        var exists = await _managedUserRepository.Query().AnyAsync(x => x.Email == normalizedEmail, cancellationToken);
        if (exists)
        {
            throw new InvalidOperationException("Users.EmailAlreadyExists");
        }

        var user = new ManagedUser
        {
            Name = request.Name.Trim(),
            Email = normalizedEmail,
            Phone = string.IsNullOrWhiteSpace(request.Phone) ? null : request.Phone.Trim()
        };

        await _managedUserRepository.AddAsync(user, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return new UserDto(user.Id, user.Name, user.Email, user.Phone, user.CreatedAt, user.UpdatedAt);
    }
}
