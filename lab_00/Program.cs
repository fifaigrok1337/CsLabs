using System;
using System.Text;

internal static class Program
{
    private static void Main()
    {
        Console.InputEncoding = Encoding.UTF8;
        Console.OutputEncoding = Encoding.UTF8;

        Console.Write("Введите игровой ник: ");
        string nickname = Console.ReadLine() ?? "";

        Console.Write("Введите любимую игру: ");
        string favoriteGame = Console.ReadLine() ?? "";

        Console.Write("Введите возраст: ");
        string? ageText = Console.ReadLine();

        if (!int.TryParse(ageText, out int age) || age <= 0)
        {
            Console.WriteLine("Ошибка: возраст должен быть положительным целым числом.");
            return;
        }

        Console.WriteLine();
        Console.WriteLine("============================");
        Console.WriteLine("       Игровой профиль");
        Console.WriteLine("============================");
        Console.WriteLine($"Ник: {nickname}");
        Console.WriteLine($"Любимая игра: {favoriteGame}");
        Console.WriteLine($"Возраст: {age}");
        Console.WriteLine("============================");
    }
}
