namespace ExtensionSubstring;

static class Extension
{
    public static bool Substring(this string str, string substring) 
    {
        if (str == null) throw new ArgumentNullException(str);
        if (substring == null) throw new ArgumentNullException(substring);

        if (substring.Length == 0) return true;

        int strLength = str.Length;
        int substringLength = substring.Length;

        if (substring.Length > strLength) return false;

        for (int i = 0; i <= strLength; i++)
        {
            bool isMatch = true;
            for (int j = 0; j < substringLength; j++)
            {
                isMatch = isMatch && (str[i + j] == substring[j]);
            }
            if (isMatch)
                return true;
        }
        return false;
    }
}
