public class Monster : GameObject
{
    private const int Damage = 10;

    public Monster(int x, int y) : base(x, y)
    {
    }

    public override char MapSymbol => 'M';

    public override string Interact(Player player)
    {
        int previousHealth = player.Health;
        player.TakeDamage(Damage);

        if (previousHealth < Damage)
        {
            return $"Монстр атаковал. Здоровье: {player.Health}.";
        }

        return $"Монстр нанёс {Damage} урона. Здоровье: {player.Health}.";
    }
}
