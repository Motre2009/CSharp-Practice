namespace ProcessChild;

internal class Program
{
    static void Main(string[] args)
    {
        if (args.Length != 3)
        {
            Console.WriteLine("Please provide two numbers and an operation.");
            return;
        }

        int number1 = Convert.ToInt32(args[0]);
        int number2 = Convert.ToInt32(args[1]);
        string operation = args[2];
        int result = 0;

        if (operation == "+")
        {
            result = number1 + number2;
        }
        else if (operation == "-")
        {
            result = number1 - number2;
        }
        else if (operation == "*")
        {
            result = number1 * number2;
        }
        else if (operation == "/")
        {
            if (number2 == 0)
            {
                Console.WriteLine("Division by zero is not allowed.");
            }
            else
            {
                result = number1 / number2;
            }
        }
        else
        {
            Console.WriteLine("Invalid operation.");
        }

        Console.WriteLine($"Arguments: {number1}, {number2}, {operation}");
        Console.WriteLine($"Result: {result}");
    }
}
