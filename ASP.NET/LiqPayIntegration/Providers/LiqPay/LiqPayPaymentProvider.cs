using LiqPayIntegration.Abstractions;
using LiqPayIntegration.Enums;

namespace LiqPayIntegration.Providers.LiqPay;

public class LiqPayPaymentProvider : IPaymentProvider
{
    public const string Name = "liqpay";

    private readonly LiqPayClient _client;

    public LiqPayPaymentProvider(LiqPayClient client)
    {
        _client = client;
    }

    public string ProviderName => Name;

    public Task<CreatePaymentResult> CreatePaymentAsync(
        PaymentRequest request,
        CancellationToken ct = default)
    {
        var payload = new
        {
            version = _client.Version,
            public_key = _client.PublicKey,
            action = "pay",
            amount = request.Amount,
            currency = request.Currency,
            description = request.Description,
            order_id = request.PaymentId.ToString(),
            result_url = request.ReturnUrl,
            server_url = request.CallbackUrl,
            sandbox = _client.IsSandbox ? 1 : 0
        };

        var (data, signature) = _client.GetCheckoutParams(payload);
        var checkoutUrl =
            $"{LiqPayClient.CheckoutBaseUrl}?data={Uri.EscapeDataString(data)}" +
            $"&signature={Uri.EscapeDataString(signature)}";

        var result = new CreatePaymentResult(
            Success: true,
            CheckoutUrl: checkoutUrl,
            FormData: data,
            ProviderPaymentId: null,
            ErrorMessage: null);

        return Task.FromResult(result);
    }

    public async Task<PaymentStatusResult> GetPaymentStatusAsync(
        string providerTransactionId,
        CancellationToken ct = default)
    {
        var payload = new
        {
            version = _client.Version,
            public_key = _client.PublicKey,
            action = "status",
            order_id = providerTransactionId
        };

        var response = await _client.SendApiRequestAsync(payload, ct);
        if (response is null)
        {
            return new PaymentStatusResult(false, PaymentStatus.Failed, null, "Empty response from LiqPay");
        }

        var status = LiqPayJsonHelper.GetString(response.Value, "status");
        var transactionId = LiqPayJsonHelper.GetString(response.Value, "transaction_id");
        var mappedStatus = LiqPayStatusMapper.Map(status);

        if (mappedStatus is null)
        {
            return new PaymentStatusResult(
                false,
                PaymentStatus.Failed,
                transactionId,
                $"Unknown LiqPay status: {status ?? "(missing)"}");
        }

        return new PaymentStatusResult(true, mappedStatus.Value, transactionId, null);
    }

    public async Task<RefundResult> RefundAsync(
        string providerTransactionId,
        decimal amount,
        CancellationToken ct = default)
    {
        var payload = new
        {
            version = _client.Version,
            public_key = _client.PublicKey,
            action = "refund",
            order_id = providerTransactionId,
            amount
        };

        var response = await _client.SendApiRequestAsync(payload, ct);
        if (response is null)
        {
            return new RefundResult(false, null, "Empty response from LiqPay");
        }

        var result = LiqPayJsonHelper.GetString(response.Value, "result");
        var transactionId = LiqPayJsonHelper.GetString(response.Value, "transaction_id");

        return result == "ok"
            ? new RefundResult(true, transactionId, null)
            : new RefundResult(false, null, LiqPayJsonHelper.GetString(response.Value, "err_description"));
    }

    public Task<WebhookResult> ProcessWebhookAsync(
        HttpRequest request,
        CancellationToken ct = default)
    {
        throw new NotSupportedException("LiqPay webhooks are handled by WebhookEndpoints.");
    }
}
