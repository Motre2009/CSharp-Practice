using System.Diagnostics;

namespace ProcessPlayAndExit;

internal class Program
{
    static void Main(string[] args)
    {
        string fileToOpen = @"C:\Users\admin\Downloads\notepad.txt";

        if (!File.Exists(fileToOpen))
        {
            Console.WriteLine($"File '{fileToOpen}' not found.");
            return;
        }

        try
        {
            Process process = new Process();
            process.StartInfo.FileName = "notepad.exe";
            process.StartInfo.Arguments = $"\"{fileToOpen}\"";
            process.StartInfo.UseShellExecute = false;
            process.StartInfo.CreateNoWindow = false;

            process.Start();

            Console.WriteLine("Choose action:");
            Console.WriteLine("1. Wait for the process to exit");
            Console.WriteLine("2. Kill process");

            string choice = Console.ReadLine();

            if (choice == "1")
            {
                process.WaitForExit();
                Console.WriteLine($"Process has exited. Exit code: {process.ExitCode}");
            }
            else if(choice == "2")
            {
                process.Kill();
                process.WaitForExit();
                Console.WriteLine("Exiting immediately without waiting for the process.");
            }
            else
            {
                Console.WriteLine("Invalid choice. Exiting.");
            }
            
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}

