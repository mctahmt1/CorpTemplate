using CorpTemplate.Domain.Interfaces.Repositories;
using CorpTemplate.Domain.Interfaces.UnitOfWork;
using MediatR;

namespace CorpTemplate.Application.AdminUsers.Commands.DeleteAdminUser;

public sealed class DeleteAdminUserCommandHandler : IRequestHandler<DeleteAdminUserCommand, bool>
{
    private readonly IUserRepository _userRepository;
    private readonly IUnitOfWork _unitOfWork;

    public DeleteAdminUserCommandHandler(IUserRepository userRepository, IUnitOfWork unitOfWork)
    {
        _userRepository = userRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<bool> Handle(DeleteAdminUserCommand request, CancellationToken cancellationToken)
    {
        var user = await _userRepository.GetByIdAsync(request.Id, cancellationToken)
            ?? throw new KeyNotFoundException("Users.NotFound");

        _userRepository.Remove(user);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return true;
    }
}
