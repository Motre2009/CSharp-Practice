using Microsoft.VisualBasic;

namespace C_ProgramForDelegate;

internal class Program
{
    static void Main()
    {
        Console.WriteLine("Enter string: ");
        string input = Console.ReadLine();

        GetString countVowels = StringProgram.CountVowels;
        GetString countConsonants = StringProgram.CountConsonants;
        GetString getLength = StringProgram.GetLength;

        Console.WriteLine($"Vowels: {countVowels(input)}");
        Console.WriteLine($"Consonants: {countConsonants(input)}");
        Console.WriteLine($"Length: {getLength(input)}");
    }
}
