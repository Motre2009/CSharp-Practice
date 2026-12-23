namespace PracticeExercise;


internal class Program
{
    static void Main(string[] args)
    {
        Person person1 = new Person("", -1, "invalid-email");
        Validator validator = new Validator();
        List<string> errors = validator.Validate(person1);

        Console.WriteLine("Test 1 (invalid data):");
        if (errors.Count > 0)
        {
            foreach (string error in errors)
            {
                Console.WriteLine(error);
            }
        }
        else
        {
            Console.WriteLine("All data is valid");
        }

        Console.WriteLine("\nTest 2 (valid data):");
        Person person2 = new Person("John Doe", 25, "john.doe@example.com");
        errors = validator.Validate(person2);

        if (errors.Count > 0)
        {
            foreach (string error in errors)
            {
                Console.WriteLine(error);
            }
        }
        else
        {
            Console.WriteLine("All data is valid");
        }
    }
}
