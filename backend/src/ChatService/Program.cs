using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using ProjectEclipse.ChatService.Hubs;
using ProjectEclipse.Infrastructure.Logging;
using ProjectEclipse.Infrastructure.Telemetry;
using Serilog;

const string ServiceName = "ChatService";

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

// JWT bearer authentication. Secrets are placeholders for Sprint 001.
var jwtSection = builder.Configuration.GetSection("Jwt");
var jwtSecret = jwtSection["SecretKey"] ?? "TODO_REPLACE_WITH_SECRET";
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = jwtSection["Issuer"],
            ValidAudience = jwtSection["Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSecret))
        };
    });
builder.Services.AddAuthorization();

// Permissive CORS for local development only.
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
        policy.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod());
});

// Health checks: liveness plus PostgreSQL and Redis readiness.
var dbConnection = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? "Host=localhost;Database=eclipse;Username=eclipse;Password=eclipse_dev";
var redisConnection = builder.Configuration.GetSection("Redis")["ConnectionString"]
    ?? "localhost:6379";
builder.Services.AddHealthChecks()
    .AddCheck("self", () => HealthCheckResult.Healthy())
    .AddNpgSql(dbConnection, name: "postgres")
    .AddRedis(redisConnection, name: "redis");

builder.Services.AddSignalR();

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();
app.UseCors("AllowAll");
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.MapHealthChecks("/health");

app.MapHub<ChatHub>("/hubs/chat");

app.Run();

/// <summary>Exposed for integration testing via WebApplicationFactory.</summary>
public partial class Program { }
