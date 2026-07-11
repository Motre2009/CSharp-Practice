namespace ExtensionLengthLastWord;

internal class Program
{
    static void Main()
    {
        Console.WriteLine("Hello World".LastWordLength());     
        Console.WriteLine("  Multiple   spaces  ".LastWordLength()); 
        Console.WriteLine("".LastWordLength());              
        Console.WriteLine("OneWord".LastWordLength());     
    }
}
