using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace CountPositiveSubsence;

internal class Program
{
    static void Main(string[] args)
    {
        try
        {
            string input = File.ReadAllText("notepad.txt").Trim();

            List<int> numbers = input
                .Split(new[] { ' ', ',', ';' }, StringSplitOptions.RemoveEmptyEntries)
                .Select(int.Parse)
                .ToList();

            Console.WriteLine($"Read {numbers.Count} numbers");

            int positiveSubsequenceLength = FindLongestPositiveSubsequence(numbers);
            Console.WriteLine($"Longest positive subsequence length: {positiveSubsequenceLength}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }

    static int FindLongestPositiveSubsequence(List<int> numbers)
    {
        int maxLength = 0;
        int currentLength = 0;

        foreach (var num in numbers.AsParallel().ToArray())
        {
            if (num > 0)
            {
                currentLength++;
                if (currentLength > maxLength)
                    maxLength = currentLength;
            }
            else
            {
                currentLength = 0;
            }
        }

        return maxLength;
    }
}