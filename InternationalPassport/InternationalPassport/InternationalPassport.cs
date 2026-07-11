using System;

class InternationalPassport
{
    public string FullName { get; private set; }
    public string PassportNumber { get; private set; }
    public DateTime ReleaseDate { get; private set; }

    public InternationalPassport(string fullName, string passportNumber, DateTime releaseDate)
    {
        if (string.IsNullOrWhiteSpace(fullName))
        {
            throw new ArgumentException("Full name cannot be empty.");
        }
        if (passportNumber.Length != 9 || !IsNumeric(passportNumber))
        {
            throw new ArgumentException("Passport number must be a 9-digit number.");
        }
        if (releaseDate > DateTime.Now)
        {
            throw new ArgumentException("Release date cannot be in the future.");
        }

        FullName = fullName;
        PassportNumber = passportNumber;
        ReleaseDate = releaseDate;
    }

    private static bool IsNumeric(string str)
    {
        foreach (char c in str)
        {
            if (!char.IsDigit(c))
                return false;
        }
        return true;
    }

    public void Print()
    {
        Console.WriteLine("International Passport Information: ");
        Console.WriteLine("Full Name: " + FullName);
        Console.WriteLine("Passport Number: " + PassportNumber);
        Console.WriteLine("Release Date: " + ReleaseDate + " dd/MM/yyyy");
    }

    static void Main()
    {
        try
        {
            Console.Write("Enter your full name: ");
            string fullName = Console.ReadLine();

            Console.Write("Enter your passport number (9 digits): ");
            string passportNumber = Console.ReadLine();

            Console.Write("Enter your release date (yyyy-mm-dd): ");
            DateTime releaseDate = DateTime.Parse(Console.ReadLine());

            var passport = new InternationalPassport(fullName, passportNumber, releaseDate);
            passport.Print();
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}
