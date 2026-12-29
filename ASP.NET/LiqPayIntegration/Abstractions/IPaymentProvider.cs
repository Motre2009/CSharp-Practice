namespace LiqPayIntegration.Abstractions;

public interface IPaymentProvider
{
    string ProviderName { get; }

    Task<CreatePaymentResult> CreatePaymentAsync(
        PaymentRequest request,
        CancellationToken ct = default);

    Task<PaymentStatusResult> GetPaymentStatusAsync(
        string providerTransactionId,
        CancellationToken ct = default);

    Task<RefundResult> RefundAsync(
        string providerTransactionId,
        decimal amount,
        CancellationToken ct = default);

    Task<WebhookResult> ProcessWebhookAsync(
        HttpRequest request,
        CancellationToken ct = default);
}
