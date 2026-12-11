using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

internal class GameServer
{
    private const int InitialLevel = 1;
    private const int InitialHealth = 100;

    private readonly List<Player> _players = new List<Player>();
    private readonly Dictionary<string, Player> _playersByLogin = new Dictionary<string, Player>(StringComparer.Ordinal);

    public void LoadPlayers(string filePath)
    {
        int lineNumber = 0;

        foreach (string line in File.ReadLines(filePath, Encoding.UTF8))
        {
            lineNumber++;

            if (string.IsNullOrWhiteSpace(line))
            {
                continue;
            }

            string[] fields = line.Split('|');

            if (fields.Length != 4 || string.IsNullOrWhiteSpace(fields[0]) ||
                !int.TryParse(fields[1], out int level) || level < 1 ||
                !int.TryParse(fields[2], out int health) || health < 0 ||
                !bool.TryParse(fields[3], out bool isOnline))
            {
                throw new FormatException($"Некорректные данные в строке {lineNumber}.");
            }

            string login = fields[0].Trim();

            if (_playersByLogin.ContainsKey(login))
            {
                throw new FormatException($"Повторяющийся логин в строке {lineNumber}: {login}.");
            }

            AddPlayer(new Player(login, level, health, isOnline));
        }
    }

    public void ConnectPlayer(string login)
    {
        Player? player = FindByDictionary(login);

        if (player == null)
        {
            AddPlayer(new Player(login, InitialLevel, InitialHealth, true));
            Console.WriteLine("Новый игрок подключён.");
            return;
        }

        if (player.IsOnline)
        {
            Console.WriteLine("Игрок уже в сети.");
            return;
        }

        player.Connect();
        Console.WriteLine("Игрок подключён.");
    }

    public void PrintPlayers()
    {
        if (_players.Count == 0)
        {
            Console.WriteLine("Игроков нет.");
            return;
        }

        foreach (Player player in _players)
        {
            player.PrintInfo();
        }
    }

    public Player? FindByList(string login)
    {
        foreach (Player player in _players)
        {
            if (string.Equals(player.Login, login, StringComparison.Ordinal))
            {
                return player;
            }
        }

        return null;
    }

    public Player? FindByDictionary(string login)
    {
        _playersByLogin.TryGetValue(login, out Player? player);
        return player;
    }

    private void AddPlayer(Player player)
    {
        _playersByLogin.Add(player.Login, player);
        _players.Add(player);
    }
}
