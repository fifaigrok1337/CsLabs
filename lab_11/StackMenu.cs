using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

internal static class StackMenu
{
    public static List<ItemStack> LoadStacks(string path)
    {
        List<ItemStack> stacks = new List<ItemStack>();
        foreach (string line in File.ReadAllLines(path, Encoding.UTF8))
        {
            if (string.IsNullOrWhiteSpace(line))
            {
                continue;
            }

            string[] fields = line.Split('|');
            if (fields.Length != 2 || string.IsNullOrWhiteSpace(fields[0]) ||
                !int.TryParse(fields[1], out int count) || count <= 0)
            {
                throw new FormatException("Некорректная строка в stacks.txt: " + line);
            }

            stacks.Add(new ItemStack(fields[0], count));
        }

        return stacks;
    }

    public static void Run(List<ItemStack> stacks)
    {
        while (true)
        {
            PrintMenu();
            string? choice = Console.ReadLine();
            if (choice == null || choice == "0")
            {
                return;
            }

            try
            {
                switch (choice)
                {
                    case "1":
                        CreateStack(stacks);
                        break;
                    case "2":
                        MergeStacks(stacks);
                        break;
                    case "3":
                        SplitStack(stacks);
                        break;
                    case "4":
                        CompareStacks(stacks);
                        break;
                    case "5":
                        PrintStacks(stacks);
                        break;
                    default:
                        Console.WriteLine("Неверный пункт меню.");
                        break;
                }
            }
            catch (ArgumentException exception)
            {
                Console.WriteLine("Ошибка: " + exception.Message);
            }
            catch (InvalidOperationException exception)
            {
                Console.WriteLine("Ошибка: " + exception.Message);
            }
            catch (OverflowException)
            {
                Console.WriteLine("Ошибка: слишком большое количество предметов.");
            }
        }
    }

    private static void PrintMenu()
    {
        Console.WriteLine("\n1. Создать стопку");
        Console.WriteLine("2. Объединить стопки");
        Console.WriteLine("3. Разделить стопку");
        Console.WriteLine("4. Сравнить стопки");
        Console.WriteLine("5. Показать стопки");
        Console.WriteLine("0. Выход");
        Console.Write("Выберите действие: ");
    }

    private static void PrintStacks(List<ItemStack> stacks)
    {
        if (stacks.Count == 0)
        {
            Console.WriteLine("Стопок нет.");
            return;
        }

        for (int i = 0; i < stacks.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {stacks[i]}");
        }
    }

    private static void CreateStack(List<ItemStack> stacks)
    {
        Console.Write("Название предмета: ");
        string item = Console.ReadLine() ?? "";
        int count = ReadNumber("Количество: ");
        stacks.Add(new ItemStack(item, count));
        Console.WriteLine("Стопка создана.");
    }

    private static void MergeStacks(List<ItemStack> stacks)
    {
        PrintStacks(stacks);
        int firstIndex = ReadIndex(stacks, "Номер первой стопки: ");
        int secondIndex = ReadIndex(stacks, "Номер второй стопки: ");

        if (firstIndex == secondIndex)
        {
            throw new ArgumentException("Выберите две разные стопки.");
        }

        ItemStack merged = stacks[firstIndex] + stacks[secondIndex];
        stacks.RemoveAt(Math.Max(firstIndex, secondIndex));
        stacks[Math.Min(firstIndex, secondIndex)] = merged;
        Console.WriteLine("Результат: " + merged);
    }

    private static void SplitStack(List<ItemStack> stacks)
    {
        PrintStacks(stacks);
        int index = ReadIndex(stacks, "Номер стопки: ");
        int partCount = ReadNumber("Количество частей: ");
        ItemStack[] parts = stacks[index] / partCount;

        stacks.RemoveAt(index);
        stacks.InsertRange(index, parts);
        PrintStacks(stacks);
    }

    private static void CompareStacks(List<ItemStack> stacks)
    {
        PrintStacks(stacks);
        ItemStack first = stacks[ReadIndex(stacks, "Номер первой стопки: ")];
        ItemStack second = stacks[ReadIndex(stacks, "Номер второй стопки: ")];

        if (first == second)
        {
            Console.WriteLine("Стопки одинаковые.");
        }
        else if (first > second)
        {
            Console.WriteLine("В первой стопке больше предметов.");
        }
        else if (first < second)
        {
            Console.WriteLine("Во второй стопке больше предметов.");
        }
        else
        {
            Console.WriteLine("Количество одинаковое, но предметы разные.");
        }
    }

    private static int ReadIndex(List<ItemStack> stacks, string prompt)
    {
        int number = ReadNumber(prompt);
        if (number < 1 || number > stacks.Count)
        {
            throw new ArgumentException("Стопка с таким номером не найдена.");
        }

        return number - 1;
    }

    private static int ReadNumber(string prompt)
    {
        Console.Write(prompt);
        if (!int.TryParse(Console.ReadLine(), out int number))
        {
            throw new ArgumentException("Введите целое число.");
        }

        return number;
    }
}
