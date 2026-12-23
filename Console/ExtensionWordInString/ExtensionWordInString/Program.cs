namespace ExtensionWordInString;

internal class Program
{
    static void Main()
    {
        Console.WriteLine("Hello World".WordCount());      
        Console.WriteLine("  Multiple   spaces  ".WordCount());
        Console.WriteLine("".WordCount());                
        Console.WriteLine("OneWord".WordCount());       
    }
}
