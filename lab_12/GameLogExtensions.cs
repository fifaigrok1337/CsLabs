using System.Text;
using GameReplay;

public static class GameLogExtensions
{
    public static void AppendGameEvent(this StringBuilder builder, int step,
        ReplayCell target, string result)
    {
        builder.Append("Ход ").Append(step)
            .Append(" | (").Append(target.X).Append(", ").Append(target.Y)
            .Append(") | ").AppendLine(result);
    }
}
