namespace ExtensionWordInString;

public static class Extensions
{
    public static int WordCount(this string str)
    {
        if (string.IsNullOrEmpty(str)) return 0;

        int count = 0;
        bool inWord = false;

        foreach (char c in str)
        {
            if (char.IsWhiteSpace(c))
            {
                inWord = false;
            }
            else if (!inWord)
            {
                inWord = true;
                count++;
            }
        }

        return count;
    }
}
