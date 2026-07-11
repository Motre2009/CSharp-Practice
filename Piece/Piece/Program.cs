namespace Piece;

internal class Program
{
    static void Main(string[] args)
    {
        Piece[] pieces = new Piece[]
            {
                new Piece("Hamlet", "William Shakespeare", "Tragedy", 1601),
                new Piece("Tartuffe", "Molière", "Comedy / Satire", 1664),
                new Piece("Faust", "Johann Wolfgang von Goethe", "Tragedy / Philosophical Drama", 1808),
                new Piece("Pygmalion", "George Bernard Shaw", "Comedy / Social Satire", 1913),
                new Piece("Waiting for Godot", "Samuel Beckett", "Absurdist Drama", 1953),
            };

        foreach (var piece in pieces)
        {
            piece.PrintInfo();
        }

        Console.WriteLine("\nDeleting objects and invoking destructors...\n");

        pieces = null;
    }
}
