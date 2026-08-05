namespace ProjectEclipse.Events;

/// <summary>Publishes and subscribes to integration events.</summary>
public interface IEventBus
{
    Task PublishAsync<TEvent>(TEvent integrationEvent, CancellationToken cancellationToken = default)
        where TEvent : IIntegrationEvent;

    Task SubscribeAsync<TEvent, THandler>(CancellationToken cancellationToken = default)
        where TEvent : IIntegrationEvent
        where THandler : IEventHandler<TEvent>;
}
