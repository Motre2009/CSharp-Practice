using System.Text.Json.Serialization;
using LiqPayIntegration.Abstractions;
using LiqPayIntegration.Data;
using LiqPayIntegration.Endpoints;
using LiqPayIntegration.Options;
using LiqPayIntegration.Providers.LiqPay;
using LiqPayIntegration.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddOptions<LiqPayOptions>()
    .Bind(builder.Configuration.GetSection(LiqPayOptions.SectionName))
    .Validate(
        options => !string.IsNullOrWhiteSpace(options.PublicKey),
        "LiqPay:PublicKey is not configured. Use dotnet user-secrets set \"LiqPay:PublicKey\" \"...\".")
    .Validate(
        options => !string.IsNullOrWhiteSpace(options.PrivateKey),
        "LiqPay:PrivateKey is not configured. Use dotnet user-secrets set \"LiqPay:PrivateKey\" \"...\".")
    .Validate(
        options => options.Version is 3 or 7,
        "LiqPay:Version must be 3 or 7.")
    .Validate(
        options =>
            string.Equals(options.SignatureAlgorithm, LiqPayOptions.Sha3Algorithm, StringComparison.OrdinalIgnoreCase) ||
            string.Equals(options.SignatureAlgorithm, LiqPayOptions.Sha1Algorithm, StringComparison.OrdinalIgnoreCase),
        "LiqPay:SignatureAlgorithm must be SHA3-256 or SHA1.")
    .ValidateOnStart();

builder.Services.AddOptions<PublicUrlOptions>()
    .Configure<IConfiguration>((options, configuration) =>
    {
        options.BaseUrl = (configuration["PublicBaseUrl"] ?? string.Empty).Trim().TrimEnd('/');
    })
    .Validate(
        options => Uri.TryCreate(options.BaseUrl, UriKind.Absolute, out var uri) &&
                   (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps),
        "PublicBaseUrl must be an absolute HTTP or HTTPS URL.")
    .ValidateOnStart();

builder.Services.AddHttpClient<LiqPayClient>();
builder.Services.AddScoped<IPaymentProvider, LiqPayPaymentProvider>();
builder.Services.AddScoped<IPaymentProviderFactory, PaymentProviderFactory>();
builder.Services.AddScoped<PaymentService>();

builder.Services.ConfigureHttpJsonOptions(options =>
{
    options.SerializerOptions.Converters.Add(new JsonStringEnumConverter());
});

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.EnsureCreated();
}

app.MapPaymentEndpoints();
app.MapWebhookEndpoints();

app.Run();
