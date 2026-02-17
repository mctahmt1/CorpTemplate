using CorpTemplate.Domain.Interfaces.Repositories;
using CorpTemplate.Domain.Interfaces.UnitOfWork;
using MediatR;

namespace CorpTemplate.Application.Users.Commands.DeleteUser;

public sealed class DeleteUserCommandHandler : IRequestHandler<DeleteUserCommand, bool>
{
    private readonly IManagedUserRepository _managedUserRepository;
    private readonly IUnitOfWork _unitOfWork;

    public DeleteUserCommandHandler(IManagedUserRepository managedUserRepository, IUnitOfWork unitOfWork)
    {
        _managedUserRepository = managedUserRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<bool> Handle(DeleteUserCommand request, CancellationToken cancellationToken)
    {
        var user = await _managedUserRepository.GetByIdAsync(request.Id, cancellationToken)
            ?? throw new KeyNotFoundException("Users.NotFound");

        _managedUserRepository.Remove(user);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return true;
    }
}
