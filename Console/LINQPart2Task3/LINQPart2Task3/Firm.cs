namespace LINQPart2Task3;

class Firm
{
    public string Name { get; set; }
    public DateTime FoundationDate { get; set; }
    public string BusinessProfile { get; set; }
    public string DirectorFullName { get; set; }
    public int EmployeeCount { get; set; }
    public string Address { get; set; }
    public List<Employee> Employees { get; set; } = new List<Employee>();

    public Firm() { }

    public Firm(string name, DateTime foundationDate, string businessProfile,
               string directorFullName, int employeeCount, string address)
    {
        Name = name;
        FoundationDate = foundationDate;
        BusinessProfile = businessProfile;
        DirectorFullName = directorFullName;
        EmployeeCount = employeeCount;
        Address = address;
    }

    public override string ToString()
    {
        return $"Firm Name: {Name}\n" +
               $"Foundation Date: {FoundationDate.ToString()}\n" +
               $"Business Profile: {BusinessProfile}\n" +
               $"Director: {DirectorFullName}\n" +
               $"Employee Count: {EmployeeCount}\n" +
               $"Address: {Address}\n";
    }
}
