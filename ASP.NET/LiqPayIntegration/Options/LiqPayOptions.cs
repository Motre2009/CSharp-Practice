namespace LiqPayIntegration.Options;

public class LiqPayOptions
{
    public const string SectionName = "LiqPay";
    public const string Sha3Algorithm = "SHA3-256";
    public const string Sha1Algorithm = "SHA1";

    public string PublicKey { get; set; } = string.Empty;
    public string PrivateKey { get; set; } = string.Empty;
    public bool IsSandbox { get; set; } = true;
    public int Version { get; set; } = 7;
    public string SignatureAlgorithm { get; set; } = Sha3Algorithm;
}
