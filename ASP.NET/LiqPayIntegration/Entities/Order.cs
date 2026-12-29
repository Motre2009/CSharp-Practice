namespace LiqPayIntegration.Entities;

public class Order
{
    public Guid Id { get; set; }
    public decimal Amount { get; set; }
    public string Currency { get; set; } = "UAH";
    public string Description { get; set; } = string.Empty;
    public DateTimeOffset CreatedAt { get; set; }
    public List<Payment> Payments { get; set; } = [];
}
