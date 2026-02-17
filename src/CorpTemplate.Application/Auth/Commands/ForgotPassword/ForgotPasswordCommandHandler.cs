using CorpTemplate.Domain.Interfaces.Communication;
using CorpTemplate.Domain.Interfaces.Repositories;
using CorpTemplate.Domain.Interfaces.Security;
using CorpTemplate.Domain.Interfaces.UnitOfWork;
using CorpTemplate.Domain.Models;
using MediatR;
using Microsoft.Extensions.Logging;

namespace CorpTemplate.Application.Auth.Commands.ForgotPassword;

public sealed class ForgotPasswordCommandHandler : IRequestHandler<ForgotPasswordCommand, bool>
{
    private readonly IUserRepository _userRepository;
    private readonly IPasswordResetTokenRepository _passwordResetTokenRepository;
    private readonly IPasswordResetTokenService _passwordResetTokenService;
    private readonly IPasswordResetLinkBuilder _passwordResetLinkBuilder;
    private readonly IEmailTemplateRenderer _emailTemplateRenderer;
    private readonly IEmailSender _emailSender;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<ForgotPasswordCommandHandler> _logger;

    public ForgotPasswordCommandHandler(
        IUserRepository userRepository,
        IPasswordResetTokenRepository passwordResetTokenRepository,
        IPasswordResetTokenService passwordResetTokenService,
        IPasswordResetLinkBuilder passwordResetLinkBuilder,
        IEmailTemplateRenderer emailTemplateRenderer,
        IEmailSender emailSender,
        IUnitOfWork unitOfWork,
        ILogger<ForgotPasswordCommandHandler> logger)
    {
        _userRepository = userRepository;
        _passwordResetTokenRepository = passwordResetTokenRepository;
        _passwordResetTokenService = passwordResetTokenService;
        _passwordResetLinkBuilder = passwordResetLinkBuilder;
        _emailTemplateRenderer = emailTemplateRenderer;
        _emailSender = emailSender;
        _unitOfWork = unitOfWork;
        _logger = logger;
    }

    public async Task<bool> Handle(ForgotPasswordCommand request, CancellationToken cancellationToken)
    {
        var normalizedEmail = request.Email.Trim().ToLowerInvariant();
        var user = await _userRepository.GetByEmailAsync(normalizedEmail, cancellationToken);
        if (user is null || !user.IsActive)
        {
            return true;
        }

        var windowStart = DateTimeOffset.UtcNow.Subtract(_passwordResetTokenService.GetMinRequestInterval());
        var hasRecentRequest = await _passwordResetTokenRepository.HasRecentActiveRequestAsync(
            user.Id,
            windowStart,
            cancellationToken);

        if (hasRecentRequest)
        {
            _logger.LogWarning("Forgot password request throttled for {Email}", normalizedEmail);
            return true;
        }

        var rawToken = _passwordResetTokenService.GenerateToken();
        var tokenHash = _passwordResetTokenService.HashToken(rawToken);
        var expiresAt = _passwordResetTokenService.GetExpiresAt();

        await _passwordResetTokenRepository.AddAsync(new Domain.Entities.PasswordResetToken
        {
            UserId = user.Id,
            TokenHash = tokenHash,
            CreatedAt = DateTimeOffset.UtcNow,
            ExpiresAt = expiresAt
        }, cancellationToken);

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        try
        {
            var resetUrl = _passwordResetLinkBuilder.Build(normalizedEmail, rawToken);
            var html = await _emailTemplateRenderer.RenderAsync(
                "password-reset.html",
                new Dictionary<string, string>(StringComparer.Ordinal)
                {
                    ["AppName"] = _passwordResetTokenService.GetAppName(),
                    ["UserEmail"] = normalizedEmail,
                    ["ResetUrl"] = resetUrl,
                    ["Year"] = DateTime.UtcNow.Year.ToString()
                },
                cancellationToken);

            await _emailSender.SendAsync(
                new EmailMessage(
                    normalizedEmail,
                    $"{_passwordResetTokenService.GetAppName()} - Password Reset",
                    html,
                    true),
                cancellationToken);
        }
        catch (Exception exception)
        {
            _logger.LogError(exception, "Forgot password email could not be sent for {Email}", normalizedEmail);
        }

        return true;
    }
}
