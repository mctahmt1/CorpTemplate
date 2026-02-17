using CorpTemplate.Application.Common.Messaging;

namespace CorpTemplate.Application.Auth.Commands.ForgotPassword;

public sealed record ForgotPasswordCommand(string Email) : ICommand<bool>;
