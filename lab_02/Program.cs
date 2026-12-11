using System;
using System.Text;

internal static class Program
{
    private const int MaxPort = 65535;
    private const int BaseMemory = 512;
    private const int MemoryPerPlayer = 64;
    private const int RecommendedBaseMemory = 1024;
    private const int RecommendedMemoryPerPlayer = 128;

    private static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.InputEncoding = Encoding.UTF8;

        Console.WriteLine("Проверка конфигурации игрового сервера");

        if (!TryReadNumber("Порт сервера: ", out int port) ||
            !TryReadNumber("Максимальное количество игроков: ", out int playerCount) ||
            !TryReadNumber("Доступная оперативная память (МБ): ", out int memory) ||
            !TryReadBoolean("Публичный сервер (да/нет): ", out bool isPublic) ||
            !TryReadBoolean("Включена проверка подлинности игроков (да/нет): ", out bool authenticationEnabled))
        {
            return;
        }

        CheckConfiguration(port, playerCount, memory, isPublic, authenticationEnabled);
    }

    private static bool TryReadNumber(string prompt, out int number)
    {
        Console.Write(prompt);

        if (int.TryParse(Console.ReadLine(), out number))
        {
            return true;
        }

        Console.WriteLine("Ошибка ввода: необходимо указать целое число.");
        return false;
    }

    private static bool TryReadBoolean(string prompt, out bool value)
    {
        Console.Write(prompt);
        string? answer = Console.ReadLine()?.Trim();
        value = string.Equals(answer, "да", StringComparison.OrdinalIgnoreCase);

        if (value || string.Equals(answer, "нет", StringComparison.OrdinalIgnoreCase))
        {
            return true;
        }

        Console.WriteLine("Ошибка ввода: введите «да» или «нет».");
        return false;
    }

    private static void CheckConfiguration(int port, int playerCount, int memory,
        bool isPublic, bool authenticationEnabled)
    {
        string? error = GetLaunchError(port, playerCount, memory, isPublic, authenticationEnabled);
        if (error != null)
        {
            Console.WriteLine($"Запуск невозможен: {error}");
            return;
        }

        long recommendedMemory = RecommendedBaseMemory + (long)RecommendedMemoryPerPlayer * playerCount;
        bool hasLowMemory = memory < recommendedMemory;

        if (hasLowMemory || !authenticationEnabled)
        {
            Console.WriteLine("Сервер можно запустить, но необходимо предупредить администратора.");

            if (hasLowMemory)
            {
                Console.WriteLine($"Рекомендуется выделить не менее {recommendedMemory} МБ памяти.");
            }

            if (!authenticationEnabled)
            {
                Console.WriteLine("Проверка подлинности игроков отключена.");
            }

            return;
        }

        Console.WriteLine("Сервер готов к запуску.");
    }

    private static string? GetLaunchError(int port, int playerCount, int memory,
        bool isPublic, bool authenticationEnabled)
    {
        if (port < 1 || port > MaxPort)
        {
            return $"порт должен быть от 1 до {MaxPort}.";
        }

        if (playerCount <= 0)
        {
            return "количество игроков должно быть больше нуля.";
        }

        long requiredMemory = BaseMemory + (long)MemoryPerPlayer * playerCount;
        if (memory < requiredMemory)
        {
            return $"требуется не менее {requiredMemory} МБ памяти.";
        }

        if (isPublic && !authenticationEnabled)
        {
            return "для публичного сервера необходима проверка подлинности игроков.";
        }

        return null;
    }
}
