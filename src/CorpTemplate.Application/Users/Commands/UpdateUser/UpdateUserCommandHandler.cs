using CorpTemplate.Application.Users.DTOs;
using CorpTemplate.Domain.Interfaces.Repositories;
using CorpTemplate.Domain.Interfaces.UnitOfWork;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace CorpTemplate.Application.Users.Commands.UpdateUser;

public sealed class UpdateUserCommandHandler : IRequestHandler<UpdateUserCommand, UserDto>
{
    private readonly IManagedUserRepository _managedUserRepository;
    private readonly IUnitOfWork _unitOfWork;

    public UpdateUserCommandHandler(IManagedUserRepository managedUserRepository, IUnitOfWork unitOfWork)
    {
        _managedUserRepository = managedUserRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<UserDto> Handle(UpdateUserCommand request, CancellationToken cancellationToken)
    {
        var user = await _managedUserRepository.GetByIdAsync(request.Id, cancellationToken)
            ?? throw new KeyNotFoundException("Users.NotFound");

        var normalizedEmail = request.Email.Trim().ToLowerInvariant();
        var duplicatedEmail = await _managedUserRepository.Query()
            .AnyAsync(x => x.Email == normalizedEmail && x.Id != request.Id, cancellationToken);

        if (duplicatedEmail)
        {
            throw new InvalidOperationException("Users.EmailAlreadyExists");
        }

        user.Name = request.Name.Trim();
        user.Email = normalizedEmail;
        user.Phone = string.IsNullOrWhiteSpace(request.Phone) ? null : request.Phone.Trim();

        _managedUserRepository.Update(user);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return new UserDto(user.Id, user.Name, user.Email, user.Phone, user.CreatedAt, user.UpdatedAt);
    }
}
