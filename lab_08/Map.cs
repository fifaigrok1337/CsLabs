using System;
using System.IO;

public class Map
{
    private readonly Cell[,] _cells;
    private Player? _player;

    public int Width { get; }
    public int Height { get; }

    public Map(int width, int height)
    {
        Width = width;
        Height = height;
        _cells = new Cell[height, width];

        for (int y = 0; y < Height; y++)
        {
            for (int x = 0; x < Width; x++)
            {
                _cells[y, x] = new Cell('.');
            }
        }
    }

    private Map(Map source)
    {
        Width = source.Width;
        Height = source.Height;
        _cells = (Cell[,])source._cells.Clone();
        _player = source._player;
    }

    public static Map Load(string path)
    {
        string[] lines = File.ReadAllLines(path);

        if (lines.Length == 0)
        {
            throw new FormatException("Файл карты пуст.");
        }

        string[] size = lines[0].Split('|');

        if (size.Length != 2 ||
            !int.TryParse(size[0], out int width) ||
            !int.TryParse(size[1], out int height) ||
            width <= 0 || height <= 0 || height != lines.Length - 1)
        {
            throw new FormatException("Неверный размер карты.");
        }

        Map map = new Map(width, height);

        for (int y = 0; y < height; y++)
        {
            string row = lines[y + 1];

            if (row.Length != width)
            {
                throw new FormatException("Неверная длина строки карты.");
            }

            for (int x = 0; x < width; x++)
            {
                Position position = new Position(x, y);
                char type = row[x];

                if (type == 'P')
                {
                    if (map._player.HasValue || !map.PlacePlayer(position))
                    {
                        throw new FormatException("Неверное размещение игрока.");
                    }
                }
                else if (!map.SetCell(position, type))
                {
                    throw new FormatException("Недопустимый символ карты.");
                }
            }
        }

        return map;
    }

    public bool SetCell(Position position, char type)
    {
        if (!IsInside(position) || (type != '#' && type != '.' && type != 'W'))
        {
            return false;
        }

        if (type == '#' && IsPlayerAt(position))
        {
            return false;
        }

        _cells[position.Y, position.X] = new Cell(type);
        return true;
    }

    public bool PlacePlayer(Position position)
    {
        if (!CanEnter(position))
        {
            return false;
        }

        _player = new Player(position);
        return true;
    }

    public bool MovePlayer(int deltaX, int deltaY)
    {
        if (!_player.HasValue)
        {
            return false;
        }

        Player player = _player.Value;
        Position position = new Position(
            player.Position.X + deltaX, player.Position.Y + deltaY);

        if (!CanEnter(position))
        {
            return false;
        }

        // Player — структура, поэтому изменённую копию нужно записать обратно.
        player.Move(position);
        _player = player;
        return true;
    }

    public Map Copy()
    {
        return new Map(this);
    }

    public void Print()
    {
        for (int y = 0; y < Height; y++)
        {
            for (int x = 0; x < Width; x++)
            {
                Position position = new Position(x, y);
                Console.Write(IsPlayerAt(position) ? 'P' : _cells[y, x].Type);
            }

            Console.WriteLine();
        }
    }

    private bool IsInside(Position position)
    {
        return position.X >= 0 && position.X < Width &&
               position.Y >= 0 && position.Y < Height;
    }

    private bool CanEnter(Position position)
    {
        return IsInside(position) && _cells[position.Y, position.X].Type != '#';
    }

    private bool IsPlayerAt(Position position)
    {
        return _player.HasValue &&
               _player.Value.Position.X == position.X &&
               _player.Value.Position.Y == position.Y;
    }
}
