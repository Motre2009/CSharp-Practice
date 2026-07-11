namespace SMTPEncryptionPractice;

public class SmtpConfig 
{
    public string? SmtpHost { get; set; }
    public int SmtpPort { get; set; } = 587;
    public string? Email { get; set; }
    public string? Password { get; set; }
    public string? FromDisplayName { get; set; }
    public List<string>? Recipients { get; set; }
}
