namespace LINQPart1Task1;

internal class Program
{
    static void Main(string[] args)
    {
        var people = new List<string> { "Walker", "White", "Orange", "Young", "York" };

        var lastNameMoreThanThreeCharacters = people
            .All(m => m.Length > 3);
        
        var lastNameLessThanTenCharacters = people
            .All(m => m.Length > 3 && m.Length < 10);

        var allStartWithW = people
            .Any(m => m.StartsWith("W"));

        var allStartWithY = people
            .Any(m => m.StartsWith("Y"));

        var findLastName = people
            .Contains("Orange");

        var lastNameEqualsSixCharacters = people
            .FirstOrDefault(m => m.Length == 6);

        var lastNameLessThanFifteenCharacters = people
            .LastOrDefault(m => m.Length < 15);

        Console.WriteLine($"All more than three: {lastNameMoreThanThreeCharacters}");
        Console.WriteLine($"All between three and ten: {lastNameLessThanTenCharacters}");
        Console.WriteLine($"Any starts with W: {allStartWithW}");
        Console.WriteLine($"Any ends with Y: {allStartWithY}");
        Console.WriteLine($"Contains 'Orange': {findLastName}");
        Console.WriteLine($"First with 6 chars: {lastNameEqualsSixCharacters}");
        Console.WriteLine($"Last with < 15 chars: {lastNameLessThanFifteenCharacters}");
    }
}
