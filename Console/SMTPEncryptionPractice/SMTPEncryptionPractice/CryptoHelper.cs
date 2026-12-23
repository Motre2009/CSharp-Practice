using System.Text;

namespace SMTPEncryptionPractice;

public static class CryptoHelper
{
    public static string Encrypt(string text, int key)
    {
        StringBuilder result = new StringBuilder();

        foreach (char c in text)
        {
            if (char.IsLetter(c))
            {
                char offset = char.IsUpper(c) ? 'A' : 'a';
                char encrypted = (char)(((c - offset + key) % 26) + offset);
                result.Append(encrypted);
            }
            else
            {
                result.Append(c);
            }
        }

        return result.ToString();
    }

    public static string Decrypt(string text, int key)
    {
        return Encrypt(text, 26 - (key % 26));
    }
}