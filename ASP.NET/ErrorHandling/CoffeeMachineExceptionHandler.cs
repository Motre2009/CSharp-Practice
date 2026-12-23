using Microsoft.AspNetCore.Diagnostics;

public sealed class CoffeeMachineExceptionHandler(
    IProblemDetailsService problemDetailsService,
    ILogger<CoffeeMachineExceptionHandler> logger) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        if (exception is not CoffeeMachineException coffeeException)
        {
            return false;
        }

        logger.LogError(exception, "Coffee machine error: {Reason}", coffeeException.Reason);

        httpContext.Response.StatusCode = StatusCodes.Status503ServiceUnavailable;

        var problemDetails = ProblemFactory.Create(
            httpContext,
            StatusCodes.Status503ServiceUnavailable,
            "Coffee machine is unavailable",
            coffeeException.Message,
            coffeeException.Reason);

        await problemDetailsService.TryWriteAsync(new ProblemDetailsContext
        {
            HttpContext = httpContext,
            ProblemDetails = problemDetails
        });

        return true;
    }
}
