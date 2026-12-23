namespace AtributtesExample;


internal class Program
{
    static void Main(string[] args)
    {
        Type employeeType = typeof(Employee);

        foreach (var attr in employeeType.GetCustomAttributes(false))
        {
            Console.WriteLine(attr);
        }

        foreach(var member in employeeType.GetMembers())
        {
           foreach (var attr in member.GetCustomAttributes(false))
            {
                Console.WriteLine(attr);
            } 
        }
    }
}
