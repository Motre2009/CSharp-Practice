namespace CheckNumbers;

internal class Program
{
    static void Main()
    {
        Console.WriteLine("Enter number: ");
        int number = Convert.ToInt32(Console.ReadLine());
        string result = " ";

        NumberHanlder handler = CheckNumbers.CheckPositive;
        handler += CheckNumbers.CheckEven;
        handler += CheckNumbers.CheckDividedThree;
        handler += CheckNumbers.CheckGreaterThanTen;

        handler(ref result, number);

        Console.WriteLine($"Number {number} is: {result}");
    }
}
