using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.OpenApi.Models;
using ProjectEclipse.Infrastructure.Logging;
using ProjectEclipse.Infrastructure.Telemetry;
using Serilog;

const string ServiceName = "Gateway";

var builder = WebApplication.CreateBuilder(args);

// Structured logging (Serilog).
Log.Logger = SerilogConfiguration.CreateLogger(builder.Configuration, ServiceName);
builder.Host.UseSerilog();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo { Title = ServiceName, Version = "v1" });
});

// Distributed tracing + metrics.
builder.Services.AddEclipseTelemetry(ServiceName);

// Permissive CORS for local development only.
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
        policy.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod());
});

// YARP reverse proxy, routes loaded from configuration.
builder.Services.AddReverseProxy()
    .LoadFromConfig(builder.Configuration.GetSection("ReverseProxy"));

builder.Services.AddHealthChecks()
    .AddCheck("self", () => HealthCheckResult.Healthy());

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();
app.UseCors("AllowAll");
app.MapControllers();
app.MapReverseProxy();
app.MapHealthChecks("/health");

app.Run();

/// <summary>Exposed for integration testing via WebApplicationFactory.</summary>
public partial class Program { }
