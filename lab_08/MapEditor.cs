using System;

internal class MapEditor
{
    public static void Run(Map map)
    {
        Map? backup = null;
        map.Print();

        while (true)
        {
            PrintMenu();

            switch (Console.ReadLine())
            {
                case "1":
                    map = CreateMap(map);
                    break;
                case "2":
                    EditCell(map);
                    break;
                case "3":
                    map.Print();
                    break;
                case "4":
                    PlacePlayer(map);
                    break;
                case "5":
                    MovePlayer(map);
                    break;
                case "6":
                    backup = map.Copy();
                    Console.WriteLine("Карта сохранена.");
                    break;
                case "7":
                    if (backup == null)
                    {
                        Console.WriteLine("Нет сохранённой карты.");
                    }
                    else
                    {
                        map = backup.Copy();
                        map.Print();
                    }

                    break;
                case "0":
                case null:
                    return;
                default:
                    Console.WriteLine("Неверный пункт меню.");
                    break;
            }
        }
    }

    private static void PrintMenu()
    {
        Console.WriteLine();
        Console.WriteLine("1. Создать карту");
        Console.WriteLine("2. Изменить клетку");
        Console.WriteLine("3. Показать карту");
        Console.WriteLine("4. Разместить игрока");
        Console.WriteLine("5. Переместить игрока");
        Console.WriteLine("6. Сохранить карту");
        Console.WriteLine("7. Восстановить карту");
        Console.WriteLine("0. Выход");
        Console.Write("Выберите действие: ");
    }

    private static Map CreateMap(Map map)
    {
        Console.Write("Введите ширину и высоту через пробел: ");

        if (!TryReadPair(out int width, out int height) || width <= 0 || height <= 0)
        {
            Console.WriteLine("Неверный размер карты.");
            return map;
        }

        return new Map(width, height);
    }

    private static void EditCell(Map map)
    {
        if (!TryReadPosition(out Position position))
        {
            return;
        }

        Console.Write("Тип клетки (#, ., W): ");
        string type = Console.ReadLine() ?? "";

        if (type.Length != 1 || !map.SetCell(position, type[0]))
        {
            Console.WriteLine("Нельзя изменить клетку.");
            return;
        }

        map.Print();
    }

    private static void PlacePlayer(Map map)
    {
        if (!TryReadPosition(out Position position))
        {
            return;
        }

        if (!map.PlacePlayer(position))
        {
            Console.WriteLine("Нельзя разместить игрока.");
            return;
        }

        map.Print();
    }

    private static void MovePlayer(Map map)
    {
        Console.Write("Направление (W — вверх, A — влево, S — вниз, D — вправо): ");
        string direction = (Console.ReadLine() ?? "").Trim().ToUpperInvariant();
        int deltaX = 0;
        int deltaY = 0;

        switch (direction)
        {
            case "W":
                deltaY = -1;
                break;
            case "A":
                deltaX = -1;
                break;
            case "S":
                deltaY = 1;
                break;
            case "D":
                deltaX = 1;
                break;
            default:
                Console.WriteLine("Неверное направление.");
                return;
        }

        if (!map.MovePlayer(deltaX, deltaY))
        {
            Console.WriteLine("Перемещение невозможно.");
            return;
        }

        map.Print();
    }

    private static bool TryReadPosition(out Position position)
    {
        Console.Write("Введите X и Y через пробел (нумерация с 0): ");
        position = default;

        if (!TryReadPair(out int x, out int y))
        {
            Console.WriteLine("Неверные координаты.");
            return false;
        }

        position = new Position(x, y);
        return true;
    }

    private static bool TryReadPair(out int first, out int second)
    {
        string[] parts = (Console.ReadLine() ?? "").Split(' ', StringSplitOptions.RemoveEmptyEntries);
        first = 0;
        second = 0;

        return parts.Length == 2 && int.TryParse(parts[0], out first) &&
               int.TryParse(parts[1], out second);
    }
}
