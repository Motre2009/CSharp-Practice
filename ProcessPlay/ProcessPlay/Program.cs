using System.Diagnostics;

namespace ProcessPlay;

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
            process.WaitForExit(); 

            Console.WriteLine($"Exit: {process.ExitCode}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}
