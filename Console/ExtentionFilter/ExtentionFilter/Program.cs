namespace ExtentionFilter;

internal class Program
{
    static void Main(string[] args)
    {
        int[] numbers = { 1, 2, 3, 4, 5 };
        int[] even = numbers.Filter(n => n % 2 == 0);
        Console.WriteLine(string.Join(", ", even));
    }
}
