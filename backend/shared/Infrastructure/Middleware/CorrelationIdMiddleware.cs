using System.Diagnostics;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Serilog.Context;

namespace ProjectEclipse.Infrastructure.Middleware
{
    /// <summary>
    /// Ensures each request has a correlation id available via the X-Correlation-ID header and as a Serilog property.
    /// </summary>
    public class CorrelationIdMiddleware
    {
        private readonly RequestDelegate _next;
        private const string HeaderName = "X-Correlation-ID";

        public CorrelationIdMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            // Try to get correlation id from incoming header; if not present, create one.
            var correlationId = context.Request.Headers.ContainsKey(HeaderName)
                ? context.Request.Headers[HeaderName].ToString()
                : Activity.Current?.Id ?? System.Guid.NewGuid().ToString();

            // Expose to response headers
            context.Response.OnStarting(() =>
            {
                if (!context.Response.Headers.ContainsKey(HeaderName))
                {
                    context.Response.Headers.Add(HeaderName, correlationId);
                }
                return Task.CompletedTask;
            });

            // Push to Serilog context so logs include it.
            using (LogContext.PushProperty("CorrelationId", correlationId))
            {
                // Also make it available to downstream code
                context.Items[HeaderName] = correlationId;
                await _next(context).ConfigureAwait(false);
            }
        }
    }
}
