using System;
using System.IO;

namespace FileReplace
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Enter the search word: ");
            string searchWord = Console.ReadLine();
            Console.Write("Enter the replacement word: ");
            string replaceWord = Console.ReadLine();
            Console.Write("Enter the file path: ");
            string filePath = Console.ReadLine();

            if (!File.Exists(filePath))
            {
                File.WriteAllText(filePath, string.Empty);
            }

            string fileContent = File.ReadAllText(filePath);
            int replacementCount = 0;
            string updatedContent = ReplaceAll(fileContent, searchWord, replaceWord, ref replacementCount);
            File.WriteAllText(filePath, updatedContent);
            Console.WriteLine($"Replaced {replacementCount} occurrences.");
        }

        static string ReplaceAll(string text, string searchWord, string replaceWord, ref int count)
        {
            if (string.IsNullOrEmpty(searchWord))
                return text;

            int occurrences = 0;
            for (int i = 0; i <= text.Length - searchWord.Length;)
            {
                if (IsMatch(text, i, searchWord))
                {
                    occurrences++;
                    i += searchWord.Length;
                }
                else
                {
                    i++;
                }
            }
            count = occurrences;

            int newLength = text.Length - occurrences * searchWord.Length + occurrences * replaceWord.Length;
            char[] result = new char[newLength];

            int srcIndex = 0, destIndex = 0;
            while (srcIndex < text.Length)
            {
                if (srcIndex <= text.Length - searchWord.Length && IsMatch(text, srcIndex, searchWord))
                {
                    for (int j = 0; j < replaceWord.Length; j++)
                    {
                        result[destIndex++] = replaceWord[j];
                    }
                    srcIndex += searchWord.Length;
                }
                else
                {
                    result[destIndex++] = text[srcIndex++];
                }
            }
            return new string(result);
        }

        static bool IsMatch(string text, int index, string searchWord)
        {
            for (int j = 0; j < searchWord.Length; j++)
            {
                if (text[index + j] != searchWord[j])
                    return false;
            }
            return true;
        }
    }
}
