using CorpTemplate.Application.Common.Messaging;

namespace CorpTemplate.Application.Auth.Commands.Logout;

public sealed record LogoutCommand(string RefreshToken) : ICommand<bool>;
