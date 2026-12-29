namespace LiqPayIntegration.Abstractions;

public record CreatePaymentRequest(
    decimal Amount,
    string Currency,
    string Description,
    string? IdempotencyKey = null
);
