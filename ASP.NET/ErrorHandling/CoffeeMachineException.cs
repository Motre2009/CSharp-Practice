public sealed class CoffeeMachineException : Exception
{
    public CoffeeMachineException(string message, string reason) : base(message)
    {
        Reason = reason;
    }

    public string Reason { get; }
}
