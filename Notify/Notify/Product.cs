namespace Notify;

class Product : IObservable
{
    private string _name;
    private int _quantity;
    private List<IObserver> _observers = new List<IObserver>();

    public Product(string name, int quantity)
    {
        _name = name;
        _quantity = quantity;
    }

    public string Name => _name;

    public int Quantity
    {
        get => _quantity;
        set
        {
            _quantity = value;
            Notify();
        }
    }

    public void Subscribe(IObserver observer)
    {
        if (!_observers.Contains(observer))
        {
            _observers.Add(observer);
        }
    }

    public void Unsubscribe(IObserver observer)
    {
        _observers.Remove(observer);
    }

    public void Notify()
    {
        foreach (var observer in _observers)
        {
            observer.Update(this);
        }
    }
}
