using System;

public class Player
{
    public const int MaxHealth = 30;

    public int Health { get; private set; } = MaxHealth;

    public void TakeDamage(int damage)
    {
        if (damage < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(damage));
        }

        Health -= Math.Min(Health, damage);
    }

    public void Heal(int amount)
    {
        if (amount < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(amount));
        }

        Health += Math.Min(MaxHealth - Health, amount);
    }
}
