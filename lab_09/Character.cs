using System;

public class Character
{
    private const int ExperiencePerLevel = 100;
    private readonly string _name;
    private readonly int _maxHealth;

    public string Name => _name;
    public int MaxHealth => _maxHealth;
    public string CharacterClass { get; }
    public int Level { get; private set; }
    public int Experience { get; private set; }
    public int Health { get; private set; }
    public int Gold { get; private set; }
    public int Strength { get; }
    public int Defense { get; }

    public Character(string name, string characterClass, int maxHealth,
        int level, int experience, int gold, int strength, int defense)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Имя персонажа не может быть пустым.");
        }

        if (string.IsNullOrWhiteSpace(characterClass))
        {
            throw new ArgumentException("Класс персонажа не может быть пустым.");
        }

        if (maxHealth <= 0 || level <= 0)
        {
            throw new ArgumentException("Максимальное здоровье и уровень должны быть больше нуля.");
        }

        CheckNonNegative(experience);
        CheckNonNegative(gold);
        CheckNonNegative(strength);
        CheckNonNegative(defense);

        _name = name;
        _maxHealth = maxHealth;
        CharacterClass = characterClass;
        Level = level;
        Experience = experience;
        Health = maxHealth;
        Gold = gold;
        Strength = strength;
        Defense = defense;
    }

    public void TakeDamage(int amount)
    {
        CheckNonNegative(amount);
        Health = Math.Max(0, Health - amount);
    }

    public void Heal(int amount)
    {
        CheckNonNegative(amount);
        Health += Math.Min(amount, MaxHealth - Health);
    }

    public void GainExperience(int amount)
    {
        CheckNonNegative(amount);
        Experience = checked(Experience + amount);
    }

    public void LevelUp()
    {
        if (Experience < ExperiencePerLevel)
        {
            throw new InvalidOperationException("Для повышения уровня нужно 100 единиц опыта.");
        }

        Level = checked(Level + 1);
        Experience -= ExperiencePerLevel;
    }

    public void GainGold(int amount)
    {
        CheckNonNegative(amount);
        Gold = checked(Gold + amount);
    }

    public void SpendGold(int amount)
    {
        CheckNonNegative(amount);

        if (amount > Gold)
        {
            throw new InvalidOperationException("Недостаточно золота.");
        }

        Gold -= amount;
    }

    private static void CheckNonNegative(int amount)
    {
        if (amount < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(amount),
                "Значение не может быть отрицательным.");
        }
    }
}
