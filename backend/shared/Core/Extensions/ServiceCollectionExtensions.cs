using Microsoft.Extensions.DependencyInjection;

namespace ProjectEclipse.Core.Extensions;

/// <summary>
/// Placeholder for shared dependency-injection registrations.
/// TODO Sprint 002: register cross-cutting Core services (result mappers, clock, etc.).
/// </summary>
public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddCore(this IServiceCollection services)
    {
        // TODO Sprint 002: add shared Core service registrations here.
        return services;
    }
}
