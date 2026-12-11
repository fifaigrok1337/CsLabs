using System;
using System.IO;

public class World
{
    private readonly string[] _mapRows;
    private readonly GameObject?[,] _objects;

    public Player Player { get; } = new Player();

    private World(string[] mapRows, int width, int height)
    {
        _mapRows = mapRows;
        _objects = new GameObject?[height, width];

        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                _objects[y, x] = CreateObject(mapRows[y][x], x, y);
            }
        }
    }

    public static World Load(string path)
    {
        string[] lines = File.ReadAllLines(path);
        string[] size = lines[0].Split('|');
        int width = int.Parse(size[0]);
        int height = int.Parse(size[1]);

        string[] mapRows = new string[height];
        Array.Copy(lines, 1, mapRows, 0, height);

        return new World(mapRows, width, height);
    }

    private static GameObject? CreateObject(char symbol, int x, int y)
    {
        switch (symbol)
        {
            case 'M':
                return new Monster(x, y);
            case 'F':
                return new Campfire(x, y);
            case 'C':
                return new Chest(x, y);
            default:
                return null;
        }
    }

    public GameObject? FindAt(int x, int y)
    {
        if (x < 0 || x >= _objects.GetLength(1) ||
            y < 0 || y >= _objects.GetLength(0))
        {
            return null;
        }

        return _objects[y, x];
    }

    public string[] GetMapRows()
    {
        string[] rows = new string[_mapRows.Length];

        for (int y = 0; y < rows.Length; y++)
        {
            char[] row = _mapRows[y].ToCharArray();

            for (int x = 0; x < row.Length; x++)
            {
                GameObject? gameObject = _objects[y, x];
                if (gameObject != null)
                {
                    row[x] = gameObject.MapSymbol;
                }
            }

            rows[y] = new string(row);
        }

        return rows;
    }
}
