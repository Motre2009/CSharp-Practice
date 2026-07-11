namespace DataRowGatewayExample;
using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;

public class Student
{
    private const string FilePath = "students.txt";

    public int Id { get; set; }
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public DateTime BirthDate { get; set; }
    public double GradeAverage { get; set; }

    public Student() { }

    public Student(int id, string firstName, string lastName, DateTime birthDate, double gradeAverage)
    {
        Id = id;
        FirstName = firstName;
        LastName = lastName;
        BirthDate = birthDate;
        GradeAverage = gradeAverage;
    }

    // Серіалізація в рядок
    public string Serialize()
    {
        return $"{Id}|{FirstName}|{LastName}|{BirthDate:yyyy-MM-dd}|{GradeAverage}";
    }

    // Десеріалізація з рядка
    private static Student Deserialize(string data)
    {
        var parts = data.Split('|');
        if (parts.Length != 5)
            throw new FormatException("Invalid student data format");

        return new Student
        {
            Id = int.Parse(parts[0]),
            FirstName = parts[1],
            LastName = parts[2],
            BirthDate = DateTime.Parse(parts[3]),
            GradeAverage = double.Parse(parts[4])
        };
    }

    // Створення нового студента
    public void Insert()
    {
        var students = LoadAll().ToList();
        if (students.Any(s => s.Id == Id))
            throw new InvalidOperationException("Student with this ID already exists");

        students.Add(this);
        SaveAll(students);
    }

    // Оновлення існуючого студента
    public void Update()
    {
        var students = LoadAll().ToList();
        var existing = students.FirstOrDefault(s => s.Id == Id);
        if (existing == null)
            throw new KeyNotFoundException("Student not found");

        students.Remove(existing);
        students.Add(this);
        SaveAll(students);
    }

    // Видалення студента
    public void Delete()
    {
        var students = LoadAll().ToList();
        var student = students.FirstOrDefault(s => s.Id == Id);
        if (student == null)
            return;

        students.Remove(student);
        SaveAll(students);
    }

    // Пошук за ID
    public static Student FindById(int id)
    {
        return LoadAll().FirstOrDefault(s => s.Id == id);
    }

    // Завантаження всіх записів
    private static IEnumerable<Student> LoadAll()
    {
        if (!File.Exists(FilePath))
            return Enumerable.Empty<Student>();

        return File.ReadAllLines(FilePath)
            .Where(line => !string.IsNullOrWhiteSpace(line))
            .Select(line => Deserialize(line));
    }

    // Збереження всіх записів
    private static void SaveAll(IEnumerable<Student> students)
    {
        var lines = students.Select(s => s.Serialize());
        File.WriteAllLines(FilePath, lines);
    }
}

// Демонстрація роботи
class Program
{
    static void Main()
    {
        try
        {
            // Створення нового студента
            var student = new Student(
                id: 1,
                firstName: "Іван",
                lastName: "Петренко",
                birthDate: new DateTime(2000, 5, 15),
                gradeAverage: 4.5
            );

            Console.WriteLine("Додаємо нового студента...");
            student.Insert();

            // Читання
            var foundStudent = Student.FindById(1);
            Console.WriteLine($"Знайдено: {foundStudent?.FirstName} {foundStudent?.LastName}, " +
                            $"Середній бал: {foundStudent?.GradeAverage}");

            // Оновлення
            student.GradeAverage = 4.8;
            student.Update();
            Console.WriteLine("Оновлено середній бал...");

            // Перевірка оновлення
            foundStudent = Student.FindById(1);
            Console.WriteLine($"Після оновлення: {foundStudent?.FirstName} {foundStudent?.LastName}, " +
                            $"Середній бал: {foundStudent?.GradeAverage}");

            // Видалення
            // student.Delete();
            Console.WriteLine("Студента видалено...");

            // Перевірка видалення
            foundStudent = Student.FindById(1);
            Console.WriteLine($"Пошук після видалення: {(foundStudent == null ? "Не знайдено" : "Знайдено")}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Помилка: {ex.Message}");
        }
    }
}
