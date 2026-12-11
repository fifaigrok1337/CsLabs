using System;
using System.IO;
using GameReplay;

internal static class Program
{
    private static void Main()
    {
        string worldPath = Path.Combine(AppContext.BaseDirectory, "world.txt");
        string interactionsPath = Path.Combine(AppContext.BaseDirectory, "interactions.txt");

        World world = World.Load(worldPath);
        GameSession session = new GameSession(world, interactionsPath);

        ReplayScreen.Run(session);
    }
}
