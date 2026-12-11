using System;

public partial class Program
{
    internal static void PrintSave(SaveEntry entry, SaveData save)
    {
        Console.WriteLine("\n===== СОХРАНЕНИЕ =====");
        Console.WriteLine($"Название: {entry.Name}");
        Console.WriteLine($"Персонаж: {save.Character}");
        Console.WriteLine($"Карта: {save.Map}");
        Console.WriteLine($"Координаты: X = {save.Position.X}, Y = {save.Position.Y}");
        Console.WriteLine($"Здоровье: {save.Health}");
        Console.WriteLine("Инвентарь:");

        if (save.Inventory.Count == 0)
        {
            Console.WriteLine("Инвентарь пуст.");
            return;
        }

        foreach (string item in save.Inventory)
        {
            Console.WriteLine($"- {item}");
        }
    }
}
