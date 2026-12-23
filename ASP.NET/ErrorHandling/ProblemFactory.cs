using Microsoft.AspNetCore.Mvc;

public static class ProblemFactory
{
    public static ProblemDetails Create(
        HttpContext httpContext,
        int statusCode,
        string title,
        string detail,
        string reason)
    {
        var problem = new ProblemDetails
        {
            Status = statusCode,
            Title = title,
            Detail = detail,
            Instance = httpContext.Request.Path
        };

        problem.Extensions["reason"] = reason;
        AddCommonExtensions(problem, httpContext);

        return problem;
    }

    public static IResult ValidationProblem(HttpContext httpContext, string key, string message, string reason)
    {
        var problem = Create(
            httpContext,
            StatusCodes.Status400BadRequest,
            "Validation failed",
            message,
            reason);

        return Results.ValidationProblem(
            new Dictionary<string, string[]> { [key] = [message] },
            detail: problem.Detail,
            instance: problem.Instance,
            title: problem.Title,
            extensions: problem.Extensions);
    }

    public static void AddCommonExtensions(ProblemDetails problem, HttpContext httpContext)
    {
        problem.Extensions.TryAdd("traceId", httpContext.TraceIdentifier);
        problem.Extensions.TryAdd("timestamp", DateTime.UtcNow);
        problem.Extensions.TryAdd("reason", DefaultReason(problem.Status ?? httpContext.Response.StatusCode));
    }

    private static string DefaultReason(int statusCode)
    {
        return statusCode switch
        {
            StatusCodes.Status400BadRequest => "INVALID_REQUEST",
            StatusCodes.Status404NotFound => "NOT_FOUND",
            StatusCodes.Status500InternalServerError => "INTERNAL_SERVER_ERROR",
            _ => "UNKNOWN_ERROR"
        };
    }
}
