using Microsoft.Extensions.DependencyInjection;

namespace ProjectEclipse.Messaging;

/// <summary>
/// Placeholder MassTransit registration.
///
/// TODO Sprint 002: confirm the message broker. RabbitMQ is wired as a package
/// dependency for now, but the transport (RabbitMQ vs. Azure Service Bus vs.
/// in-memory) has not been finalised for Project Eclipse. Once decided, replace
/// this stub with the concrete <c>AddMassTransit(...)</c> configuration.
/// </summary>
public static class MessageBusConfiguration
{
    public static IServiceCollection AddEclipseMessaging(this IServiceCollection services)
    {
        // TODO Sprint 002: configure MassTransit with the chosen transport, e.g.:
        //   services.AddMassTransit(x => x.UsingRabbitMq(...));
        return services;
    }
}
