public class Campfire : GameObject
{
    private const int HealAmount = 5;

    public Campfire(int x, int y) : base(x, y)
    {
    }

    public override char MapSymbol => 'F';

    public override string Interact(Player player)
    {
        int previousHealth = player.Health;
        player.Heal(HealAmount);
        int restoredHealth = player.Health - previousHealth;

        if (restoredHealth == 0)
        {
            return "У игрока уже полное здоровье.";
        }

        return $"Костёр восстановил {restoredHealth} здоровья. Здоровье: {player.Health}.";
    }
}
