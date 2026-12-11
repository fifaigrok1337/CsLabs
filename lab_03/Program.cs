using System;
using System.Globalization;
using System.IO;
using System.Text;

internal static class Program
{
    private const string StartMarker = "Событие началось: ";
    private const string WinnerMarker = " объявлены победителями события";
    private const string ItemMarker = " получили ивентовый предмет: ";
    private const string ConsolationMarker = " получили утешительную награду: ";
    private const string PointsSuffix = " очков события";

    private static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        string path = Path.Combine(AppContext.BaseDirectory, "event_server.log");

        if (!File.Exists(path))
        {
            Console.WriteLine("Файл event_server.log не найден.");
            return;
        }

        string[] lines = File.ReadAllLines(path, Encoding.UTF8);
        string? report = BuildReport(lines);
        Console.WriteLine(report ?? "В журнале не хватает данных для отчёта.");
    }

    private static string GetMessage(string line)
    {
        int levelEnd = line.IndexOf(']');
        int categoryEnd = line.IndexOf(']', levelEnd + 1);

        if (levelEnd < 0 || categoryEnd < 0)
        {
            return string.Empty;
        }

        return line.Substring(categoryEnd + 1).Trim();
    }

    private static bool HasLevel(string line, string level)
    {
        int startIndex = line.IndexOf('[');
        return startIndex >= 0 && line.IndexOf($"[{level}]", startIndex, StringComparison.Ordinal) == startIndex;
    }

    private static bool HasCategory(string line, string category)
    {
        int levelEnd = line.IndexOf(']');
        return levelEnd >= 0 && line.IndexOf($"[{category}]", levelEnd + 1, StringComparison.Ordinal) == levelEnd + 1;
    }

    private static int FindEventStart(string[] lines)
    {
        for (int i = 0; i < lines.Length; i++)
        {
            if (GetMessage(lines[i]).StartsWith(StartMarker))
            {
                return i;
            }
        }

        return -1;
    }

    private static int FindEventEnd(string[] lines, int startIndex, string eventName)
    {
        string endMessage = $"Событие \"{eventName}\" закрыто";

        for (int i = startIndex; i < lines.Length; i++)
        {
            if (GetMessage(lines[i]) == endMessage)
            {
                return i;
            }
        }

        return -1;
    }

    private static string? FindWinner(string[] lines, int startIndex, int endIndex)
    {
        for (int i = startIndex; i <= endIndex; i++)
        {
            string message = GetMessage(lines[i]);
            int markerIndex = message.IndexOf(WinnerMarker);

            if (HasCategory(lines[i], "Reward") && markerIndex > 0)
            {
                return message.Substring(0, markerIndex);
            }
        }

        return null;
    }

    private static string? BuildReport(string[] lines)
    {
        int startIndex = FindEventStart(lines);

        if (startIndex == -1)
        {
            return null;
        }

        string eventName = GetMessage(lines[startIndex]).Substring(StartMarker.Length);
        int endIndex = FindEventEnd(lines, startIndex, eventName);

        if (endIndex == -1 || !DateTime.TryParseExact(lines[startIndex].Substring(0, 10),
            "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime eventDate))
        {
            return null;
        }

        string? winner = FindWinner(lines, startIndex, endIndex);

        if (winner == null)
        {
            return null;
        }

        string pointsPrefix = $"{winner} получили ";
        string? winnerPoints = null;
        string? eventItem = null;
        string? consolationClan = null;
        string? consolationPoints = null;
        int warningCount = CountLevel(lines, startIndex, endIndex, "Warning");
        int errorCount = CountLevel(lines, startIndex, endIndex, "Error");

        for (int i = startIndex; i <= endIndex; i++)
        {
            string line = lines[i];
            string message = GetMessage(line);

            if (HasCategory(line, "Reward"))
            {
                int consolationIndex = message.IndexOf(ConsolationMarker);

                if (consolationIndex > 0 && message.EndsWith(PointsSuffix))
                {
                    consolationClan = message.Substring(0, consolationIndex);
                    consolationPoints = GetPoints(message, consolationIndex + ConsolationMarker.Length);
                }
                else if (message.StartsWith(pointsPrefix) && message.EndsWith(PointsSuffix))
                {
                    winnerPoints = GetPoints(message, pointsPrefix.Length);
                }
            }
            else if (HasCategory(line, "Loot"))
            {
                int itemIndex = message.IndexOf(ItemMarker);

                if (itemIndex > 0)
                {
                    eventItem = message.Substring(itemIndex + ItemMarker.Length);
                }
            }
        }

        if (winnerPoints == null || eventItem == null || consolationClan == null || consolationPoints == null)
        {
            return null;
        }

        return $"# Итоги события: {eventName}\n\n" +
            $"Дата: {eventDate.ToString("dd.MM.yyyy", CultureInfo.InvariantCulture)}\n" +
            $"Победитель: {winner}\n" +
            $"Очки победителя: {winnerPoints}\n" +
            $"Ивентовый предмет: {eventItem}\n" +
            $"Утешительная награда {GetClanGenitive(consolationClan)}: {consolationPoints} очков\n" +
            $"Предупреждений во время события: {warningCount}\n" +
            $"Ошибок во время события: {errorCount}";
    }

    private static int CountLevel(string[] lines, int startIndex, int endIndex, string level)
    {
        int count = 0;

        for (int i = startIndex; i <= endIndex; i++)
        {
            if (HasLevel(lines[i], level))
            {
                count++;
            }
        }

        return count;
    }

    private static string? GetPoints(string message, int startIndex)
    {
        int length = message.Length - PointsSuffix.Length - startIndex;

        if (length <= 0)
        {
            return null;
        }

        string pointsText = message.Substring(startIndex, length).Trim();
        return int.TryParse(pointsText, out int points) && points >= 0 ? pointsText : null;
    }

    private static string GetClanGenitive(string clanName)
    {
        // Окончания названия клана из журнала для строки об утешительной награде.
        string name = clanName.Replace("ые ", "ых ");

        if (name.EndsWith("ки"))
        {
            name = name.Substring(0, name.Length - 1) + "ов";
        }

        return name;
    }
}
