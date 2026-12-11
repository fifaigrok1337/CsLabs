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
            MapEditor.Run(Map.Load(Path.Combine(AppContext.BaseDirectory, "map.txt")));
        }
        catch (IOException exception)
        {
            Console.WriteLine("Ошибка чтения карты: " + exception.Message);
        }
        catch (FormatException exception)
        {
            Console.WriteLine(exception.Message);
        }
    }
}
