using System;
using System.IO;
using System.Text;

internal class Program
{
    private static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;

        try
        {
            Character character = LoadCharacter();
            CharacterMenu.Run(character);
        }
        catch (Exception exception) when (exception is IOException or
            UnauthorizedAccessException or ArgumentException or FormatException or OverflowException)
        {
            Console.WriteLine($"Ошибка загрузки персонажа: {exception.Message}");
        }
    }

    private static Character LoadCharacter()
    {
        string path = Path.Combine(AppContext.BaseDirectory, "character.txt");
        string[] data = File.ReadAllText(path, Encoding.UTF8).Trim().Split('|');

        if (data.Length != 8)
        {
            throw new FormatException("Неверный формат файла character.txt.");
        }

        return new Character(data[0], data[1], int.Parse(data[2]),
            int.Parse(data[3]), int.Parse(data[4]), int.Parse(data[5]),
            int.Parse(data[6]), int.Parse(data[7]));
    }
}
