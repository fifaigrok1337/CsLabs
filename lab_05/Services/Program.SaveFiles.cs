using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using Newtonsoft.Json;

public partial class Program
{
    internal static SaveData? LoadSave(string savesDirectory, SaveEntry entry)
    {
        string savePath = Path.Combine(savesDirectory, entry.File);

        if (!File.Exists(savePath))
        {
            Console.WriteLine($"Файл {entry.File} не найден.");
            return null;
        }

        try
        {
            string json = File.ReadAllText(savePath, Encoding.UTF8);
            SaveData? save = JsonConvert.DeserializeObject<SaveData>(json);

            if (save == null || save.Position == null || save.Inventory == null)
            {
                throw new JsonException("Некорректные данные сохранения.");
            }

            return save;
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException or JsonException)
        {
            Console.WriteLine($"Ошибка чтения {entry.File}: {exception.Message}");
            return null;
        }
    }

    internal static void SaveGame(string savesDirectory, SaveEntry entry, SaveData save)
    {
        string savePath = Path.Combine(savesDirectory, entry.File);
        WriteJson(savePath, save);
    }

    private static void WriteJson(string path, object data)
    {
        string json = JsonConvert.SerializeObject(data, Formatting.Indented);
        File.WriteAllText(path, json, new UTF8Encoding(false));
    }

    internal static void CreateBackup(string savesDirectory, string backupsDirectory, SaveEntry entry)
    {
        string savePath = Path.Combine(savesDirectory, entry.File);
        string backupPath = Path.Combine(backupsDirectory, entry.File);

        if (!File.Exists(savePath))
        {
            Console.WriteLine($"Файл {entry.File} не найден.");
            return;
        }

        CopySave(savePath, backupPath, backupsDirectory);
        Console.WriteLine("Резервная копия создана.");
    }

    internal static void RestoreBackup(string savesDirectory, string backupsDirectory, SaveEntry entry)
    {
        string backupPath = Path.Combine(backupsDirectory, entry.File);
        string savePath = Path.Combine(savesDirectory, entry.File);

        if (!File.Exists(backupPath))
        {
            Console.WriteLine($"Резервная копия {entry.File} отсутствует.");
            return;
        }

        CopySave(backupPath, savePath, savesDirectory);
        Console.WriteLine("Сохранение восстановлено.");
    }

    private static void CopySave(string sourcePath, string destinationPath, string destinationDirectory)
    {
        Directory.CreateDirectory(destinationDirectory);
        File.Copy(sourcePath, destinationPath, overwrite: true);
    }

    internal static void DeleteSave(string savesDirectory, string indexPath,
        List<SaveEntry> entries, SaveEntry entry)
    {
        string savePath = Path.Combine(savesDirectory, entry.File);

        if (File.Exists(savePath))
        {
            File.Delete(savePath);
            Console.WriteLine("Файл сохранения удалён.");
        }
        else
        {
            Console.WriteLine($"Файл {entry.File} отсутствует.");
        }

        entries.Remove(entry);
        SaveIndex(indexPath, entries);
        Console.WriteLine("Запись удалена из индекса.");
    }
}
