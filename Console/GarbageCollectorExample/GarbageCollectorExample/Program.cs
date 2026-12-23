namespace GarbageCollectorExample;

using System;
using System.Collections.Generic;

class Program
{
    // Статичне поле, яке "живе" довго (потрапить у Gen 2)
    private static List<byte[]> gen2Object = new List<byte[]>();

    static void Main()
    {
        // Об’єкт, який переживе кілька циклів GC і потрапить у Gen 1 або Gen 2
        var gen1Object = new List<int>();

        Console.WriteLine("Початок програми.");
        Console.WriteLine($"Загальна пам’ять на старті: {GC.GetTotalMemory(false) / 1024} KB");

        // Генерація великої кількості "сміття" (Gen 0)
        GenerateGarbage();

        Console.WriteLine($"GenerateGarbage: {GC.GetTotalMemory(false) / 1024} KB");

        // Додаємо довгоживучий об’єкт у Gen 2
        gen2Object.Add(new byte[100_000]); // Великий масив для LOH або довгого життя

        // Перший виклик GC: очищення сміття з Gen 0
        Console.WriteLine("\nВиклик GC.Collect(0) для очищення Gen 0.");
        GC.Collect(0);
        Console.WriteLine($"Пам’ять після першого очищення: {GC.GetTotalMemory(true) / 1024} KB");

        // Додаємо елементи до gen1Object, щоб він пережив очищення і перейшов у Gen 1
        for (int i = 0; i < 1000; i++)
        {
            gen1Object.Add(i);
        }

        // Генерація ще сміття
        GenerateGarbage();

        Console.WriteLine($"Пам’ять після першого очищення: {GC.GetTotalMemory(true) / 1024} KB");

        // Другий виклик GC: очищення до Gen 1
        Console.WriteLine("\nВиклик GC.Collect(1) для очищення до Gen 1.");
        GC.Collect(1);
        Console.WriteLine($"Пам’ять після другого очищення: {GC.GetTotalMemory(true) / 1024} KB");

        // Додаємо ще даних у gen2Object, щоб він точно залишився у Gen 2
        gen2Object.Add(new byte[200_000]);

        // Третій виклик GC: повне очищення (до Gen 2)
        Console.WriteLine("\nВиклик GC.Collect() для повного очищення.");
        GC.Collect();
        Console.WriteLine($"Пам’ять після повного очищення: {GC.GetTotalMemory(true) / 1024} KB");

        // Перевірка поколінь об’єктів
        Console.WriteLine($"\nПокоління gen1Object: {GC.GetGeneration(gen1Object)}");
        Console.WriteLine($"Покоління gen2Object: {GC.GetGeneration(gen2Object)}");

        Console.WriteLine("Кінець програми.");
    }

    // Метод для створення великої кількості короткоживучих об’єктів (сміття)
    static void GenerateGarbage()
    {
        Console.WriteLine("Генерація сміття...");
        for (int i = 0; i < 100_000; i++)
        {
            var temp = new byte[1000]; // Короткоживучий об’єкт у Gen 0
            temp[0] = 1; // Просто щоб компілятор не оптимізував
        }
    }
}

class MyClass
{
    // Деструктор для відстеження очищення об’єктів
    ~MyClass()
    {
        Console.WriteLine("Об’єкт MyClass видалено.");
    }
}
