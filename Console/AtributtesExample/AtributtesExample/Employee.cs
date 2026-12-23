namespace AtributtesExample;

[Coder]
class Employee
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public decimal Salary { get; set; }

    [Coder("Тетьяна", "2025-03-29")]
    public void IncreaseWage(decimal wage)
    {
        Salary += wage;
    }
}
