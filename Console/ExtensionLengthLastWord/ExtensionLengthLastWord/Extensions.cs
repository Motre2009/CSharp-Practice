namespace ExtensionLengthLastWord;

public static class Extensions
{
    public static int LastWordLength(this string str)
    {
        if (string.IsNullOrEmpty(str)) return 0;

        int length = 0;
        bool inWord = false;

        for (int i = str.Length - 1; i >= 0; i--)
        {
            if (!char.IsWhiteSpace(str[i]))
            {
                inWord = true;
                length++;
            }
            else if (inWord)
            {
                return length;
            }
        }

        return length;
    }
}
