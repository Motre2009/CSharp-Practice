using Microsoft.Data.Sqlite;
using System.Data;

namespace Warehouse;


internal class Program
{
    private static string _connectionString = "Data Source=C:\\Project SQL\\Warehouse\\warehouse.db";
    private static IDbConnection connection;

    static void Main(string[] args)
    {
        connection = new SqliteConnection(_connectionString);

        try
        {
            connection.Open();
            Console.WriteLine("Успішне підключення до бази даних.");

            bool exit = false;

            while (!exit)
            {
                Console.WriteLine("\n--- МЕНЮ ---");
                Console.WriteLine("1. Показати всі товари");
                Console.WriteLine("2. Показати всі типи товарів");
                Console.WriteLine("3. Показати всіх постачальників");
                Console.WriteLine("4. Додати новий товар");
                Console.WriteLine("5. Додати новий тип товару");
                Console.WriteLine("6. Додати нового постачальника");
                Console.WriteLine("7. Оновити товар");
                Console.WriteLine("8. Оновити тип товару");
                Console.WriteLine("9. Оновити постачальника");
                Console.WriteLine("10. Видалити товар");
                Console.WriteLine("11. Видалити тип товару");
                Console.WriteLine("12. Видалити постачальника");
                Console.WriteLine("13. Постачальник з найбільшою кількістю товарів");
                Console.WriteLine("14. Постачальник з найменшою кількістю товарів");
                Console.WriteLine("15. Тип товару з найбільшою кількістю товарів");
                Console.WriteLine("16. Тип товару з найменшою кількістю товарів");
                Console.WriteLine("17. Показати товари старше N днів");
                Console.WriteLine("0. Вийти");

                Console.Write("Ваш вибір: ");
                var choice = Console.ReadLine();

                switch (choice)
                {
                    case "1": ShowAllProducts(); break;
                    case "2": ShowAllTypes(); break;
                    case "3": ShowAllSuppliers(); break;
                    case "4":
                        Console.Write("Назва товару: ");
                        var name = Console.ReadLine();
                        Console.Write("ID типу товару: ");
                        var typeId = int.Parse(Console.ReadLine());
                        Console.Write("ID постачальника: ");
                        var supplierId = int.Parse(Console.ReadLine());
                        Console.Write("Кількість: ");
                        var quantity = int.Parse(Console.ReadLine());
                        Console.Write("Собівартість: ");
                        var cost = double.Parse(Console.ReadLine());
                        Console.Write("Дата постачання (YYYY-MM-DD): ");
                        var supplyDate = Console.ReadLine();
                        InsertProduct(name, typeId, supplierId, quantity, cost, supplyDate);
                        break;
                    case "5":
                        Console.Write("Назва типу товару: ");
                        InsertProductType(Console.ReadLine());
                        break;
                    case "6":
                        Console.Write("Назва постачальника: ");
                        InsertSupplier(Console.ReadLine());
                        break;
                    case "7":
                        Console.Write("ID товару для оновлення: ");
                        var productId = int.Parse(Console.ReadLine());
                        Console.Write("Нова назва товару: ");
                        name = Console.ReadLine();
                        Console.Write("ID типу товару: ");
                        typeId = int.Parse(Console.ReadLine());
                        Console.Write("ID постачальника: ");
                        supplierId = int.Parse(Console.ReadLine());
                        Console.Write("Кількість: ");
                        quantity = int.Parse(Console.ReadLine());
                        Console.Write("Собівартість: ");
                        cost = double.Parse(Console.ReadLine());
                        Console.Write("Дата постачання (YYYY-MM-DD): ");
                        supplyDate = Console.ReadLine();
                        UpdateProduct(productId, name, typeId, supplierId, quantity, cost, supplyDate);
                        break;
                    case "8":
                        Console.Write("ID типу товару для оновлення: ");
                        typeId = int.Parse(Console.ReadLine());
                        Console.Write("Нова назва типу: ");
                        UpdateProductType(typeId, Console.ReadLine());
                        break;
                    case "9":
                        Console.Write("ID постачальника для оновлення: ");
                        supplierId = int.Parse(Console.ReadLine());
                        Console.Write("Нова назва постачальника: ");
                        UpdateSupplier(supplierId, Console.ReadLine());
                        break;
                    case "10":
                        Console.Write("ID товару для видалення: ");
                        DeleteProduct(int.Parse(Console.ReadLine()));
                        break;
                    case "11":
                        Console.Write("ID типу товару для видалення: ");
                        DeleteProductType(int.Parse(Console.ReadLine()));
                        break;
                    case "12":
                        Console.Write("ID постачальника для видалення: ");
                        DeleteSupplier(int.Parse(Console.ReadLine()));
                        break;
                    case "13": ShowSupplierWithMaxTotalQuantity(); break;
                    case "14": ShowSupplierWithMinTotalQuantity(); break;
                    case "15": ShowProductTypeWithMaxTotalQuantity(); break;
                    case "16": ShowProductTypeWithMinTotalQuantity(); break;
                    case "17":
                        Console.Write("Введіть кількість днів: ");
                        ShowProductsOlderThanDays(int.Parse(Console.ReadLine()));
                        break;
                    case "0":
                        exit = true;
                        break;
                    default:
                        Console.WriteLine("Невідома команда.");
                        break;
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Помилка підключення: " + ex.Message);
        }
        finally
        {
            connection.Close();
        }
    }

    static void ShowAllProducts()
    {
        using (var cmd = connection.CreateCommand())
        {
            cmd.CommandText = "SELECT Products.Id, Products.Name, ProductTypes.Name, Suppliers.Name, Quantity, Cost, SupplyDate FROM Products JOIN ProductTypes ON Products.TypeId = ProductTypes.Id JOIN Suppliers ON Products.SupplierId = Suppliers.Id";
            using (var reader = cmd.ExecuteReader())
            {
                while (reader.Read())
                    Console.WriteLine($"{reader[0]} | {reader[1]} | {reader[2]} | {reader[3]} | {reader[4]} | {reader[5]} | {reader[6]}");
            }
        }
    }


    static void ShowAllTypes()
    {
        using (var cmd = connection.CreateCommand())
        {
            cmd.CommandText = "SELECT Id, Name FROM ProductTypes";
            using (var reader = cmd.ExecuteReader())
            {
                while (reader.Read())
                    Console.WriteLine($"{reader[0]} | {reader[1]}");
            }
        }
    }

    static void ShowAllSuppliers()
    {
        using (var cmd = connection.CreateCommand())
        {
            cmd.CommandText = "SELECT Id, Name FROM Suppliers";
            using (var reader = cmd.ExecuteReader())
            {
                while (reader.Read())
                    Console.WriteLine($"{reader[0]} | {reader[1]}");
            }
        }
    }

    static void InsertProduct(string name, int typeId, int supplierId, int quantity, double cost, string supplyDate)
    {
        using (var cmd = connection.CreateCommand())
        {
            cmd.CommandText = "INSERT INTO Products (Name, TypeId, SupplierId, Quantity, Cost, SupplyDate) VALUES (@name, @typeId, @supplierId, @quantity, @cost, @supplyDate)";
            cmd.Parameters.Add(new SqliteParameter("@name", name));
            cmd.Parameters.Add(new SqliteParameter("@typeId", typeId));
            cmd.Parameters.Add(new SqliteParameter("@supplierId", supplierId));
            cmd.Parameters.Add(new SqliteParameter("@quantity", quantity));
            cmd.Parameters.Add(new SqliteParameter("@cost", cost));
            cmd.Parameters.Add(new SqliteParameter("@supplyDate", supplyDate));
            cmd.ExecuteNonQuery();
        }
    }

    static void InsertProductType(string name)
    {
        using (var cmd = connection.CreateCommand())
        {
            cmd.CommandText = "INSERT INTO ProductTypes (Name) VALUES (@name)";
            cmd.Parameters.Add(new SqliteParameter("@name", name));
            cmd.ExecuteNonQuery();
        }
    }

    static void InsertSupplier(string name)
    {
        using (var cmd = connection.CreateCommand())
        {
            cmd.CommandText = "INSERT INTO Suppliers (Name) VALUES (@name)";
            cmd.Parameters.Add(new SqliteParameter("@name", name));
            cmd.ExecuteNonQuery();
        }
    }

    static void UpdateProduct(int productId, string name, int typeId, int supplierId, int quantity, double cost, string supplyDate)
    {
        using (var cmd = connection.CreateCommand())
        {
            cmd.CommandText = "UPDATE Products SET Name=@name, TypeId=@typeId, SupplierId=@supplierId, Quantity=@quantity, Cost=@cost, SupplyDate=@supplyDate WHERE Id=@id";
            cmd.Parameters.Add(new SqliteParameter("@name", name));
            cmd.Parameters.Add(new SqliteParameter("@typeId", typeId));
            cmd.Parameters.Add(new SqliteParameter("@supplierId", supplierId));
            cmd.Parameters.Add(new SqliteParameter("@quantity", quantity));
            cmd.Parameters.Add(new SqliteParameter("@cost", cost));
            cmd.Parameters.Add(new SqliteParameter("@supplyDate", supplyDate));
            cmd.Parameters.Add(new SqliteParameter("@id", productId));
            cmd.ExecuteNonQuery();
        }
    }

    static void UpdateProductType(int typeId, string name)
    {
        using (var cmd = connection.CreateCommand())
        {
            cmd.CommandText = "UPDATE ProductTypes SET Name=@name WHERE Id=@id";
            cmd.Parameters.Add(new SqliteParameter("@name", name));
            cmd.Parameters.Add(new SqliteParameter("@id", typeId));
            cmd.ExecuteNonQuery();
        }
    }

    static void UpdateSupplier(int supplierId, string name)
    {
        using (var cmd = connection.CreateCommand())
        {
            cmd.CommandText = "UPDATE Suppliers SET Name=@name WHERE Id=@id";
            cmd.Parameters.Add(new SqliteParameter("@name", name));
            cmd.Parameters.Add(new SqliteParameter("@id", supplierId));
            cmd.ExecuteNonQuery();
        }
    }

    static void DeleteProduct(int productId)
    {
        using (var cmd = connection.CreateCommand())
        {
            cmd.CommandText = "DELETE FROM Products WHERE Id=@id";
            cmd.Parameters.Add(new SqliteParameter("@id", productId));
            cmd.ExecuteNonQuery();
        }
    }

    static void DeleteProductType(int typeId)
    {
        using (var cmd = connection.CreateCommand())
        {
            cmd.CommandText = "DELETE FROM ProductTypes WHERE Id=@id";
            cmd.Parameters.Add(new SqliteParameter("@id", typeId));
            cmd.ExecuteNonQuery();
        }
    }

    static void DeleteSupplier(int supplierId)
    {
        using (var cmd = connection.CreateCommand())
        {
            cmd.CommandText = "DELETE FROM Suppliers WHERE Id=@id";
            cmd.Parameters.Add(new SqliteParameter("@id", supplierId));
            cmd.ExecuteNonQuery();
        }
    }

    static void ShowSupplierWithMaxTotalQuantity()
    {
        using (var cmd = connection.CreateCommand())
        {
            cmd.CommandText = "SELECT Suppliers.Name, SUM(Products.Quantity) FROM Products JOIN Suppliers ON Products.SupplierId = Suppliers.Id GROUP BY Suppliers.Name ORDER BY SUM(Products.Quantity) DESC LIMIT 1";
            using (var reader = cmd.ExecuteReader())
            {
                if (reader.Read())
                    Console.WriteLine($"Постачальник з найбільшою кількістю товарів: {reader[0]} ({reader[1]})");
            }
        }
    }

    static void ShowSupplierWithMinTotalQuantity()
    {
        using (var cmd = connection.CreateCommand())
        {
            cmd.CommandText = "SELECT Suppliers.Name, SUM(Products.Quantity) FROM Products JOIN Suppliers ON Products.SupplierId = Suppliers.Id GROUP BY Suppliers.Name ORDER BY SUM(Products.Quantity) ASC LIMIT 1";
            using (var reader = cmd.ExecuteReader())
            {
                if (reader.Read())
                    Console.WriteLine($"Постачальник з найменшою кількістю товарів: {reader[0]} ({reader[1]})");
            }
        }
    }

    static void ShowProductTypeWithMaxTotalQuantity()
    {
        using (var cmd = connection.CreateCommand())
        {
            cmd.CommandText = "SELECT ProductTypes.Name, SUM(Products.Quantity) FROM Products JOIN ProductTypes ON Products.TypeId = ProductTypes.Id GROUP BY ProductTypes.Name ORDER BY SUM(Products.Quantity) DESC LIMIT 1";
            using (var reader = cmd.ExecuteReader())
            {
                if (reader.Read())
                    Console.WriteLine($"Тип товару з найбільшою кількістю: {reader[0]} ({reader[1]})");
            }
        }
    }

    static void ShowProductTypeWithMinTotalQuantity()
    {
        using (var cmd = connection.CreateCommand())
        {
            cmd.CommandText = "SELECT ProductTypes.Name, SUM(Products.Quantity) FROM Products JOIN ProductTypes ON Products.TypeId = ProductTypes.Id GROUP BY ProductTypes.Name ORDER BY SUM(Products.Quantity) ASC LIMIT 1";
            using (var reader = cmd.ExecuteReader())
            {
                if (reader.Read())
                    Console.WriteLine($"Тип товару з найменшою кількістю: {reader[0]} ({reader[1]})");
            }
        }
    }

    static void ShowProductsOlderThanDays(int days)
    {
        using (var cmd = connection.CreateCommand())
        {
            cmd.CommandText = "SELECT Id, Name, SupplyDate FROM Products WHERE julianday('now') - julianday(SupplyDate) > @days";
            cmd.Parameters.Add(new SqliteParameter("@days", days));
            using (var reader = cmd.ExecuteReader())
            {
                while (reader.Read())
                    Console.WriteLine($"{reader[0]} | {reader[1]} | {reader[2]}");
            }
        }
    }
}
