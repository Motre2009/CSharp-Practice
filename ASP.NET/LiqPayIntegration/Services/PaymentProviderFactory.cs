using LiqPayIntegration.Abstractions;

namespace LiqPayIntegration.Services;

public interface IPaymentProviderFactory
{
    IPaymentProvider GetProvider(string providerName);
}

public class PaymentProviderFactory : IPaymentProviderFactory
{
    private readonly Dictionary<string, IPaymentProvider> _providers;

    public PaymentProviderFactory(IEnumerable<IPaymentProvider> providers)
    {
        _providers = providers.ToDictionary(
            provider => provider.ProviderName,
            StringComparer.OrdinalIgnoreCase);
    }

    public IPaymentProvider GetProvider(string providerName)
    {
        if (_providers.TryGetValue(providerName, out var provider))
        {
            return provider;
        }

        throw new NotSupportedException($"Unknown payment provider: {providerName}");
    }
}
