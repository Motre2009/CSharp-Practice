public sealed class OrderValidationFilter : IEndpointFilter
{
    private static readonly HashSet<string> AllowedDrinks = new(StringComparer.OrdinalIgnoreCase)
    {
        "latte",
        "cappuccino",
        "espresso"
    };

    public async ValueTask<object?> InvokeAsync(EndpointFilterInvocationContext context, EndpointFilterDelegate next)
    {
        var request = context.Arguments.OfType<OrderRequest>().FirstOrDefault();

        if (request is null || string.IsNullOrWhiteSpace(request.Drink))
        {
            return InvalidDrink(context.HttpContext, "Drink is required.");
        }

        var drink = request.Drink.Trim();

        if (!AllowedDrinks.Contains(drink))
        {
            return InvalidDrink(context.HttpContext, "Unsupported drink. Allowed drinks: latte, cappuccino, espresso.");
        }

        return await next(context);
    }

    private static IResult InvalidDrink(HttpContext httpContext, string message)
    {
        return ProblemFactory.ValidationProblem(httpContext, "drink", message, "INVALID_DRINK_TYPE");
    }
}
