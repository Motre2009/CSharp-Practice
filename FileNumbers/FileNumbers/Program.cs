using static System.Runtime.InteropServices.JavaScript.JSType;

namespace FileNumbers;

internal class Program
{
    static void Main(string[] args)
    {
        int[] numbers = new int[100_000];
        for (int i = 0; i < 100_000; i++)
        {
            numbers[i] = i + 1;
        }

        string positiveNumbers = "positive.txt";
        string negativeNumbers = "negative.txt";
        string twodigitNumbers = "twodigit.txt";
        string fivedigitNumbers = "fivedigit.txt";

        try
        {
            using (StreamWriter positive = new StreamWriter(positiveNumbers))
            using (StreamWriter negative = new StreamWriter(negativeNumbers))
            using (StreamWriter twodigit = new StreamWriter(twodigitNumbers))
            using (StreamWriter fivedigit = new StreamWriter(fivedigitNumbers))
            {
                foreach (int number in numbers)
                {
                    if (number > 0)
                        positive.WriteLine(number);
                    if (number < 0)
                        negative.WriteLine(number);
                    if (number >= 10 && number <= 99)
                        twodigit.WriteLine(number);
                    if (number >= 10_000 && number <= 99_999)
                        fivedigit.WriteLine(number);
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}
