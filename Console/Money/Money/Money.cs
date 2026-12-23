namespace Money;

class Money
{
    private int _wholePart; 
    private int _fractionalPart;
    private string _currency;

    public Money(int wholePart, int fractionalPart, string currency = "Hryvnia")
    {
        _wholePart = wholePart;
        _fractionalPart = fractionalPart;
        _currency = currency;
        Sum();
    }

    private void Sum()
    {
        if (_fractionalPart >= 100)
        {
            _wholePart += _fractionalPart / 100;
            _fractionalPart %= 100;
        }
    }

    public void Print()
    {
        Console.WriteLine($"{_wholePart}.{_fractionalPart:D2} {_currency}");
    }

    public void SetAmount(int wholePart, int fractionalPart)
    {
        _wholePart = wholePart;
        _fractionalPart = fractionalPart;
        Sum();
    }

    public int GetWholePart()
    {
        return _wholePart;
    }

    public int GetFractionalPart()
    {
        return _fractionalPart;
    }
}