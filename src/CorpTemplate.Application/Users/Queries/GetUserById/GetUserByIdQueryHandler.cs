using CorpTemplate.Application.Users.DTOs;
using CorpTemplate.Domain.Interfaces.Repositories;
using MediatR;

namespace CorpTemplate.Application.Users.Queries.GetUserById;

public sealed class GetUserByIdQueryHandler : IRequestHandler<GetUserByIdQuery, UserDto>
{
    private readonly IManagedUserRepository _managedUserRepository;

    public GetUserByIdQueryHandler(IManagedUserRepository managedUserRepository)
    {
        _managedUserRepository = managedUserRepository;
    }

    public async Task<UserDto> Handle(GetUserByIdQuery request, CancellationToken cancellationToken)
    {
        var user = await _managedUserRepository.GetByIdAsync(request.Id, cancellationToken)
            ?? throw new KeyNotFoundException("Users.NotFound");

        return new UserDto(user.Id, user.Name, user.Email, user.Phone, user.CreatedAt, user.UpdatedAt);
    }
}
