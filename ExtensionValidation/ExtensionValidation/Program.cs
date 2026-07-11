namespace ExtensionValidation;


internal class Program
{
    static void Main(string[] args)
    {
        string[] testStrings = { "{}[]", "(())", "[{}]", "[}", "[[{]}]" };

        foreach(string test in testStrings)
        {
            bool isValid = test.IsValidationBracket();
            if(isValid)
            {
                Console.WriteLine($"String: {test} is valid");
            }
            else
            {
                Console.WriteLine($"String: {test} is not valid");
            }
        }
    }
}
