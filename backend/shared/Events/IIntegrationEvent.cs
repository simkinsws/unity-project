namespace ProjectEclipse.Events;

/// <summary>Contract for events published across service boundaries.</summary>
public interface IIntegrationEvent
{
    Guid EventId { get; }
    DateTimeOffset OccurredAt { get; }
    string EventType { get; }
}
