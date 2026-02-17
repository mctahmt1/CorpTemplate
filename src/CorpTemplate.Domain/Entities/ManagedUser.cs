using CorpTemplate.Domain.Common;

namespace CorpTemplate.Domain.Entities;

public sealed class ManagedUser : AuditableEntity
{
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? Phone { get; set; }
}
