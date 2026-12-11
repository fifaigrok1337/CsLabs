using System;
using System.Collections.Generic;

public static class SaveEditor
{
    public static void Edit(SaveData save)
    {
        Console.WriteLine("\n===== РЕДАКТИРОВАНИЕ =====");
        Console.WriteLine("Нажмите Enter, чтобы оставить поле без изменений.");

        save.Map = ReadMap(save.Map);
        save.Position.X = ReadNumber("Координата X", save.Position.X);
        save.Position.Y = ReadNumber("Координата Y", save.Position.Y);
        save.Health = ReadNumber("Здоровье", save.Health);
        EditInventory(save.Inventory);
    }

    private static string ReadMap(string currentMap)
    {
        Console.Write($"Новая карта ({currentMap}): ");
        string? mapText = Console.ReadLine();

        if (string.IsNullOrWhiteSpace(mapText))
        {
            return currentMap;
        }

        return mapText.Trim();
    }

    private static int ReadNumber(string fieldName, int currentValue)
    {
        while (true)
        {
            Console.Write($"{fieldName} ({currentValue}): ");
            string? numberText = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(numberText))
            {
                return currentValue;
            }

            if (int.TryParse(numberText, out int number))
            {
                return number;
            }

            Console.WriteLine("Ошибка! Введите целое число.");
        }
    }

    private static void EditInventory(List<string> inventory)
    {
        Console.WriteLine("Введите предметы через запятую или '-' для очистки.");
        Console.Write($"Новый инвентарь ({string.Join(", ", inventory)}): ");
        string? inventoryText = Console.ReadLine();

        if (string.IsNullOrWhiteSpace(inventoryText))
        {
            return;
        }

        inventory.Clear();

        if (inventoryText.Trim() == "-")
        {
            return;
        }

        foreach (string item in inventoryText.Split(','))
        {
            if (!string.IsNullOrWhiteSpace(item))
            {
                inventory.Add(item.Trim());
            }
        }
    }
}
