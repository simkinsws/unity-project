diff --git a/backend/src/Gateway/Program.cs b/backend/src/Gateway/Program.cs
index 0000000..0000000 100644
--- a/backend/src/Gateway/Program.cs
+++ b/backend/src/Gateway/Program.cs
@@
 using Microsoft.Extensions.Diagnostics.HealthChecks;
 using Microsoft.OpenApi.Models;
 using ProjectEclipse.Infrastructure.Logging;
 using ProjectEclipse.Infrastructure.Telemetry;
 using Serilog;
+using ProjectEclipse.Infrastructure.Middleware;
+using Microsoft.AspNetCore.Diagnostics.HealthChecks;
+using System.Text.Json;
+using System.Linq;
@@
 var builder = WebApplication.CreateBuilder(args);
@@
 builder.Services.AddHealthChecks()
     .AddCheck("self", () => HealthCheckResult.Healthy());
+
+// API versioning
+builder.Services.AddApiVersioning(options =>
+{
+    options.AssumeDefaultVersionWhenUnspecified = true;
+    options.ReportApiVersions = true;
+});
@@
 var app = builder.Build();
 
 app.UseSwagger();
 app.UseSwaggerUI();
 app.UseCors("AllowAll");
+// Correlation id must be very early in the pipeline.
+app.UseMiddleware<CorrelationIdMiddleware>();
+// Global exception handler
+app.UseMiddleware<ExceptionHandlingMiddleware>();
 app.MapControllers();
 app.MapReverseProxy();
-app.MapHealthChecks("/health");
+app.MapHealthChecks("/health", new HealthCheckOptions
+{
+    ResponseWriter = async (context, report) =>
+    {
+        context.Response.ContentType = "application/json";
+        var result = new
+        {
+            status = report.Status.ToString(),
+            total = report.Entries.Count,
+            checks = report.Entries.Select(e => new { key = e.Key, status = e.Value.Status.ToString(), description = e.Value.Description }),
+            correlationId = context.Response.Headers["X-Correlation-ID"].FirstOrDefault()
+        };
+        await context.Response.WriteAsync(JsonSerializer.Serialize(result));
+    }
+});
 
 app.Run();
