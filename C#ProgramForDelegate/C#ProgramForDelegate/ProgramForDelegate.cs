namespace C_ProgramForDelegate;


public delegate int GetString(string input);

class StringProgram   
{
    private static bool IsVowels(char c)
    {
        return c == 'a' || c == 'e' || c == 'i' || c == 'o' || c == 'u';
    }

    public static int CountVowels(string input)
    {
        if (input == null)
        {
            return 0;
        }

        int count = 0;
        string lowerWords = input.ToLower();
        foreach (char c in lowerWords)
        {
            if (IsVowels(c))
            {
                count++;
            }
        }
        return count;
    }

    public static int CountConsonants(string input)
    {
        if (input == null)
        {
            return 0;
        }
        int count = 0;
        string lowerWords = input.ToLower();
        foreach (char c in lowerWords)
        {
            if (c >= 'a' && c <= 'z' && !IsVowels(c))
            {
                count++;
            }
        }
        return count;
    }

    public static int GetLength(string input)
    {
        if(input == null)
        {
            return 0;
        }
        return input.Length;
    }
}
