using System;
using System.IO;
using System.Text;
using System.Threading;

internal class Program
{
    private const int MeasurementInterval = 1000;

    private static void Main(string[] args)
    {
        Console.OutputEncoding = Encoding.UTF8;
        MeasurementDisplay display = new MeasurementDisplay();

        if (args.Length > 0 && args[0] == "--file")
        {
            RunFromFile(display);
            return;
        }

        ServerMonitor monitor = new ServerMonitor();
        monitor.DataReceived += display.OnDataReceived;
        Console.WriteLine("Мониторинг запущен. Для выхода нажмите Enter.");
        monitor.Start();
        Console.ReadLine();
        monitor.Stop();
    }

    private static void RunFromFile(MeasurementDisplay display)
    {
        string path = Path.Combine(AppContext.BaseDirectory, "measurements.txt");

        try
        {
            foreach (string line in File.ReadLines(path))
            {
                string[] values = line.Split('|');

                if (values.Length != 3 ||
                    !int.TryParse(values[0], out int cpu) ||
                    !int.TryParse(values[1], out int memory) ||
                    !int.TryParse(values[2], out int temperature) ||
                    cpu < 0 || cpu > 100 || memory < 0 || memory > 100 ||
                    temperature < 0 || temperature > 100)
                {
                    Console.WriteLine($"Некорректная строка: {line}");
                    continue;
                }

                display.OnDataReceived(cpu, memory, temperature);
                Thread.Sleep(MeasurementInterval);
            }
        }
        catch (IOException exception)
        {
            Console.WriteLine($"Ошибка чтения файла: {exception.Message}");
        }
        catch (UnauthorizedAccessException exception)
        {
            Console.WriteLine($"Ошибка доступа к файлу: {exception.Message}");
        }
    }
}
