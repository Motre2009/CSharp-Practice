using System.Text.Json;

namespace SMTPEncryptionPractice;

internal class Program
{
    static async Task Main(string[] args)
    {
        SmtpConfig config = ReadSmtpConfig.LoadConfig();

        Console.WriteLine($"Email: {config.Email}");
        Console.WriteLine("Enter message: ");
        string text = Console.ReadLine()!;

        int key = 9;

        string encrypted = CryptoHelper.Encrypt(text, key);
        Console.WriteLine($"Encrypted: {encrypted}");

        var service = new EmailService(config);
        await service.SendAllAsync(encrypted, key);

        Console.WriteLine("All done!");
    }
}
