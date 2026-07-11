using System.Text.RegularExpressions;

namespace FileModerator;

internal class Program
{
    static void Main(string[] args)
    {
        Console.Write("Enter path to text file: ");
        string textFilePath = Console.ReadLine();
        Console.Write("Enter path to moderation words file: ");
        string moderationWordsFilePath = Console.ReadLine();

        try
        {
            string text = File.ReadAllText(textFilePath);
            string moderationWordsContent = File.ReadAllText(moderationWordsFilePath);
            string[] wordsToModerate = moderationWordsContent.Split(new char[] { ' ', '\t', '\r', '\n' });
            foreach (string word in wordsToModerate)
            {
                string pattern = $"{Regex.Escape(word)}";
                string replacement = new string('*', word.Length);
                text = Regex.Replace(text, pattern, replacement, RegexOptions.IgnoreCase);
            }
            string outputFilePath = "result.txt";
            File.WriteAllText(outputFilePath, text);
            Console.WriteLine($"Moderated text saved in file: {outputFilePath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}
