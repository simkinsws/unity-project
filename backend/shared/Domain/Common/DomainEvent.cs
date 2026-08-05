namespace ProjectEclipse.Domain.Common;

/// <summary>Base type for events raised inside the domain.</summary>
public abstract record DomainEvent
{
    public DateTimeOffset OccurredAt { get; init; } = DateTimeOffset.UtcNow;
}
