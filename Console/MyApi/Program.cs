var builder = WebApplication.CreateBuilder(args);
builder.Services.AddHealthChecks();

var app = builder.Build();

app.MapGet("/", () => Results.Ok(new { status = "ok", version = "1.0.0" }));

app.MapHealthChecks("/health");

app.Run();