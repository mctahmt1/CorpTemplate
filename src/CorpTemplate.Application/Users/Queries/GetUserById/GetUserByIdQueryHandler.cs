using CorpTemplate.Application.Users.DTOs;
using CorpTemplate.Domain.Interfaces.Repositories;
using MediatR;

namespace CorpTemplate.Application.Users.Queries.GetUserById;

public sealed class GetUserByIdQueryHandler : IRequestHandler<GetUserByIdQuery, UserDto>
{
    private readonly IUserRepository _userRepository;

    public GetUserByIdQueryHandler(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    public async Task<UserDto> Handle(GetUserByIdQuery request, CancellationToken cancellationToken)
    {
        var user = await _userRepository.GetByIdAsync(request.Id, cancellationToken)
            ?? throw new KeyNotFoundException("Users.NotFound");

        return new UserDto(user.Id, user.DisplayName, user.Email, null, user.CreatedAt, user.UpdatedAt);
    }
}
