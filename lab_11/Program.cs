using System;
using System.IO;
using System.Text;

internal class Program
{
    private static void Main()
    {
        Console.InputEncoding = Encoding.UTF8;
        Console.OutputEncoding = Encoding.UTF8;

        try
        {
            StackMenu.Run(StackMenu.LoadStacks(Path.Combine(AppContext.BaseDirectory, "stacks.txt")));
        }
        catch (IOException exception)
        {
            Console.WriteLine("Ошибка чтения файла: " + exception.Message);
        }
        catch (UnauthorizedAccessException exception)
        {
            Console.WriteLine("Ошибка доступа к файлу: " + exception.Message);
        }
        catch (FormatException exception)
        {
            Console.WriteLine(exception.Message);
        }
    }
}
