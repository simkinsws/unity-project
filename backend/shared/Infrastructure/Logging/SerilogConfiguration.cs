using Microsoft.Extensions.Configuration;
using Serilog;
using Serilog.Events;

namespace ProjectEclipse.Infrastructure.Logging;

/// <summary>Centralised Serilog setup shared by all services.</summary>
public static class SerilogConfiguration
{
    /// <summary>Builds a <see cref="Serilog.ILogger"/> from configuration with sensible defaults.</summary>
    public static ILogger CreateLogger(IConfiguration configuration, string serviceName)
    {
        return new LoggerConfiguration()
            .MinimumLevel.Information()
            .MinimumLevel.Override("Microsoft", LogEventLevel.Warning)
            .Enrich.FromLogContext()
            .Enrich.WithProperty("Service", serviceName)
            .ReadFrom.Configuration(configuration)
            .WriteTo.Console()
            .WriteTo.File($"logs/{serviceName}-.log", rollingInterval: RollingInterval.Day)
            .CreateLogger();
    }
}
