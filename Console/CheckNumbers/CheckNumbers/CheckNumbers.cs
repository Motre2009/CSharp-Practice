namespace CheckNumbers;

public delegate void NumberHanlder(ref string result, int number);
class CheckNumbers
{
    public static void CheckPositive(ref string result, int number)
    {
        if(number > 0)
        {
            result += "positive, ";
        }
        else
        {
            result += "negative, ";
        }
    }

    public static void CheckEven(ref string result, int number)
    {
        if(number % 2 == 0)
        {
            result += "even, ";
        }
        else
        {
            result += "odd";
        }
    }

    public static void CheckDividedThree(ref string result, int number)
    {
        if (number % 3 == 0)
        {
            result += "divided by 3, ";
        }
        else
        {
            result += "not divisible by three, ";
        }
    }

    public static void CheckGreaterThanTen(ref string result, int number)
    {
        if(number > 10)
        {
            result += "greater than 10, ";
        }
        else
        {
            result += "less than or equal to 10";
        }
    }
}
