namespace LINQPart2Task3;

class Employee
{
    public string FullName { get; set; }
    public string Position { get; set; }
    public int NumberPhone { get; set; }
    public string Gmail { get; set; }
    public double Salary { get; set; }

    public Employee() { }

    public Employee(string fullName, string position, int numberPhone, string gmail, double salary)
    {
        FullName = fullName;
        Position = position;
        NumberPhone = numberPhone;
        Gmail = gmail;
        Salary = salary;
    }

}
