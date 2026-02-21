using CorpTemplate.Application.Auth.DTOs;
using CorpTemplate.Application.Common.Messaging;

namespace CorpTemplate.Application.Auth.Commands.Register;

public sealed record RegisterCommand(string Email, string Password, string? Role = null) : ICommand<AuthTokensDto>;
