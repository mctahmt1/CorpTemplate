using CorpTemplate.Application.Auth.DTOs;
using CorpTemplate.Application.Common.Messaging;

namespace CorpTemplate.Application.Auth.Commands.Refresh;

public sealed record RefreshTokenCommand(string RefreshToken) : ICommand<AuthTokensDto>;
