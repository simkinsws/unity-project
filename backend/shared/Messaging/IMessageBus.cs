namespace ProjectEclipse.Messaging;

/// <summary>Abstraction over the underlying message-broker transport.</summary>
public interface IMessageBus
{
    Task SendAsync<TMessage>(TMessage message, CancellationToken cancellationToken = default)
        where TMessage : class;

    Task PublishAsync<TMessage>(TMessage message, CancellationToken cancellationToken = default)
        where TMessage : class;
}
