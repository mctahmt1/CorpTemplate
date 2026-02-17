using CorpTemplate.Domain.Interfaces.Repositories;
using CorpTemplate.Domain.Interfaces.Security;
using CorpTemplate.Domain.Interfaces.UnitOfWork;
using MediatR;

namespace CorpTemplate.Application.Auth.Commands.ResetPassword;

public sealed class ResetPasswordCommandHandler : IRequestHandler<ResetPasswordCommand, bool>
{
    private readonly IUserRepository _userRepository;
    private readonly IPasswordResetTokenRepository _passwordResetTokenRepository;
    private readonly IPasswordResetTokenService _passwordResetTokenService;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IUnitOfWork _unitOfWork;

    public ResetPasswordCommandHandler(
        IUserRepository userRepository,
        IPasswordResetTokenRepository passwordResetTokenRepository,
        IPasswordResetTokenService passwordResetTokenService,
        IPasswordHasher passwordHasher,
        IUnitOfWork unitOfWork)
    {
        _userRepository = userRepository;
        _passwordResetTokenRepository = passwordResetTokenRepository;
        _passwordResetTokenService = passwordResetTokenService;
        _passwordHasher = passwordHasher;
        _unitOfWork = unitOfWork;
    }

    public async Task<bool> Handle(ResetPasswordCommand request, CancellationToken cancellationToken)
    {
        var normalizedEmail = request.Email.Trim().ToLowerInvariant();
        var user = await _userRepository.GetByEmailAsync(normalizedEmail, cancellationToken);
        if (user is null || !user.IsActive)
        {
            throw new UnauthorizedAccessException("Auth.InvalidPasswordResetToken");
        }

        var tokenHash = _passwordResetTokenService.HashToken(request.Token);
        var resetToken = await _passwordResetTokenRepository.GetByUserAndHashAsync(user.Id, tokenHash, cancellationToken);
        if (resetToken is null || !resetToken.IsActive)
        {
            throw new UnauthorizedAccessException("Auth.InvalidPasswordResetToken");
        }

        user.PasswordHash = _passwordHasher.Hash(request.NewPassword);
        resetToken.UsedAt = DateTimeOffset.UtcNow;

        _userRepository.Update(user);
        _passwordResetTokenRepository.Update(resetToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return true;
    }
}
