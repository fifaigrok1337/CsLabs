using System;

internal static class CharacterMenu
{
    public static void Run(Character character)
    {
        PrintCharacter(character);

        while (true)
        {
            PrintMenu();
            string? choice = Console.ReadLine();

            if (choice == null || choice == "0")
            {
                return;
            }

            try
            {
                ExecuteChoice(character, choice);
            }
            catch (Exception exception) when (exception is ArgumentException or
                InvalidOperationException or OverflowException)
            {
                Console.WriteLine($"Ошибка: {exception.Message}");
            }
        }
    }

    private static void PrintMenu()
    {
        Console.WriteLine();
        Console.WriteLine("1. Информация о персонаже");
        Console.WriteLine("2. Получить урон");
        Console.WriteLine("3. Восстановить здоровье");
        Console.WriteLine("4. Получить опыт");
        Console.WriteLine("5. Повысить уровень");
        Console.WriteLine("6. Получить золото");
        Console.WriteLine("7. Потратить золото");
        Console.WriteLine("0. Выход");
        Console.Write("Выберите действие: ");
    }

    private static void ExecuteChoice(Character character, string choice)
    {
        if (choice == "1")
        {
            PrintCharacter(character);
            return;
        }

        if (choice == "5")
        {
            character.LevelUp();
            Console.WriteLine($"Уровень: {character.Level}");
            return;
        }

        if (choice is not ("2" or "3" or "4" or "6" or "7"))
        {
            Console.WriteLine("Неверный пункт меню.");
            return;
        }

        if (!TryReadAmount(out int amount))
        {
            return;
        }

        switch (choice)
        {
            case "2":
                character.TakeDamage(amount);
                break;
            case "3":
                character.Heal(amount);
                break;
            case "4":
                character.GainExperience(amount);
                break;
            case "6":
                character.GainGold(amount);
                break;
            case "7":
                character.SpendGold(amount);
                break;
        }

        PrintCharacter(character);
    }

    private static bool TryReadAmount(out int amount)
    {
        Console.Write("Введите количество: ");

        if (int.TryParse(Console.ReadLine(), out amount))
        {
            return true;
        }

        Console.WriteLine("Ошибка: введите целое число.");
        return false;
    }

    private static void PrintCharacter(Character character)
    {
        Console.WriteLine($"Имя: {character.Name}");
        Console.WriteLine($"Класс: {character.CharacterClass}");
        Console.WriteLine($"Уровень: {character.Level}");
        Console.WriteLine($"Опыт: {character.Experience}");
        Console.WriteLine($"Здоровье: {character.Health}/{character.MaxHealth}");
        Console.WriteLine($"Золото: {character.Gold}");
        Console.WriteLine($"Сила: {character.Strength}");
        Console.WriteLine($"Защита: {character.Defense}");
    }
}
