using CIS.API.Configuration;
using Microsoft.Extensions.Options;
using System.Text.Json;

namespace CIS.API.Middleware
{
    /// <summary>
    /// Middleware that intercepts all requests during maintenance periods.
    /// Behavior is controlled via the Maintenance section in configuration.
    ///
    /// - Enabled=false → passes through normally
    /// - Enabled=true, Block=false → passes through + adds X-Maintenance-Notice header
    /// - Enabled=true, Block=true  → returns 503 with JSON error body
    /// </summary>
    public class MaintenanceMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly MaintenanceOptions _options;
        private readonly ILogger<MaintenanceMiddleware> _logger;

        public MaintenanceMiddleware(
            RequestDelegate next,
            IOptions<MaintenanceOptions> options,
            ILogger<MaintenanceMiddleware> logger)
        {
            _next = next;
            _options = options.Value;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            if (!_options.Enabled)
            {
                await _next(context);
                return;
            }

            _logger.LogWarning("Maintenance mode is ACTIVE. Block={Block}", _options.Block);

            if (_options.Block)
            {
                context.Response.StatusCode = StatusCodes.Status503ServiceUnavailable;
                context.Response.ContentType = "application/json";

                var body = JsonSerializer.Serialize(new
                {
                    error   = "Service Unavailable",
                    message = _options.Message,
                    scheduledAt = _options.ScheduledAt
                });

                await context.Response.WriteAsync(body);
                return;
            }

            context.Response.Headers["X-Maintenance-Notice"] = _options.Message;

            if (!string.IsNullOrEmpty(_options.ScheduledAt))
                context.Response.Headers["X-Maintenance-ScheduledAt"] = _options.ScheduledAt;

            await _next(context);
        }
    }
}