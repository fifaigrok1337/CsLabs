using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;

internal static class Program
{
    private const string TimestampFormat = "yyyy-MM-dd HH:mm:ss.fff";
    private const string DateFormat = "dd.MM.yyyy";

    private static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.InputEncoding = Encoding.UTF8;

        try
        {
            string path = Path.Combine(AppContext.BaseDirectory, "event_server.log");
            string[] lines = File.ReadAllLines(path, Encoding.UTF8);
            LogEntry[] entries = ParseLog(lines);

            Console.WriteLine($"Загружено записей: {entries.Length}");
            Console.WriteLine(GetServerStatus(entries));
            RunMenu(entries);
        }
        catch (IOException exception)
        {
            Console.WriteLine($"Ошибка чтения журнала: {exception.Message}");
        }
        catch (UnauthorizedAccessException exception)
        {
            Console.WriteLine($"Нет доступа к журналу: {exception.Message}");
        }
        catch (FormatException exception)
        {
            Console.WriteLine($"Ошибка формата журнала: {exception.Message}");
        }
    }

    public static LogEntry[] ParseLog(string[] lines)
    {
        LogEntry[] entries = new LogEntry[lines.Length];

        for (int i = 0; i < lines.Length; i++)
        {
            string[] parts = lines[i].Split(']', 3);
            int levelStart = parts[0].IndexOf('[');

            if (parts.Length != 3 || levelStart < 0 ||
                !parts[1].StartsWith("[", StringComparison.Ordinal) ||
                !DateTime.TryParseExact(parts[0].Substring(0, levelStart).Trim(),
                    TimestampFormat, CultureInfo.InvariantCulture,
                    DateTimeStyles.None, out DateTime timestamp))
            {
                throw new FormatException($"Некорректная строка {i + 1}.");
            }

            entries[i] = new LogEntry
            {
                Timestamp = timestamp,
                Level = parts[0].Substring(levelStart + 1),
                Category = parts[1].Substring(1),
                Message = parts[2].TrimStart()
            };
        }

        return entries;
    }

    public static LogEntry[] FilterByDate(LogEntry[] entries, DateTime date)
    {
        List<LogEntry> result = new List<LogEntry>();

        foreach (LogEntry entry in entries)
        {
            if (entry.Timestamp.Date == date.Date)
            {
                result.Add(entry);
            }
        }

        return result.ToArray();
    }

    public static LogEntry[] FilterByLevel(LogEntry[] entries, string level)
    {
        List<LogEntry> result = new List<LogEntry>();

        foreach (LogEntry entry in entries)
        {
            if (string.Equals(entry.Level, level, StringComparison.OrdinalIgnoreCase))
            {
                result.Add(entry);
            }
        }

        return result.ToArray();
    }

    public static LogEntry[] FilterByCategory(LogEntry[] entries, string category)
    {
        List<LogEntry> result = new List<LogEntry>();

        foreach (LogEntry entry in entries)
        {
            if (string.Equals(entry.Category, category, StringComparison.OrdinalIgnoreCase))
            {
                result.Add(entry);
            }
        }

        return result.ToArray();
    }

    public static LogEntry[] Search(LogEntry[] entries, string text)
    {
        List<LogEntry> result = new List<LogEntry>();

        foreach (LogEntry entry in entries)
        {
            if (entry.Message.Contains(text, StringComparison.OrdinalIgnoreCase))
            {
                result.Add(entry);
            }
        }

        return result.ToArray();
    }

    public static int CountByLevel(LogEntry[] entries, string level)
    {
        int count = 0;

        foreach (LogEntry entry in entries)
        {
            if (string.Equals(entry.Level, level, StringComparison.OrdinalIgnoreCase))
            {
                count++;
            }
        }

        return count;
    }

    public static string GetServerStatus(LogEntry[] entries)
    {
        bool hasErrors = false;

        foreach (LogEntry entry in entries)
        {
            if (entry.Level == "Fatal" && entry.Category == "Server")
            {
                return "КРИТИЧЕСКАЯ ОШИБКА: сервер остановлен";
            }

            if (entry.Level == "Error" || entry.Level == "Fatal")
            {
                hasErrors = true;
            }
        }

        if (hasErrors)
        {
            return "Есть ошибки: требуется проверка";
        }

        return "Сервер работает штатно";
    }

    private static void RunMenu(LogEntry[] entries)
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
                    ShowByDate(entries);
                    break;
                case "2":
                    Console.Write("Уровень (Info, Warning, Error, Fatal): ");
                    PrintEntries(FilterByLevel(entries, Console.ReadLine() ?? ""));
                    break;
                case "3":
                    Console.Write("Категория: ");
                    PrintEntries(FilterByCategory(entries, Console.ReadLine() ?? ""));
                    break;
                case "4":
                    Console.Write("Текст для поиска: ");
                    PrintEntries(Search(entries, Console.ReadLine() ?? ""));
                    break;
                case "5":
                    Console.Write("Уровень (Info, Warning, Error, Fatal): ");
                    string level = Console.ReadLine() ?? "";
                    Console.WriteLine($"Количество записей: {CountByLevel(entries, level)}");
                    break;
                case "6":
                    Console.WriteLine(GetServerStatus(entries));
                    break;
                default:
                    Console.WriteLine("Неверный пункт меню.");
                    break;
            }
        }
    }

    private static void PrintMenu()
    {
        Console.WriteLine();
        Console.WriteLine("1. Фильтр по дате");
        Console.WriteLine("2. Фильтр по уровню");
        Console.WriteLine("3. Фильтр по категории");
        Console.WriteLine("4. Поиск по тексту");
        Console.WriteLine("5. Подсчёт записей по уровню");
        Console.WriteLine("6. Статус сервера");
        Console.WriteLine("0. Выход");
        Console.Write("Выберите действие: ");
    }

    private static void ShowByDate(LogEntry[] entries)
    {
        Console.Write("Дата (дд.мм.гггг): ");

        if (!DateTime.TryParseExact(Console.ReadLine(), DateFormat,
            CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime date))
        {
            Console.WriteLine("Некорректная дата.");
            return;
        }

        PrintEntries(FilterByDate(entries, date));
    }

    private static void PrintEntries(LogEntry[] entries)
    {
        foreach (LogEntry entry in entries)
        {
            Console.WriteLine($"{entry.Timestamp:yyyy-MM-dd HH:mm:ss.fff} " +
                $"[{entry.Level}][{entry.Category}] {entry.Message}");
        }

        Console.WriteLine($"Найдено записей: {entries.Length}");
    }
}
