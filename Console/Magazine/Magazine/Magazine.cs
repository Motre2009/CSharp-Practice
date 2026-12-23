using System;

class Magazine
{
    private string _title;
    private int _employees;

    public string Title
    {
        get { return _title; }
        set { _title = value; }
    }

    public int Employees
    {
        get { return _employees; }
        set
        {
            if (value >= 0)
            {
                _employees = value;
            }
            else
            {
                _employees = 0;
            }
        }
    }

    public Magazine(string title, int employees)
    {
        Title = title;
        Employees = employees;
    }

    public static Magazine operator +(Magazine mag, int increase)
    {
        mag.Employees += increase;
        return mag;
    }

    public static Magazine operator -(Magazine mag, int decrease)
    {
        mag.Employees -= decrease;
        return mag;
    }

    public static bool operator ==(Magazine firstMagazine, Magazine secondMagazine)
    {
        if (firstMagazine == null && secondMagazine == null) { return true; }
        if (firstMagazine == null || secondMagazine == null) { return false; }
        return firstMagazine.Employees == secondMagazine.Employees;
    }

    public static bool operator !=(Magazine firstMagazine, Magazine secondMagazine)
    {
        return !(firstMagazine == secondMagazine);
    }

    public static bool operator <(Magazine firstMagazine, Magazine secondMagazine)
    {
        if (firstMagazine == null || secondMagazine == null) return false;
        return firstMagazine.Employees < secondMagazine.Employees;
    }

    public static bool operator >(Magazine firstMagazine, Magazine secondMagazine)
    {
        if (firstMagazine == null || secondMagazine == null) return false;
        return firstMagazine.Employees > secondMagazine.Employees;
    }

    public string print()
    {
        return "Magazine: " + Title + ", Employees: " + Employees;
    }
}

class Program
{
    static void Main()
    {
        Magazine firstMagazine = new Magazine("Science", 10);
        Magazine secondMagazine = new Magazine("Technology", 15);

        firstMagazine = firstMagazine + 5;
        Console.WriteLine(firstMagazine.print());

        secondMagazine = secondMagazine - 3;
        Console.WriteLine(secondMagazine.print());

        Console.WriteLine(firstMagazine == secondMagazine);
        Console.WriteLine(firstMagazine > secondMagazine);
        Console.WriteLine(firstMagazine != secondMagazine);
    }
}