using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using Newtonsoft.Json;

public static class ConsoleMenu
{
    public static void Run()
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.InputEncoding = Encoding.UTF8;

        const string indexPath = "index.json";
        const string savesDirectory = "saves";
        const string backupsDirectory = "backups";

        if (!TryCreateDirectories(savesDirectory, backupsDirectory))
        {
            return;
        }

        List<SaveEntry>? entries = Program.LoadIndex(indexPath);

        if (entries == null)
        {
            return;
        }

        RunMenu(indexPath, savesDirectory, backupsDirectory, entries);
    }

    private static bool TryCreateDirectories(string savesDirectory, string backupsDirectory)
    {
        try
        {
            Directory.CreateDirectory(savesDirectory);
            Directory.CreateDirectory(backupsDirectory);
            return true;
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
        {
            Console.WriteLine($"Ошибка создания каталогов: {exception.Message}");
            return false;
        }
    }

    private static void RunMenu(string indexPath, string savesDirectory,
        string backupsDirectory, List<SaveEntry> entries)
    {
        while (true)
        {
            PrintMenu();
            string? choice = Console.ReadLine()?.Trim();

            if (choice == null || choice == "7")
            {
                Console.WriteLine("Программа завершена.");
                return;
            }

            if (choice == "1")
            {
                PrintSaveList(entries);
                continue;
            }

            if (choice is not ("2" or "3" or "4" or "5" or "6"))
            {
                Console.WriteLine("Неверный пункт меню.");
                continue;
            }

            Console.Write("Введите имя сохранения: ");
            string? saveName = Console.ReadLine();

            if (saveName == null)
            {
                return;
            }

            SaveEntry? entry = Program.FindByName(entries, saveName);

            if (entry == null)
            {
                Console.WriteLine("Сохранение не найдено.");
                continue;
            }

            ExecuteAction(choice, indexPath, savesDirectory, backupsDirectory, entries, entry);
        }
    }

    private static void PrintMenu()
    {
        Console.WriteLine("\n===== МЕНЮ =====");
        Console.WriteLine("1. Показать список сохранений");
        Console.WriteLine("2. Посмотреть данные сохранения");
        Console.WriteLine("3. Изменить данные персонажа");
        Console.WriteLine("4. Создать резервную копию");
        Console.WriteLine("5. Восстановить резервную копию");
        Console.WriteLine("6. Удалить сохранение");
        Console.WriteLine("7. Выйти");
        Console.Write("Выберите действие: ");
    }

    private static void PrintSaveList(List<SaveEntry> entries)
    {
        if (entries.Count == 0)
        {
            Console.WriteLine("Сохранений нет.");
            return;
        }

        foreach (SaveEntry entry in entries)
        {
            Console.WriteLine($"{entry.Name} | {entry.File} | {entry.UpdatedAt}");
        }
    }

    private static void ExecuteAction(string choice, string indexPath, string savesDirectory,
        string backupsDirectory, List<SaveEntry> entries, SaveEntry entry)
    {
        // Ошибка одного файла не должна прерывать работу с остальными сохранениями.
        try
        {
            switch (choice)
            {
                case "2":
                    ViewSave(savesDirectory, entry);
                    break;
                case "3":
                    EditAndSave(indexPath, savesDirectory, entries, entry);
                    break;
                case "4":
                    Program.CreateBackup(savesDirectory, backupsDirectory, entry);
                    break;
                case "5":
                    Program.RestoreBackup(savesDirectory, backupsDirectory, entry);
                    break;
                case "6":
                    Program.DeleteSave(savesDirectory, indexPath, entries, entry);
                    break;
            }
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException or JsonException)
        {
            Console.WriteLine($"Ошибка работы с {entry.Name} ({entry.File}): {exception.Message}");
        }
    }

    private static void ViewSave(string savesDirectory, SaveEntry entry)
    {
        SaveData? save = Program.LoadSave(savesDirectory, entry);

        if (save != null)
        {
            Program.PrintSave(entry, save);
        }
    }

    private static void EditAndSave(string indexPath, string savesDirectory,
        List<SaveEntry> entries, SaveEntry entry)
    {
        SaveData? save = Program.LoadSave(savesDirectory, entry);

        if (save == null)
        {
            return;
        }

        Program.PrintSave(entry, save);
        SaveEditor.Edit(save);
        Program.SaveGame(savesDirectory, entry, save);

        entry.UpdatedAt = DateTime.Now.ToString(Program.TimestampFormat, CultureInfo.InvariantCulture);
        Program.SaveIndex(indexPath, entries);
        Console.WriteLine("Изменения сохранены.");
    }
}
