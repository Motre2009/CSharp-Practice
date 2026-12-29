namespace LiqPayIntegration.Enums;

public enum PaymentStatus
{
    Created,
    Pending,
    Authorized,
    Captured,
    Settled,
    Failed,
    Cancelled,
    Refunded,
    PartiallyRefunded
}
