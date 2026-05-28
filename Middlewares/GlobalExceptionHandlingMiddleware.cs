using System.Net;

namespace ASPFinalProject.Middlewares
{
    /// <summary>
    /// Intercepts all unhandled application runtime crashes globally across the HTTP context pipeline.
    /// Captures structural stack traces, logs error signatures, and safely reroutes the client browser.
    /// </summary>
    public class GlobalExceptionHandlingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<GlobalExceptionHandlingMiddleware> _logger;

        /// <summary>
        /// Initializes a new instance of the <see cref="GlobalExceptionHandlingMiddleware"/> class.
        /// </summary>
        /// <param name="next">The next processing delegate execution node in the pipeline chain.</param>
        /// <param name="logger">The framework telemetry and diagnostics logging component instance.</param>
        public GlobalExceptionHandlingMiddleware(RequestDelegate next, ILogger<GlobalExceptionHandlingMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        /// <summary>
        /// Executes pipeline request inspections synchronously while providing a compliant task footprint.
        /// </summary>
        /// <param name="context">The active HTTP contextual request and response parameter map mapping data streams.</param>
        /// <returns>A completed task object indicating that synchronous execution pipeline interception has concluded.</returns>
        public async Task Invoke(HttpContext context)
        {
            try
            {
                // Synchronously pass processing down the application runtime stack
                await _next(context);
            }
            catch (Exception ex)
            {
                // Capture stack details and route telemetry logs immediately
                _logger.LogError(ex, "An unhandled execution crash materialized while handling path route: {Path}", context.Request.Path);

                HandleException(context, ex);
            }
        }

        /// <summary>
        /// Sanitizes corrupted response header fields and establishes an access denied safety routing path.
        /// </summary>
        /// <param name="context">The active HTTP contextual response mapping block.</param>
        /// <param name="exception">The uncaught domain runtime exception profile thrown by the core stack.</param>
        private void HandleException(HttpContext context, Exception exception)
        {
            context.Response.Clear();
            context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;
            context.Response.Redirect("/Account/AccessDenied");
        }
    }
}