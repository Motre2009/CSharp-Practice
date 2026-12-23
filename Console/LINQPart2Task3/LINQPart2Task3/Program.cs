namespace LINQPart2Task3;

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
                    EmployeeCount = 3,
                    Address = "London, UK",
                    Employees = new List<Employee>
                    {
                        new Employee { FullName = "John Doe", Position = "Manager", NumberPhone = 234567890, Gmail = "john.doe@gmail.com", Salary = 4000 },
                        new Employee { FullName = "Lionel Messi", Position = "Developer", NumberPhone = 231234567, Gmail = "lionel.messi@gmail.com", Salary = 5000 },
                        new Employee { FullName = "Diana Ross", Position = "Designer", NumberPhone = 239876543, Gmail = "di.ross@gmail.com", Salary = 4500 }
                    }
                },
                new Firm
                {
                    Name = "WhiteFood",
                    FoundationDate = new DateTime(2021, 6, 15),
                    BusinessProfile = "Marketing",
                    DirectorFullName = "Robert Black",
                    EmployeeCount = 2,
                    Address = "London, UK",
                    Employees = new List<Employee>
                    {
                        new Employee { FullName = "Lionel Messi", Position = "Manager", NumberPhone = 235678901, Gmail = "lionel.manager@gmail.com", Salary = 6000 },
                        new Employee { FullName = "Dina White", Position = "Analyst", NumberPhone = 231111222, Gmail = "di.white@gmail.com", Salary = 5500 }
                    }
                },
                new Firm
                {
                    Name = "FoodMasters",
                    FoundationDate = new DateTime(2023, 5, 10),
                    BusinessProfile = "Marketing",
                    DirectorFullName = "Sarah White",
                    EmployeeCount = 120,
                    Address = "London, UK",
                    Employees = new List<Employee>
                    {
                        new Employee { FullName = "Steve Jobs", Position = "CEO", NumberPhone = 237654987, Gmail = "steve.jobs@gmail.com", Salary = 7000 },
                        new Employee { FullName = "Emma Watson", Position = "Marketing Specialist", NumberPhone = 239874561, Gmail = "emma.watson@gmail.com", Salary = 5000 }
                    }
                },
                new Firm
                {
                    Name = "TechFood",
                    FoundationDate = DateTime.Now,
                    BusinessProfile = "IT",
                    DirectorFullName = "John Smith",
                    EmployeeCount = 50,
                    Address = "Paris, FR",
                    Employees = new List<Employee>
                    {
                        new Employee { FullName = "Mark Zuckerberg", Position = "CTO", NumberPhone = 231235678, Gmail = "mark.zuck@gmail.com", Salary = 8000 },
                        new Employee { FullName = "Sophia Turner", Position = "Developer", NumberPhone = 232987654, Gmail = "sophia.turner@gmail.com", Salary = 5500 }
                    }
                },
                new Firm
                {
                    Name = "FoodMarket",
                    FoundationDate = new DateTime(2019, 3, 25),
                    BusinessProfile = "Retail",
                    DirectorFullName = "Anna White",
                    EmployeeCount = 180,
                    Address = "London, UK",
                    Employees = new List<Employee>
                    {
                        new Employee { FullName = "Chris Evans", Position = "Store Manager", NumberPhone = 238765432, Gmail = "chris.evans@gmail.com", Salary = 4500 },
                        new Employee { FullName = "Jessica Alba", Position = "Sales Manager", NumberPhone = 239111222, Gmail = "jessica.alba@gmail.com", Salary = 4800 }
                    }
                },
                new Firm
                {
                    Name = "WhiteFoodIT",
                    FoundationDate = new DateTime(2022, 11, 22),
                    BusinessProfile = "IT",
                    DirectorFullName = "Michael Black",
                    EmployeeCount = 250,
                    Address = "London, UK",
                    Employees = new List<Employee>
                    {
                        new Employee { FullName = "Elon Musk", Position = "Lead Engineer", NumberPhone = 230987654, Gmail = "elon.musk@gmail.com", Salary = 9000 },
                        new Employee { FullName = "Natalie Portman", Position = "Product Manager", NumberPhone = 232345678, Gmail = "natalie.portman@gmail.com", Salary = 7000 }
                    }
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

        var foodTechEmployees = firms.FirstOrDefault(f => f.Name == "FoodTech")?.Employees;
        Console.WriteLine("\n1. Employees of 'FoodTech':");
        foreach (var employee in foodTechEmployees)
        {
            Console.WriteLine(employee.ToString());
        }

        var highSalaryEmployees = foodTechEmployees?.Where(e => e.Salary > 4500);
        Console.WriteLine("\n2. Employees with salary greater than 4500:");
        foreach (var employee in highSalaryEmployees)
        {
            Console.WriteLine(employee.ToString());
        }

        var managerEmployees = firms.SelectMany(f => f.Employees).Where(e => e.Position == "Manager");
        Console.WriteLine("\n3. Employees with 'Manager' position:");
        foreach (var employee in managerEmployees)
        {
            Console.WriteLine(employee.ToString());
        }

        var employeesPhoneStartsWith23 = firms.SelectMany(f => f.Employees).Where(e => e.NumberPhone.ToString().StartsWith("23"));
        Console.WriteLine("\n4. Employees with phone number starting with '23':");
        foreach (var employee in employeesPhoneStartsWith23)
        {
            Console.WriteLine(employee.ToString());
        }

        var employeesEmailStartsWithDi = firms.SelectMany(f => f.Employees).Where(e => e.Gmail.StartsWith("di"));
        Console.WriteLine("\n5. Employees with email starting with 'di':");
        foreach (var employee in employeesEmailStartsWithDi)
        {
            Console.WriteLine(employee.ToString());
        }

        var employeesWithNameLionel = firms.SelectMany(f => f.Employees).Where(e => e.FullName.Contains("Lionel"));
        Console.WriteLine("\n6. Employees with the name 'Lionel':");
        foreach (var employee in employeesWithNameLionel)
        {
            Console.WriteLine(employee.ToString());
        }
    }
}
