using CorpTemplate.Application.Common.Messaging;

namespace CorpTemplate.Application.Auth.Commands.ResetPassword;

public sealed record ResetPasswordCommand(
    string Email,
    string Token,
    string NewPassword,
    string ConfirmNewPassword) : ICommand<bool>;
