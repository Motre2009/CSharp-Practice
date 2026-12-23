using System.Net;
using System.Net.Mail;

namespace SMTPEncryptionPractice;

public class EmailService
{
    private readonly SmtpConfig _config;

    public EmailService(SmtpConfig config)
    {
        _config = config;
    }

    public async Task SendAllAsync(string message, int key)
    {
        var smtp = new SmtpClient(_config.SmtpHost, _config.SmtpPort)
        {
            Credentials = new NetworkCredential(_config.Email, _config.Password),
            EnableSsl = true
        };

        int sent = 0;

        foreach (var recipient in _config.Recipients!)
        {
            string encrypted = CryptoHelper.Encrypt(message, key);
            string personalizedBody = $"<h3>Hello!</h3><p>{encrypted}</p><p>Decryption key: {key}</p>";

            MailMessage mail = new MailMessage
            {
                From = new MailAddress(_config.Email, _config.FromDisplayName),
                Subject = "Important Message",
                Body = personalizedBody,
                IsBodyHtml = true
            };

            mail.To.Add(recipient);

            try
            {
                await smtp.SendMailAsync(mail);
                Console.WriteLine($"Email sent to {recipient}");
                sent++;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Failed to send email to {recipient}: {ex.Message}");
            }
        }

        Console.WriteLine($"Ready! Sent {sent}/{_config.Recipients.Count}");
    }
}
