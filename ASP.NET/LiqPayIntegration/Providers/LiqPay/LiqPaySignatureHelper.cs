using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace LiqPayIntegration.Providers.LiqPay;

public static class LiqPaySignatureHelper
{
    private static readonly JsonSerializerOptions SerializerOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower
    };

    public static string GenerateSignature(string data, string privateKey, string algorithm = "SHA3-256")
    {
        var rawBytes = Encoding.UTF8.GetBytes(privateKey + data + privateKey);
        var normalizedAlgorithm = algorithm.Trim().ToUpperInvariant();

        byte[] hash = normalizedAlgorithm switch
        {
            "SHA3-256" => SHA3_256.HashData(rawBytes),
            "SHA1" => SHA1.HashData(rawBytes),
            _ => throw new ArgumentException($"Unsupported signature algorithm: {algorithm}", nameof(algorithm))
        };

        return Convert.ToBase64String(hash);
    }

    public static string EncodeData(object parameters)
    {
        var json = JsonSerializer.Serialize(parameters, SerializerOptions);
        return Convert.ToBase64String(Encoding.UTF8.GetBytes(json));
    }

    public static JsonElement? DecodeWebhookData(string base64Data)
    {
        try
        {
            var bytes = Convert.FromBase64String(base64Data);
            using var document = JsonDocument.Parse(bytes);
            return document.RootElement.ValueKind == JsonValueKind.Object
                ? document.RootElement.Clone()
                : null;
        }
        catch (Exception exception) when (exception is FormatException or JsonException)
        {
            return null;
        }
    }

    public static bool VerifySignature(
        string data,
        string signature,
        string privateKey,
        string algorithm = "SHA3-256")
    {
        var expectedSignature = GenerateSignature(data, privateKey, algorithm);
        return CryptographicOperations.FixedTimeEquals(
            Encoding.UTF8.GetBytes(expectedSignature),
            Encoding.UTF8.GetBytes(signature));
    }
}
