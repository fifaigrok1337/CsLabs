using System;
using System.IO;
using System.Text;

internal class Program
{
    private static void Main()
    {
        Console.InputEncoding = Encoding.UTF8;
        Console.OutputEncoding = Encoding.UTF8;

        GameServer server = new GameServer();

        try
        {
            server.LoadPlayers(Path.Combine(AppContext.BaseDirectory, "players.csv"));
        }
        catch (IOException exception)
        {
            Console.WriteLine("Ошибка чтения файла: " + exception.Message);
            return;
        }
        catch (UnauthorizedAccessException exception)
        {
            Console.WriteLine("Ошибка доступа к файлу: " + exception.Message);
            return;
        }
        catch (FormatException exception)
        {
            Console.WriteLine(exception.Message);
            return;
        }

        ServerMenu.Run(server);
    }
}
