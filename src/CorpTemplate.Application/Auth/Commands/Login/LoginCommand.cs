using CorpTemplate.Application.Auth.DTOs;
using CorpTemplate.Application.Common.Messaging;

namespace CorpTemplate.Application.Auth.Commands.Login;

public sealed record LoginCommand(string Email, string Password) : ICommand<AuthTokensDto>;
