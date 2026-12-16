using Microsoft.AspNetCore.Diagnostics;

namespace UserManagement.Web.Infrastructure;

/// <summary>
/// Logs unhandled exceptions centrally before the error page is shown.
/// </summary>
/// <remarks>Created: 2026-12-15</remarks>
internal sealed class GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger) : IExceptionHandler
{
    /// <summary>
    /// Logs the exception with the request path and trace identifier.
    /// </summary>
    /// <param name="httpContext">The failing request.</param>
    /// <param name="exception">The unhandled exception.</param>
    /// <param name="cancellationToken">Token used to cancel the operation.</param>
    /// <returns>False, so the configured error page renders the response.</returns>
    /// <remarks>Created: 2026-12-15</remarks>
    public ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        logger.LogError(
            exception,
            "Unhandled exception for {Method} {Path}. TraceId: {TraceId}",
            httpContext.Request.Method,
            httpContext.Request.Path,
            httpContext.TraceIdentifier);

        return ValueTask.FromResult(false);
    }
}
