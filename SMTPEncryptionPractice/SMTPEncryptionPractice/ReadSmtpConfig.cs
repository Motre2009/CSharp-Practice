using System.Text.Json;

namespace SMTPEncryptionPractice;

public class ReadSmtpConfig
{
    public static SmtpConfig LoadConfig(string path = "config.json")
    {
        if (!File.Exists(path))
        {
            throw new FileNotFoundException($"Configuration file not found: {path}");
        }

        string json = File.ReadAllText(path);

        var options = new System.Text.Json.JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        };

        SmtpConfig? config = JsonSerializer.Deserialize<SmtpConfig>(json, options);

        if (config == null)
        {
            throw new InvalidOperationException("Failed to deserialize SMTP configuration.");
        }

        if (string.IsNullOrWhiteSpace(config.Email) || string.IsNullOrWhiteSpace(config.Password) ) 
        {
            throw new InvalidOperationException("Email and Password must be provided in the configuration.");
        }

        if (config.Recipients == null || config.Recipients.Count == 0) 
        {
            throw new InvalidOperationException("At least one recipient must be provided in the configuration.");
        }

        return config;
    }
}