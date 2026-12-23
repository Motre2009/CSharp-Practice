using Microsoft.Extensions.DependencyInjection;

RunTransient();
RunSingleton();

static void RunTransient()
{
    var services = new ServiceCollection();
    services.AddTransient<ITrafficCounter, TrafficCounter>();
    var provider = services.BuildServiceProvider();

    Console.WriteLine("Transient:");
    var first = provider.GetService<ITrafficCounter>()!;
    Console.WriteLine(first.Count);
    first.Increment();
    var second = provider.GetService<ITrafficCounter>()!;
    Console.WriteLine(second.Count);
    second.Increment();
}

static void RunSingleton()
{
    var services = new ServiceCollection();
    services.AddSingleton<ITrafficCounter, TrafficCounter>();
    var provider = services.BuildServiceProvider();

    Console.WriteLine("Singleton:");
    var first = provider.GetService<ITrafficCounter>()!;
    Console.WriteLine(first.Count);
    first.Increment();
    var second = provider.GetService<ITrafficCounter>()!;
    Console.WriteLine(second.Count);
    second.Increment();
}

interface ITrafficCounter
{
    int Count { get; }
    void Increment();
}

class TrafficCounter : ITrafficCounter
{
    public int Count { get; private set; }

    public TrafficCounter()
    {
        Count = 1;
    }

    public void Increment()
    {
        Count++;
    }
}
