namespace TwoFactorAuth.Services;

public class SmsService
{
    private readonly ILogger<SmsService> _logger;

    public SmsService(ILogger<SmsService> logger)
    {
        _logger = logger;
    }

    public void SendCode(string phoneNumber, string code)
    {
        _logger.LogInformation("SMS to {PhoneNumber}: code {Code}", phoneNumber, code);
    }
}
