using System;
using System.Diagnostics;

internal class ServerMenu
{
    private const int SearchCount = 10000;

    public static void Run(GameServer server)
    {
        while (true)
        {
            PrintMenu();
            string? choice = Console.ReadLine();

            switch (choice)
            {
                case null:
                case "0":
                    return;
                case "1":
                    ConnectPlayer(server);
                    break;
                case "2":
                    DisconnectPlayer(server);
                    break;
                case "3":
                    server.PrintPlayers();
                    break;
                case "4":
                    ReadPlayer(server)?.PrintInfo();
                    break;
                case "5":
                    ChangePlayer(server);
                    break;
                case "6":
                    CompareSearch(server);
                    break;
                default:
                    Console.WriteLine("Неверный пункт меню.");
                    break;
            }
        }
    }

    private static void PrintMenu()
    {
        Console.WriteLine("\n1. Подключить игрока");
        Console.WriteLine("2. Отключить игрока");
        Console.WriteLine("3. Показать всех игроков");
        Console.WriteLine("4. Найти игрока по логину");
        Console.WriteLine("5. Изменить характеристики игрока");
        Console.WriteLine("6. Сравнить скорость поиска");
        Console.WriteLine("0. Выход");
        Console.Write("Выберите действие: ");
    }

    private static string ReadLogin()
    {
        Console.Write("Введите логин: ");
        return Console.ReadLine()?.Trim() ?? "";
    }

    private static Player? ReadPlayer(GameServer server)
    {
        Player? player = server.FindByDictionary(ReadLogin());

        if (player == null)
        {
            Console.WriteLine("Игрок не найден.");
        }

        return player;
    }

    private static void ConnectPlayer(GameServer server)
    {
        string login = ReadLogin();

        if (string.IsNullOrWhiteSpace(login))
        {
            Console.WriteLine("Логин не может быть пустым.");
            return;
        }

        server.ConnectPlayer(login);
    }

    private static void DisconnectPlayer(GameServer server)
    {
        Player? player = ReadPlayer(server);

        if (player == null)
        {
            return;
        }

        if (!player.IsOnline)
        {
            Console.WriteLine("Игрок уже не в сети.");
            return;
        }

        player.Disconnect();
        Console.WriteLine("Игрок отключён.");
    }

    private static void ChangePlayer(GameServer server)
    {
        Player? player = ReadPlayer(server);

        if (player == null)
        {
            return;
        }

        Console.Write("Новый уровень: ");

        if (!int.TryParse(Console.ReadLine(), out int level))
        {
            Console.WriteLine("Введите целое число.");
            return;
        }

        Console.Write("Новое здоровье: ");

        if (!int.TryParse(Console.ReadLine(), out int health))
        {
            Console.WriteLine("Введите целое число.");
            return;
        }

        try
        {
            player.ChangeCharacteristics(level, health);
            Console.WriteLine("Характеристики изменены.");
        }
        catch (ArgumentException exception)
        {
            Console.WriteLine(exception.Message);
        }
    }

    private static void CompareSearch(GameServer server)
    {
        Player? player = ReadPlayer(server);

        if (player == null)
        {
            return;
        }

        string login = player.Login;

        // Первый вызов выполняется до замера, чтобы уменьшить влияние JIT-компиляции.
        server.FindByList(login);
        server.FindByDictionary(login);

        double listTime = MeasureListSearch(server, login);
        double dictionaryTime = MeasureDictionarySearch(server, login);

        Console.WriteLine($"Количество поисков: {SearchCount}");
        Console.WriteLine($"Список: {listTime:F4} мс");
        Console.WriteLine($"Словарь: {dictionaryTime:F4} мс");
    }

    private static double MeasureListSearch(GameServer server, string login)
    {
        Stopwatch stopwatch = Stopwatch.StartNew();
        for (int i = 0; i < SearchCount; i++)
        {
            server.FindByList(login);
        }

        stopwatch.Stop();
        return stopwatch.Elapsed.TotalMilliseconds;
    }

    private static double MeasureDictionarySearch(GameServer server, string login)
    {
        Stopwatch stopwatch = Stopwatch.StartNew();
        for (int i = 0; i < SearchCount; i++)
        {
            server.FindByDictionary(login);
        }

        stopwatch.Stop();
        return stopwatch.Elapsed.TotalMilliseconds;
    }
}
