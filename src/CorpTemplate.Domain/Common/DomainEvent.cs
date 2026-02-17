namespace CorpTemplate.Domain.Common;

public abstract record DomainEvent(Guid Id, DateTimeOffset OccurredOn);
