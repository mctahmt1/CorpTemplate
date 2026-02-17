namespace CorpTemplate.Application.Users.DTOs;

public sealed record UserDto(
    Guid Id,
    string Name,
    string Email,
    string? Phone,
    DateTimeOffset CreatedAt,
    DateTimeOffset UpdatedAt);
