namespace ProcessChildSearchWord;

internal class Program
{
    static void Main(string[] args)
    {
        if (args.Length != 2)
        {
            Console.WriteLine("Usage: ProcessChildSearchWord <file-path> <search-word>");
            return;
        }

        string filePath = args[0];
        string searchWord = args[1];

        if (!File.Exists(filePath))
        {
            Console.WriteLine($"File not found: {filePath}");
            return;
        }

        string text = File.ReadAllText(filePath);

        int count = 0;
        int pos = 0;

        while (true)
        {
            int index = text.IndexOf(searchWord, pos);
            if (index == -1) break;
            count++;
            pos = index + searchWord.Length;
        }

        Console.WriteLine(count);

    }
}
