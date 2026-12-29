using LiqPayIntegration.Enums;

namespace LiqPayIntegration.Providers.LiqPay;

public static class LiqPayStatusMapper
{
    public static PaymentStatus? Map(string? liqPayStatus) =>
        liqPayStatus?.Trim().ToLowerInvariant() switch
        {
            "success" or "sandbox" => PaymentStatus.Settled,
            "hold_wait" => PaymentStatus.Authorized,
            "processing" or "wait_accept" or "wait_card" or "wait_secure" or "wait_3ds" or "cash_wait" => PaymentStatus.Pending,
            "failure" or "error" => PaymentStatus.Failed,
            "reversed" => PaymentStatus.Refunded,
            _ => null
        };
}
