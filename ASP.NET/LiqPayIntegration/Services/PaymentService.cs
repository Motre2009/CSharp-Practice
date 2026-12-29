using LiqPayIntegration.Abstractions;
using LiqPayIntegration.Data;
using LiqPayIntegration.Entities;
using LiqPayIntegration.Enums;
using LiqPayIntegration.Options;
using LiqPayIntegration.Providers.LiqPay;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace LiqPayIntegration.Services;

public class PaymentService
{
    private readonly AppDbContext _db;
    private readonly IPaymentProviderFactory _providerFactory;
    private readonly IOptions<PublicUrlOptions> _publicUrl;
    private readonly ILogger<PaymentService> _logger;

    public PaymentService(
        AppDbContext db,
        IPaymentProviderFactory providerFactory,
        IOptions<PublicUrlOptions> publicUrl,
        ILogger<PaymentService> logger)
    {
        _db = db;
        _providerFactory = providerFactory;
        _publicUrl = publicUrl;
        _logger = logger;
    }

    public async Task<Payment> CreatePaymentAsync(
        CreatePaymentRequest request,
        CancellationToken ct = default)
    {
        var amount = request.Amount;
        var currency = (request.Currency ?? string.Empty).Trim().ToUpperInvariant();
        var description = (request.Description ?? string.Empty).Trim();
        var idempotencyKey = string.IsNullOrWhiteSpace(request.IdempotencyKey)
            ? $"order_{Guid.NewGuid():N}"
            : request.IdempotencyKey.Trim();

        if (amount <= 0)
        {
            throw new ArgumentException("Amount must be greater than zero.", nameof(request));
        }

        if (currency.Length != 3 || !currency.All(character => character is >= 'A' and <= 'Z'))
        {
            throw new ArgumentException("Currency must be a three-letter code.", nameof(request));
        }

        if (description.Length is 0 or > 255)
        {
            throw new ArgumentException("Description must contain from 1 to 255 characters.", nameof(request));
        }

        if (idempotencyKey.Length > 100)
        {
            throw new ArgumentException("IdempotencyKey must not exceed 100 characters.", nameof(request));
        }

        var existing = await _db.Payments
            .AsNoTracking()
            .FirstOrDefaultAsync(payment => payment.IdempotencyKey == idempotencyKey, ct);

        if (existing is not null)
        {
            EnsureSamePaymentData(existing, amount, currency);
            return existing;
        }

        var now = DateTimeOffset.UtcNow;
        var order = new Order
        {
            Id = Guid.NewGuid(),
            Amount = amount,
            Currency = currency,
            Description = description,
            CreatedAt = now
        };

        var payment = new Payment
        {
            Id = Guid.NewGuid(),
            OrderId = order.Id,
            Order = order,
            Amount = amount,
            Currency = currency,
            Status = PaymentStatus.Created,
            IdempotencyKey = idempotencyKey,
            CreatedAt = now,
            UpdatedAt = now
        };

        _db.Orders.Add(order);
        _db.Payments.Add(payment);

        try
        {
            await _db.SaveChangesAsync(ct);
            return payment;
        }
        catch (DbUpdateException)
        {
            _db.Entry(payment).State = EntityState.Detached;
            _db.Entry(order).State = EntityState.Detached;

            var racedPayment = await _db.Payments
                .AsNoTracking()
                .FirstOrDefaultAsync(item => item.IdempotencyKey == idempotencyKey, ct);

            if (racedPayment is null)
            {
                throw;
            }

            EnsureSamePaymentData(racedPayment, amount, currency);
            return racedPayment;
        }
    }

    public async Task<Payment?> GetPaymentAsync(Guid id, CancellationToken ct = default)
    {
        return await _db.Payments
            .AsNoTracking()
            .FirstOrDefaultAsync(payment => payment.Id == id, ct);
    }

