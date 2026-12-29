using System.Text.Json;
using LiqPayIntegration.Options;
using Microsoft.Extensions.Options;

namespace LiqPayIntegration.Providers.LiqPay;

public class LiqPayClient
{
    private const string ApiUrl = "https://www.liqpay.ua/api/request";
    public const string CheckoutBaseUrl = "https://www.liqpay.ua/api/3/checkout";

    private readonly HttpClient _http;
    private readonly LiqPayOptions _options;

    public LiqPayClient(HttpClient http, IOptions<LiqPayOptions> options)
    {
        _http = http;
        _options = options.Value;
    }

    public string PublicKey => _options.PublicKey;
    public bool IsSandbox => _options.IsSandbox;
    public int Version => _options.Version;
    public string SignatureAlgorithm => _options.SignatureAlgorithm;

    public async Task<JsonElement?> SendApiRequestAsync(
        object payload,
        CancellationToken ct = default)
    {
        var data = LiqPaySignatureHelper.EncodeData(payload);
        var signature = LiqPaySignatureHelper.GenerateSignature(
            data, _options.PrivateKey, _options.SignatureAlgorithm);

        using var formContent = new FormUrlEncodedContent(
        [
            new KeyValuePair<string, string>("data", data),
            new KeyValuePair<string, string>("signature", signature)
        ]);

        using var response = await _http.PostAsync(ApiUrl, formContent, ct);
        response.EnsureSuccessStatusCode();

        var json = await response.Content.ReadAsStringAsync(ct);
        try
        {
            using var document = JsonDocument.Parse(json);
            return document.RootElement.ValueKind == JsonValueKind.Object
                ? document.RootElement.Clone()
                : null;
        }
        catch (JsonException)
        {
            return null;
        }
    }

    public (string Data, string Signature) GetCheckoutParams(object payload)
    {
        var data = LiqPaySignatureHelper.EncodeData(payload);
        var signature = LiqPaySignatureHelper.GenerateSignature(
            data, _options.PrivateKey, _options.SignatureAlgorithm);
        return (data, signature);
    }
}
