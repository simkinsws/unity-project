using Microsoft.Extensions.DependencyInjection;

namespace ProjectEclipse.Infrastructure.Http;

/// <summary>
/// Placeholder for shared typed/named HttpClient registrations.
/// TODO Sprint 002: configure resilient service-to-service HttpClients
/// (timeouts, retries, circuit breakers) once inter-service calls are defined.
/// </summary>
public static class HttpClientConfiguration
{
    public static IServiceCollection AddEclipseHttpClients(this IServiceCollection services)
    {
        // TODO Sprint 002: register named HttpClients for downstream services.
        return services;
    }
}
