using Microsoft.AspNetCore.Diagnostics;

public sealed class TimeoutExceptionHandler(
    IProblemDetailsService problemDetailsService,
    ILogger<TimeoutExceptionHandler> logger) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        if (exception is not TimeoutException)
        {
            return false;
        }

        logger.LogError(exception, "Coffee order processing timed out.");

        httpContext.Response.StatusCode = StatusCodes.Status504GatewayTimeout;

        var problemDetails = ProblemFactory.Create(
            httpContext,
            StatusCodes.Status504GatewayTimeout,
            "Coffee machine timeout",
            "The coffee machine did not respond in time.",
            "TIMEOUT");

        await problemDetailsService.TryWriteAsync(new ProblemDetailsContext
        {
            HttpContext = httpContext,
            ProblemDetails = problemDetails
        });

        return true;
    }
}
