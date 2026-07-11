namespace LINQPart2Task1;

internal class Program
{
    static void Main(string[] args)
    {
        var firms = new List<Firm>
        {
            new Firm
            {
                Name = "FoodTech",
                FoundationDate = new DateTime(2020, 1, 1),
                BusinessProfile = "IT",
                DirectorFullName = "James White",
                EmployeeCount = 150,
                Address = "London, UK"
            },
            new Firm
            {
                Name = "WhiteFood",
                FoundationDate = new DateTime(2021, 6, 15),
                BusinessProfile = "Marketing",
                DirectorFullName = "Robert Black",
                EmployeeCount = 200,
                Address = "London, UK"
            },
            new Firm
            {
                Name = "FoodMasters",
                FoundationDate = new DateTime(2023, 5, 10),
                BusinessProfile = "Marketing",
                DirectorFullName = "Sarah White",
                EmployeeCount = 120,
                Address = "London, UK"
            },
            new Firm
            {
                Name = "TechFood",
                FoundationDate = DateTime.Now,
                BusinessProfile = "IT",
                DirectorFullName = "John Smith",
                EmployeeCount = 50,
                Address = "Paris, FR"
            },
            new Firm
            {
                Name = "FoodMarket",
                FoundationDate = new DateTime(2019, 3, 25),
                BusinessProfile = "Retail",
                DirectorFullName = "Anna White",
                EmployeeCount = 180,
                Address = "London, UK"
            },
            new Firm
            {
                Name = "WhiteFoodIT",
                FoundationDate = new DateTime(2022, 11, 22),
                BusinessProfile = "IT",
                DirectorFullName = "Michael Black",
                EmployeeCount = 250,
                Address = "London, UK"
            }
        };

        Console.WriteLine("Information about all firms:");

        foreach (Firm firm in firms)
        {
            Console.WriteLine(firm.ToString());
        }

        var firmsWithFoodInName = firms.Where(f => f.Name.Contains("Food"));
        Console.WriteLine("\n2. Firms with 'Food' in name:");
        foreach (var firm in firmsWithFoodInName)
        {
            Console.WriteLine(firm.ToString());
        }

        var marketingFirms = firms.Where(f => f.BusinessProfile == "Marketing");
        Console.WriteLine("\n3. Firms in Marketing:");
        foreach (var firm in marketingFirms)
        {
            Console.WriteLine(firm.ToString());
        }

        var marketingOrITFirms = firms.Where(f => f.BusinessProfile == "Marketing" || f.BusinessProfile == "IT");
        Console.WriteLine("\n4. Firms in Marketing or IT:");
        foreach (var firm in marketingOrITFirms)
        {
            Console.WriteLine(firm.ToString());
        }

        var firmsWithMoreThan100Employees = firms.Where(f => f.EmployeeCount > 100);
        Console.WriteLine("\n5. Firms with more than 100 employees:");
        foreach (var firm in firmsWithMoreThan100Employees)
        {
            Console.WriteLine(firm.ToString());
        }

        var firmsWithEmployeesInRange = firms.Where(f => f.EmployeeCount >= 100 && f.EmployeeCount <= 300);
        Console.WriteLine("\n6. Firms with 100 to 300 employees:");
        foreach (var firm in firmsWithEmployeesInRange)
        {
            Console.WriteLine(firm.ToString());
        }

        var firmsInLondon = firms.Where(f => f.Address.Contains("London"));
        Console.WriteLine("\n7. Firms in London:");
        foreach (var firm in firmsInLondon)
        {
            Console.WriteLine(firm.ToString());
        }

        var firmsWithDirectorWhite = firms.Where(f => f.DirectorFullName.Contains("White"));
        Console.WriteLine("\n8. Firms with director's surname 'White':");
        foreach (var firm in firmsWithDirectorWhite)
        {
            Console.WriteLine(firm.ToString());
        }

        var currentDate = new DateTime(2025, 3, 25);
        var twoYearsAgo = currentDate.AddYears(-2);
        var firmsOlderThanTwoYears = firms.Where(f => f.FoundationDate < twoYearsAgo);
        Console.WriteLine("\n9. Firms founded more than 2 years ago (before " + twoYearsAgo.ToString("yyyy-MM-dd") + "):");
        foreach (var firm in firmsOlderThanTwoYears)
        {
            Console.WriteLine(firm.ToString());
        }

        var oneHundredTwentyThreeDaysAgo = currentDate.AddDays(-123);
        var firmsFounded123DaysAgo = firms.Where(f => f.FoundationDate == oneHundredTwentyThreeDaysAgo);
        Console.WriteLine("\n10. Firms founded exactly 123 days ago (" + oneHundredTwentyThreeDaysAgo.ToString("yyyy-MM-dd") + "):");
        foreach (var firm in firmsFounded123DaysAgo)
        {
            Console.WriteLine(firm.ToString());
        }

        var firmsWithDirectorBlackAndWhiteInName = firms.Where(f => f.DirectorFullName.Contains("Black") && f.Name.Contains("White"));
        Console.WriteLine("\n11. Firms with director's surname 'Black' and 'White' in name:");
        foreach (var firm in firmsWithDirectorBlackAndWhiteInName)
        {
            Console.WriteLine(firm.ToString());
        }
    }
}

