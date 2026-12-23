var builder = WebApplication.CreateBuilder(args);

builder.Services.AddProblemDetails(options =>
{
    options.CustomizeProblemDetails = context =>
    {
        ProblemFactory.AddCommonExtensions(context.ProblemDetails, context.HttpContext);
    };
});
builder.Services.AddExceptionHandler<CoffeeMachineExceptionHandler>();
builder.Services.AddExceptionHandler<TimeoutExceptionHandler>();
builder.Services.AddSingleton<CoffeeMachine>();

var app = builder.Build();

app.UseExceptionHandler();

app.MapPost("/order", async (OrderRequest? request, CoffeeMachine coffeeMachine, HttpContext httpContext) =>
{
    var drink = request!.Drink!.Trim().ToLowerInvariant();
    var simulateTimeout = string.Equals(
        httpContext.Request.Headers["X-Simulate"].ToString(),
        "timeout",
        StringComparison.OrdinalIgnoreCase);

    await coffeeMachine.MakeAsync(drink, simulateTimeout, httpContext.RequestAborted);

    return Results.Ok(new
    {
        message = $"{drink} is ready.",
        drink
    });
}).AddEndpointFilter<OrderValidationFilter>();

app.Run();
