using static System.Runtime.InteropServices.JavaScript.JSType;

namespace FileReverseFile;

internal class Program
{
    static void Main(string[] args)
    {
        Console.Write("Enter path to text file: ");
        string textFilePath = Console.ReadLine();

        if(!File.Exists(textFilePath))
        {
            Console.WriteLine("File not found.");
        }

        List<string> lines = new List<string>();

        try
        {
            using (FileStream fs = new FileStream(textFilePath, FileMode.Open, FileAccess.Read))
            using (StreamReader reader = new StreamReader(fs))
            {
                string line;
                while ((line = reader.ReadLine()) != null)
                {
                    lines.Add(line);
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error reading file: {ex.Message}");
        }

        lines.Reverse();

        string textFileName = Path.GetFileName(textFilePath);
        string textFileDirectory = textFilePath.Replace(textFileName, "");
        string newFile = "newFile.txt";
        string newFilePath = textFileDirectory + newFile;
        try
        {
           using(FileStream fs = new FileStream(newFilePath, FileMode.Create, FileAccess.Write))
           using (StreamWriter writer = new StreamWriter(fs))
           {
                foreach (string reversedLine in lines)
                {
                    writer.WriteLine(reversedLine);
                }
           }

            Console.WriteLine($"New file created: {newFilePath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error writing file: { ex.Message}");
        }
    }
}
