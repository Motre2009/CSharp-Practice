namespace MuzicalInstrument;

class MusicalInstrument
{
    protected string _sound;
    protected string _show;
    protected string _desc;
    protected string _history;

    public MusicalInstrument(string sound, string desc, string show, string history)
    {
        _sound = sound;
        _desc = desc;
        _show = show;
        _history = history;
    }

    public virtual void Sound()
    {
        Console.WriteLine(_sound);
    }

    public virtual void Show()
    {
        Console.WriteLine(_show);
    }

    public virtual void Desc()
    {
        Console.WriteLine(_desc);
    }

    public virtual void History()
    {
        Console.WriteLine(_history);
    }
}

class Violin : MusicalInstrument
{
    public Violin(string sound, string desc, string show, string history)
        : base(sound, desc, show, history) { }
}

class Trombone : MusicalInstrument
{
    public Trombone(string sound, string desc, string show, string history)
        : base(sound, desc, show, history) { }
}

class Ukulele : MusicalInstrument
{
    public Ukulele(string sound, string desc, string show, string history)
        : base(sound, desc, show, history) { }
}

class Cello : MusicalInstrument
{
    public Cello(string sound, string desc, string show, string history)
        : base(sound, desc, show, history) { }
}

internal class Program
{
    static void Main()
    {
        MusicalInstrument violin = new Violin("Squeak-squeak", "String instrument", "Violin", "History of the violin");
        violin.Show();
        violin.Sound();
        violin.Desc();
        violin.History();

        MusicalInstrument trombone = new Trombone("Toot-toot", "Brass instrument", "Trombone", "History of the trombone");
        trombone.Show();
        trombone.Sound();
        trombone.Desc();
        trombone.History();

        MusicalInstrument ukulele = new Ukulele("Plink-plink", "String instrument", "Ukulele", "History of the ukulele");
        ukulele.Show();
        ukulele.Sound();
        ukulele.Desc();
        ukulele.History();

        MusicalInstrument cello = new Cello("Hum-hum", "String instrument", "Cello", "History of the cello");
        cello.Show();
        cello.Sound();
        cello.Desc();
        cello.History();
    }
}