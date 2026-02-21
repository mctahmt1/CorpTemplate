using CorpTemplate.Application.Users.DTOs;
using CorpTemplate.Domain.Interfaces.Repositories;
using CorpTemplate.Domain.Interfaces.UnitOfWork;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace CorpTemplate.Application.Users.Commands.UpdateUser;

public sealed class UpdateUserCommandHandler : IRequestHandler<UpdateUserCommand, UserDto>
{
    private readonly IUserRepository _userRepository;
    private readonly IUnitOfWork _unitOfWork;

    public UpdateUserCommandHandler(IUserRepository userRepository, IUnitOfWork unitOfWork)
    {
        _userRepository = userRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<UserDto> Handle(UpdateUserCommand request, CancellationToken cancellationToken)
    {
        var user = await _userRepository.GetByIdAsync(request.Id, cancellationToken)
            ?? throw new KeyNotFoundException("Users.NotFound");

        var normalizedEmail = request.Email.Trim().ToLowerInvariant();
        var duplicatedEmail = await _userRepository.Query()
            .AnyAsync(x => x.Email == normalizedEmail && x.Id != request.Id, cancellationToken);

        if (duplicatedEmail)
        {
            throw new InvalidOperationException("Users.EmailAlreadyExists");
        }

        user.DisplayName = request.Name.Trim();
        user.Email = normalizedEmail;

        _userRepository.Update(user);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return new UserDto(user.Id, user.DisplayName, user.Email, null, user.CreatedAt, user.UpdatedAt);
    }
}
