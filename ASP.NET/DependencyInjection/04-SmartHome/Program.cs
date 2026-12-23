using Microsoft.Extensions.DependencyInjection;

var services = new ServiceCollection();
services.AddTransient<IThermostat, Thermostat>();
services.AddTransient<ILightController, LightController>();
services.AddTransient<ISecuritySystem, SecuritySystem>();
services.AddTransient<SmartHomeManager>();
var provider = services.BuildServiceProvider();

var manager = provider.GetRequiredService<SmartHomeManager>();
manager.ActivateEveningMode();

interface IThermostat
{
    void SetTemperature(int temperature);
}

interface ILightController
{
    void TurnOff();
}

interface ISecuritySystem
{
    void TurnOn();
}

class Thermostat : IThermostat
{
    public void SetTemperature(int temperature)
    {
        Console.WriteLine($"Термостат встановлено на {temperature}°C");
    }
}

class LightController : ILightController
{
    public void TurnOff()
    {
        Console.WriteLine("Світло вимкнено");
    }
}

class SecuritySystem : ISecuritySystem
{
    public void TurnOn()
    {
        Console.WriteLine("Сигналізацію увімкнено");
    }
}

class SmartHomeManager
{
    private readonly IThermostat _thermostat;
    private readonly ILightController _lightController;
    private readonly ISecuritySystem _securitySystem;

    public SmartHomeManager(
        IThermostat thermostat,
        ILightController lightController,
        ISecuritySystem securitySystem)
    {
        _thermostat = thermostat;
        _lightController = lightController;
        _securitySystem = securitySystem;
    }

    public void ActivateEveningMode()
    {
        _lightController.TurnOff();
        _thermostat.SetTemperature(22);
        _securitySystem.TurnOn();
    }
}
