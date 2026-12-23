using System.Diagnostics;

namespace ProcessSearchWord;

internal class Program
{
    static void Main(string[] args)
    {
        string fileOpen = @"C:\Users\admin\Downloads\notepad.txt";

        if (!File.Exists(fileOpen))
        {
            Console.WriteLine($"File '{fileOpen}' does not exist.");
            return;
        }

        try
        {
            Console.WriteLine("File path: ");
            string filePath = Console.ReadLine();
            Console.WriteLine("Word: ");
            string word = Console.ReadLine();

            Process process = new Process();
            process.StartInfo.FileName = @"C:\Users\admin\source\repos\ProcessChildSearchWord\ProcessChildSearchWord\bin\Debug\net8.0\ProcessChildSearchWord.exe";
            process.StartInfo.Arguments = $"\"{filePath}\" {word}";
            process.StartInfo.UseShellExecute = false;
            process.StartInfo.CreateNoWindow = false;
            process.StartInfo.RedirectStandardOutput = true;

            process.Start();

            string result = process.StandardOutput.ReadToEnd();
            Console.WriteLine($"Result: {result}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}