namespace CorpTemplate.Application.Profile.DTOs;

public sealed record MyProfileDto(
    Guid Id,
    string Email,
    string DisplayName,
    bool IsActive,
    IReadOnlyCollection<string> Roles,
    DateTimeOffset CreatedAt,
    DateTimeOffset UpdatedAt);
