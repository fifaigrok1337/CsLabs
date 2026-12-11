public class Chest : GameObject
{
    private bool _isOpen;

    public Chest(int x, int y) : base(x, y)
    {
    }

    public override char MapSymbol => _isOpen ? 'c' : 'C';

    public override string Interact(Player player)
    {
        if (_isOpen)
        {
            return "Сундук уже открыт.";
        }

        _isOpen = true;
        return "Сундук открыт.";
    }
}
