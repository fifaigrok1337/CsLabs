using System;

internal class MeasurementDisplay
{
    private const int HistoryLength = 20;
    private const int MaxValue = 100;
    private const int GraphStep = 10;

    private readonly int[] _cpuHistory = new int[HistoryLength];
    private readonly int[] _memoryHistory = new int[HistoryLength];
    private readonly int[] _temperatureHistory = new int[HistoryLength];
    private int _count;

    public void OnDataReceived(double cpu, double memory, double temperature)
    {
        AddMeasurement(_cpuHistory, (int)Math.Round(cpu));
        AddMeasurement(_memoryHistory, (int)Math.Round(memory));
        AddMeasurement(_temperatureHistory, (int)Math.Round(temperature));

        if (_count < HistoryLength)
        {
            _count++;
        }

        PrintGraphs();
    }

    private void AddMeasurement(int[] history, int value)
    {
        if (_count < history.Length)
        {
            history[_count] = value;
            return;
        }

        Array.Copy(history, 1, history, 0, history.Length - 1);
        history[history.Length - 1] = value;
    }

    private void PrintGraphs()
    {
        if (!Console.IsOutputRedirected)
        {
            Console.Clear();
        }

        Console.WriteLine($"CPU: {_cpuHistory[_count - 1]}%  " +
                          $"RAM: {_memoryHistory[_count - 1]}%  " +
                          $"TEMP: {_temperatureHistory[_count - 1]} °C");
        Console.WriteLine($"Измерений: {_count}/{HistoryLength}");
        Console.WriteLine("     CPU                   RAM                   TEMP");

        for (int level = MaxValue; level > 0; level -= GraphStep)
        {
            Console.WriteLine($"{level,3} |{GetGraphRow(_cpuHistory, level)}|" +
                              $"|{GetGraphRow(_memoryHistory, level)}|" +
                              $"|{GetGraphRow(_temperatureHistory, level)}|");
        }

        string border = new string('-', HistoryLength);
        Console.WriteLine($"  0 +{border}++{border}++{border}+");
        Console.WriteLine("Для выхода из мониторинга нажмите Enter.");
    }

    private string GetGraphRow(int[] history, int level)
    {
        char[] row = new char[history.Length];

        Array.Fill(row, ' ');
        for (int i = 0; i < _count; i++)
        {
            if (history[i] > level - GraphStep)
            {
                row[i] = '#';
            }
        }

        return new string(row);
    }
}
