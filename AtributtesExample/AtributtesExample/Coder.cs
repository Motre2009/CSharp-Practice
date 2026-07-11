namespace AtributtesExample;

[AttributeUsage(AttributeTargets.Method | AttributeTargets.Class)]
class CoderAttribute : Attribute 
{
    private string _name = "Cristian";
    private DateTime _date = DateTime.Now;

    public CoderAttribute() { }

    public CoderAttribute(string name, string date)
    {
        _name = name;
        _date = Convert.ToDateTime(date);
    }

    public override string? ToString()
    {
        return $"Name {_name}, date {_date}";
    }
}
