using System;
using System.Net;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace ProjectEclipse.Infrastructure.Middleware
{
    public class ExceptionHandlingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ExceptionHandlingMiddleware> _logger;
        private const string CorrelationHeader = "X-Correlation-ID";

        public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context).ConfigureAwait(false);
            }
            catch (Exception ex)
            {
                var correlationId = context.Items.ContainsKey(CorrelationHeader) ? context.Items[CorrelationHeader]?.ToString() : null;
                _logger.LogError(ex, "Unhandled exception (CorrelationId={CorrelationId})", correlationId);

                context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;
                context.Response.ContentType = "application/problem+json";

                var problem = new ProblemDetails
                {
                    Title = "An unexpected error occurred.",
                    Status = context.Response.StatusCode,
                    Detail = ex.Message,
                    Instance = context.Request.Path
                };

                if (!string.IsNullOrEmpty(correlationId))
                {
                    problem.Extensions["correlationId"] = correlationId;
                }

                var options = new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase };
                var json = JsonSerializer.Serialize(problem, options);
                await context.Response.WriteAsync(json).ConfigureAwait(false);
            }
        }
    }
}
