using System;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace MutexMechanism;

internal class Program
{
    private static readonly Mutex mutex = new Mutex();
    private static readonly Random random = new Random();

    static void Main(string[] args)
    {
        Task first = Task.Run(() => GenerateRandomNumbers("numbers.txt", 1000));

        Task second = first.ContinueWith(_ => FilterPrimes("numbers.txt", "primes.txt"));

        Task third = second.ContinueWith(_ => FilterPrimesEnding("primes.txt", "primes_ending_7.txt"));

        Task fourth = third.ContinueWith(_ => ReportCompletion("numbers.txt", "report.txt"));

        fourth.Wait();

        Console.WriteLine("All threads have completed. Files have been created.");
        Console.ReadLine();
    }

    private static void GenerateRandomNumbers(string filePath, int count)
    {
        mutex.WaitOne();
        try
        {
            using StreamWriter writer = new StreamWriter(filePath, false); 
            for (int i = 0; i < count; i++)
            {
                int number;
                number = random.Next(1, 1000); 
                writer.WriteLine(number);
            }
            Console.WriteLine($"First thread: created {count} random numbers in {filePath}");
        }
        finally
        {
            mutex.ReleaseMutex();
        }
    }

    private static void FilterPrimes(string inputFile, string outputFile)
    {
        mutex.WaitOne();
        try
        {
            if (!File.Exists(inputFile))
            {
                Console.WriteLine("File with numbers not found!");
                return;
            }

            var lines = File.ReadAllLines(inputFile);
            var primes = lines
                .Select(line => int.TryParse(line, out int n) ? n : 0)
                .Where(IsPrime)
                .ToArray();

            File.WriteAllLines(outputFile, primes.Select(n => n.ToString()));
            Console.WriteLine($"Second thread: writed {primes.Length} prime numbers in {outputFile}");
        }
        finally
        {
            mutex.ReleaseMutex();
        }
    }

    private static void FilterPrimesEnding(string inputFile, string outputFile)
    {
        mutex.WaitOne();
        try
        {
            if (!File.Exists(inputFile))
            {
                Console.WriteLine("File with numbers not found!");
                return;
            }

            var lines = File.ReadAllLines(inputFile);
            var filtered = lines
                .Select(line => int.TryParse(line, out int n) ? n : 0)
                .Where(n => n % 10 == 7)
                .ToArray();

            File.WriteAllLines(outputFile, filtered.Select(n => n.ToString()));
            Console.WriteLine($"Third thread: writed {filtered.Length} numbers, ending in 7 in {outputFile}");
        }
        finally
        {
            mutex.ReleaseMutex();
        }
    }

    private static bool IsPrime(int n)
    {
        if (n < 2) return false;
        for (int i = 2; i <= Math.Sqrt(n); i++)
            if (n % i == 0) return false;
        return true;
    }

    private static void ReportCompletion(string numbersFile, string reportFile)
    {
        mutex.WaitOne();
        try
        {
            using (StreamWriter writer = new StreamWriter(reportFile, false))
            {
                writer.WriteLine("===== Report on generated files =====\n");

                if (File.Exists(numbersFile))
                {
                    string[] numbers = File.ReadAllLines(numbersFile);
                    long size = new FileInfo(numbersFile).Length;

                    writer.WriteLine($"File: {numbersFile}");
                    writer.WriteLine($"Number of entries: {numbers.Length}");
                    writer.WriteLine($"File size: {size} bytes");
                    writer.WriteLine("Contents:");
                    writer.WriteLine(string.Join(", ", numbers));
                    writer.WriteLine(new string('-', 40));
                }

                if (File.Exists("primes.txt"))
                {
                    string[] primes = File.ReadAllLines("primes.txt");
                    long size = new FileInfo("primes.txt").Length;

                    writer.WriteLine($"File: primes.txt");
                    writer.WriteLine($"Number of entries: {primes.Length}");
                    writer.WriteLine($"File size: {size} bytes");
                    writer.WriteLine("Contents:");
                    writer.WriteLine(string.Join(", ", primes));
                    writer.WriteLine(new string('-', 40));
                }

                if (File.Exists("primes_ending_7.txt"))
                {
                    string[] primes7 = File.ReadAllLines("primes_ending_7.txt");
                    long size = new FileInfo("primes_ending_7.txt").Length;

                    writer.WriteLine($"File: primes_ending_7.txt");
                    writer.WriteLine($"Number of entries: {primes7.Length}");
                    writer.WriteLine($"File size: {size} bytes");
                    writer.WriteLine("Contents:");
                    writer.WriteLine(string.Join(", ", primes7));
                    writer.WriteLine(new string('-', 40));
                }
            }

            Console.WriteLine("Fourth thread: Report saved to report.txt");
        }
        finally
        {
            mutex.ReleaseMutex();
        }
    }


}