    public async Task<string> InitiatePaymentAsync(
        Guid paymentId,
        string providerName,
        CancellationToken ct = default)
    {
        var payment = await _db.Payments
            .Include(item => item.Order)
            .FirstOrDefaultAsync(item => item.Id == paymentId, ct)
            ?? throw new KeyNotFoundException($"Payment {paymentId} was not found.");

        if (payment.Status is not (PaymentStatus.Created or PaymentStatus.Pending))
        {
            throw new InvalidOperationException(
                $"Payment {payment.Id} cannot be initiated in status {payment.Status}.");
        }

        var provider = _providerFactory.GetProvider(providerName);

        if (payment.Provider is not null &&
            !string.Equals(payment.Provider, provider.ProviderName, StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidOperationException(
                $"Payment {payment.Id} already uses provider {payment.Provider}.");
        }

        var baseUrl = _publicUrl.Value.BaseUrl.TrimEnd('/');
        var request = new PaymentRequest(
            PaymentId: payment.Id,
            Amount: payment.Amount,
            Currency: payment.Currency,
            Description: payment.Order.Description,
            ReturnUrl: $"{baseUrl}/payment/result",
            CallbackUrl: $"{baseUrl}/webhooks/liqpay",
            IdempotencyKey: payment.IdempotencyKey);

        var result = await provider.CreatePaymentAsync(request, ct);

        if (!result.Success || string.IsNullOrWhiteSpace(result.CheckoutUrl))
        {
            throw new InvalidOperationException(
                result.ErrorMessage ?? "Payment provider did not return a checkout URL.");
        }

        if (payment.Status == PaymentStatus.Created)
        {
            PaymentStateMachine.EnsureTransition(payment.Status, PaymentStatus.Pending);
            payment.Status = PaymentStatus.Pending;
        }

        payment.Provider = provider.ProviderName;
        payment.ProviderTransactionId ??= result.ProviderPaymentId;
        payment.UpdatedAt = DateTimeOffset.UtcNow;

        await _db.SaveChangesAsync(ct);

        return result.CheckoutUrl;
    }

    public async Task UpdatePaymentFromWebhookAsync(
        Guid paymentId,
        string? transactionId,
        decimal? amount,
        string? currency,
        PaymentStatus? newStatus,
        string rawPayload,
        CancellationToken ct = default)
    {
        var payment = await _db.Payments
            .FirstOrDefaultAsync(item => item.Id == paymentId, ct);

        if (payment is null)
        {
            _logger.LogWarning("LiqPay webhook ignored: payment {PaymentId} was not found", paymentId);
            return;
        }

        if (amount is null ||
            amount.Value != payment.Amount ||
            string.IsNullOrWhiteSpace(currency) ||
            !string.Equals(currency.Trim(), payment.Currency, StringComparison.OrdinalIgnoreCase))
        {
            _logger.LogError(
                "LiqPay webhook ignored for payment {PaymentId}: amount/currency mismatch. " +
                "Expected {ExpectedAmount} {ExpectedCurrency}, received {ReceivedAmount} {ReceivedCurrency}",
                paymentId,
                payment.Amount,
                payment.Currency,
                amount,
                currency);
            return;
        }

        if (newStatus is null)
        {
            _logger.LogWarning("LiqPay webhook ignored for payment {PaymentId}: unknown status", paymentId);
            return;
        }

        var incomingTransactionId = string.IsNullOrWhiteSpace(transactionId) ? null : transactionId.Trim();

        if (payment.ProviderTransactionId is not null &&
            incomingTransactionId is not null &&
            !string.Equals(payment.ProviderTransactionId, incomingTransactionId, StringComparison.Ordinal))
        {
            _logger.LogError(
                "LiqPay webhook ignored for payment {PaymentId}: transaction mismatch. " +
                "Expected {ExpectedTransactionId}, received {ReceivedTransactionId}",
                paymentId,
                payment.ProviderTransactionId,
                incomingTransactionId);
            return;
        }

        if (payment.Status == newStatus.Value)
        {
            _logger.LogInformation(
                "LiqPay webhook duplicate ignored for payment {PaymentId}: status is already {Status}",
                paymentId,
                payment.Status);
            return;
        }

        if (!PaymentStateMachine.CanTransition(payment.Status, newStatus.Value))
        {
            _logger.LogWarning(
                "LiqPay webhook transition ignored for payment {PaymentId}: {CurrentStatus} -> {NewStatus}",
                paymentId,
                payment.Status,
                newStatus.Value);
            return;
        }

        PaymentStateMachine.EnsureTransition(payment.Status, newStatus.Value);
        payment.Status = newStatus.Value;
        payment.Provider ??= LiqPayPaymentProvider.Name;
        payment.ProviderTransactionId ??= incomingTransactionId;
        payment.LastWebhookPayload = rawPayload;
        payment.UpdatedAt = DateTimeOffset.UtcNow;

        await _db.SaveChangesAsync(ct);

        _logger.LogInformation(
            "LiqPay webhook applied for payment {PaymentId}: status changed to {Status}",
            paymentId,
            payment.Status);
    }

    private static void EnsureSamePaymentData(Payment payment, decimal amount, string currency)
    {
        if (payment.Amount != amount ||
            !string.Equals(payment.Currency, currency, StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidOperationException(
                "IdempotencyKey is already used for a payment with different amount or currency.");
        }
    }
}
