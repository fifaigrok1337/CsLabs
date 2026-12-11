using System;

internal class Player
{
    public string Login { get; }
    public int Level { get; private set; }
    public int Health { get; private set; }
    public bool IsOnline { get; private set; }

    public Player(string login, int level, int health, bool isOnline)
    {
        if (string.IsNullOrWhiteSpace(login))
        {
            throw new ArgumentException("Логин не может быть пустым.");
        }

        Login = login;
        ChangeCharacteristics(level, health);
        IsOnline = isOnline;
    }

    public void Connect()
    {
        IsOnline = true;
    }

    public void Disconnect()
    {
        IsOnline = false;
    }

    public void ChangeCharacteristics(int level, int health)
    {
        if (level < 1 || health < 0)
        {
            throw new ArgumentException("Уровень должен быть положительным, а здоровье неотрицательным.");
        }

        Level = level;
        Health = health;
    }

    public void PrintInfo()
    {
        string status = IsOnline ? "В сети" : "Не в сети";
        Console.WriteLine($"Логин: {Login}, уровень: {Level}, здоровье: {Health}, статус: {status}");
    }
}
