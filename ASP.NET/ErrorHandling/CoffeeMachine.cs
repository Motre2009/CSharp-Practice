public sealed class CoffeeMachine
{
    private const int InitialWaterMl = 300;

    private readonly object _lock = new();
    private readonly Dictionary<string, int> _waterByDrink = new()
    {
        ["latte"] = 200,
        ["cappuccino"] = 150,
        ["espresso"] = 50
    };

    private int _waterMl = InitialWaterMl;

    public async Task MakeAsync(string drink, bool simulateTimeout, CancellationToken cancellationToken)
    {
        if (simulateTimeout)
        {
            await Task.Delay(100, cancellationToken);
            throw new TimeoutException("The coffee machine did not respond in time.");
        }

        lock (_lock)
        {
            if (!_waterByDrink.TryGetValue(drink, out var requiredWater))
            {
                throw new ArgumentException("Unsupported drink.", nameof(drink));
            }

            if (_waterMl < requiredWater)
            {
                throw new CoffeeMachineException("Not enough water to prepare the drink.", "OUT_OF_WATER");
            }

            _waterMl -= requiredWater;
        }

        await Task.Delay(100, cancellationToken);
    }
}
