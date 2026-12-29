using LiqPayIntegration.Enums;

namespace LiqPayIntegration.Entities;

public class Payment
{
    public Guid Id { get; set; }
    public Guid OrderId { get; set; }
    public Order Order { get; set; } = null!;
    public decimal Amount { get; set; }
    public string Currency { get; set; } = "UAH";
    public string? Provider { get; set; }
    public string? ProviderTransactionId { get; set; }
    public PaymentStatus Status { get; set; }
    public string? LastWebhookPayload { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset UpdatedAt { get; set; }
    public string IdempotencyKey { get; set; } = null!;
}
