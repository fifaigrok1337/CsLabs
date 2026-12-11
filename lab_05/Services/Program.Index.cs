using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using Newtonsoft.Json;

public partial class Program
{
    internal const string TimestampFormat = "yyyy-MM-dd'T'HH:mm:ss";

    internal static List<SaveEntry>? LoadIndex(string indexPath)
    {
        if (!File.Exists(indexPath))
        {
            Console.WriteLine($"Файл {Path.GetFullPath(indexPath)} не найден.");
            return null;
        }

        try
        {
            string json = File.ReadAllText(indexPath, Encoding.UTF8);
            List<SaveEntry>? entries = JsonConvert.DeserializeObject<List<SaveEntry>>(
                json, new JsonSerializerSettings { DateParseHandling = DateParseHandling.None });

            if (entries == null)
            {
                throw new JsonException("Ожидался массив записей.");
            }

            foreach (SaveEntry entry in entries)
            {
                if (!IsValidEntry(entry))
                {
                    throw new JsonException("Некорректная запись индекса.");
                }
            }

            return entries;
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException or JsonException)
        {
            Console.WriteLine($"Ошибка чтения {indexPath}: {exception.Message}");
            return null;
        }
    }

    internal static SaveEntry? FindByName(List<SaveEntry> entries, string name)
    {
        string searchName = name.Trim();

        foreach (SaveEntry entry in entries)
        {
            if (string.Equals(entry.Name, searchName, StringComparison.OrdinalIgnoreCase))
            {
                return entry;
            }
        }

        return null;
    }

    internal static void SaveIndex(string indexPath, List<SaveEntry> entries)
    {
        WriteJson(indexPath, entries);
    }

    private static bool IsValidEntry(SaveEntry? entry)
    {
        if (entry == null || string.IsNullOrWhiteSpace(entry.Name))
        {
            return false;
        }

        if (!IsValidFileName(entry.File))
        {
            return false;
        }

        return DateTime.TryParseExact(entry.UpdatedAt, TimestampFormat,
            CultureInfo.InvariantCulture, DateTimeStyles.None, out _);
    }

    private static bool IsValidFileName(string fileName)
    {
        // Индекс должен содержать имя файла, а не путь к другому каталогу.
        return !string.IsNullOrWhiteSpace(fileName)
            && fileName != "." && fileName != ".."
            && fileName.IndexOfAny(new char[] { '/', '\\', ':' }) < 0
            && fileName.IndexOfAny(Path.GetInvalidFileNameChars()) < 0;
    }
}
