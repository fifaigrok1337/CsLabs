public struct Player
{
    public Position Position { get; private set; }

    public Player(Position position)
    {
        Position = position;
    }

    public void Move(Position position)
    {
        Position = position;
    }
}
