namespace ProjectEclipse.Events;

/// <summary>Handles a single integration-event type.</summary>
public interface IEventHandler<in TEvent> where TEvent : IIntegrationEvent
{
    Task HandleAsync(TEvent integrationEvent, CancellationToken cancellationToken = default);
}
