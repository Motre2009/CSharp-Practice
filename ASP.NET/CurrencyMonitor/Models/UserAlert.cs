namespace CurrencyMonitor.Models;

public class UserAlert
{
    public int Id { get; set; }

    public int UserId { get; set; }

    public string CurrencyCode { get; set; } = string.Empty;

    public decimal TargetRate { get; set; }

    public bool IsActive { get; set; }
}
