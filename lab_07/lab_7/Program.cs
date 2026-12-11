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
            string filePath = Path.Combine(AppContext.BaseDirectory, "tree.txt");
            string[] lines = File.ReadAllLines(filePath);
            Console.WriteLine(TreeBuilder.Build(lines));
        }
        catch (IOException exception)
        {
            Console.WriteLine($"Ошибка чтения файла: {exception.Message}");
        }
        catch (UnauthorizedAccessException exception)
        {
            Console.WriteLine($"Ошибка доступа к файлу: {exception.Message}");
        }
        catch (FormatException exception)
        {
            Console.WriteLine($"Ошибка формата дерева: {exception.Message}");
        }

        Console.WriteLine();
        Console.WriteLine("Нажмите Enter для выхода.");
        Console.ReadLine();
    }
}
