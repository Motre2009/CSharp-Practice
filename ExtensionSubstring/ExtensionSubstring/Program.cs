namespace ExtensionSubstring;

internal class Program
{
    static void Main(string[] args)
    {
        string mainStr = "Hello World";
        string subStr1 = "World";
        string subStr2 = "World";

        Console.WriteLine($"String: {mainStr}\nContains: {subStr1}\n{mainStr.Substring(subStr1)}");
        Console.WriteLine($"String: {mainStr}\nContains: {subStr2}\n{mainStr.Substring(subStr2)}");
    }
}
