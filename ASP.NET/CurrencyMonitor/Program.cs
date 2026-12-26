using CurrencyMonitor.Repositories;
using CurrencyMonitor.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSingleton<IUserRepository, InMemoryUserRepository>();
builder.Services.AddSingleton<ICurrencyRateRepository, InMemoryCurrencyRateRepository>();
builder.Services.AddSingleton<IUserAlertRepository, InMemoryUserAlertRepository>();
builder.Services.AddSingleton<IEmailService, LogEmailService>();
builder.Services.AddHostedService<CurrencyMonitoringService>();

var app = builder.Build();

app.MapGet("/", () => "CurrencyMonitor is running.");

app.Run();
