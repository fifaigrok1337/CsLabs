using System;
using System.Text;

internal static class Program
{
    private static void Main()
    {
        Console.InputEncoding = Encoding.UTF8;
        Console.OutputEncoding = Encoding.UTF8;

        Console.Write("Название сервера: ");
        string serverName = Console.ReadLine() ?? "";

        if (!ReadNumber("Максимальное количество игроков: ", out int maxPlayers) ||
            !ReadNumber("Количество игроков онлайн: ", out int onlinePlayers) ||
            !ReadNumber("Общий объём памяти (МБ): ", out int totalMemory) ||
            !ReadNumber("Используемая память (МБ): ", out int usedMemory))
        {
            return;
        }

        if (maxPlayers == 0 || totalMemory == 0 || onlinePlayers > maxPlayers ||
            usedMemory > totalMemory)
        {
            Console.WriteLine("Ошибка: проверьте количество игроков и объём памяти.");
            return;
        }

        Console.Write("Сервер работает (true/false): ");
        if (!bool.TryParse(Console.ReadLine(), out bool isOnline))
        {
            Console.WriteLine("Ошибка: введите true или false.");
            return;
        }

        PrintSummary(serverName, maxPlayers, onlinePlayers, totalMemory, usedMemory, isOnline);
    }

    private static bool ReadNumber(string prompt, out int number)
    {
        Console.Write(prompt);
        if (!int.TryParse(Console.ReadLine(), out number) || number < 0)
        {
            Console.WriteLine("Ошибка: введите неотрицательное целое число.");
            return false;
        }

        return true;
    }

    private static void PrintSummary(string serverName, int maxPlayers, int onlinePlayers,
        int totalMemory, int usedMemory, bool isOnline)
    {
        int freeSlots = maxPlayers - onlinePlayers;
        int freeMemory = totalMemory - usedMemory;
        double playerLoad = (double)onlinePlayers / maxPlayers * 100;
        double memoryLoad = (double)usedMemory / totalMemory * 100;
        bool canAcceptPlayers = isOnline && freeSlots > 0;

        Console.WriteLine("\n===== Сводка игрового сервера =====");
        Console.WriteLine($"Сервер: {serverName}");
        Console.WriteLine($"Игроков онлайн: {onlinePlayers} из {maxPlayers}");
        Console.WriteLine($"Свободных мест: {freeSlots}");
        Console.WriteLine($"Заполненность сервера: {playerLoad:F1}%");
        Console.WriteLine($"Используемая память: {usedMemory} из {totalMemory} МБ");
        Console.WriteLine($"Свободная память: {freeMemory} МБ");
        Console.WriteLine($"Загрузка памяти: {memoryLoad:F1}%");
        Console.WriteLine($"Сервер работает: {(isOnline ? "Да" : "Нет")}");
        Console.WriteLine($"Есть доступные места на работающем сервере: {(canAcceptPlayers ? "Да" : "Нет")}");
    }
}
