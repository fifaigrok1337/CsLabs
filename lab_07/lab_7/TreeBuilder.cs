using System;
using System.Collections.Generic;
using System.Text;

public static class TreeBuilder
{
    private const string BeginPrefix = "BEGIN ";
    private const string EndMarker = "END";

    private sealed class DirectoryNode
    {
        public string Name { get; }
        public List<DirectoryNode> Children { get; } = new List<DirectoryNode>();

        public DirectoryNode(string name)
        {
            Name = name;
        }
    }

    public static string Build(string[] lines)
    {
        if (lines.Length == 0 || string.IsNullOrWhiteSpace(lines[0]))
        {
            throw new FormatException("Не указан корневой каталог.");
        }

        DirectoryNode root = new DirectoryNode(lines[0].Trim());
        int lineIndex = 1;
        ReadChildren(root, lines, ref lineIndex, 0);

        StringBuilder tree = new StringBuilder(root.Name);
        AppendChildren(root, tree, string.Empty);
        return tree.ToString();
    }

    private static void ReadChildren(DirectoryNode parent, string[] lines, ref int lineIndex, int depth)
    {
        while (lineIndex < lines.Length)
        {
            string line = lines[lineIndex].Trim();
            lineIndex++;

            if (line.Length == 0)
            {
                continue;
            }

            if (line == EndMarker)
            {
                if (depth == 0)
                {
                    throw new FormatException($"Лишний END в строке {lineIndex}.");
                }

                return;
            }

            if (!line.StartsWith(BeginPrefix, StringComparison.Ordinal))
            {
                throw new FormatException($"Некорректная строка {lineIndex}: {line}");
            }

            DirectoryNode child = new DirectoryNode(line.Substring(BeginPrefix.Length).Trim());
            ReadChildren(child, lines, ref lineIndex, depth + 1);
            parent.Children.Add(child);
        }

        if (depth > 0)
        {
            throw new FormatException("Отсутствует END для вложенного каталога.");
        }
    }

    private static void AppendChildren(DirectoryNode parent, StringBuilder tree, string indent)
    {
        for (int i = 0; i < parent.Children.Count; i++)
        {
            DirectoryNode child = parent.Children[i];
            bool isLast = i == parent.Children.Count - 1;
            tree.AppendLine();
            tree.Append(indent).Append(isLast ? "└─" : "├─").Append(child.Name);
            AppendChildren(child, tree, indent + (isLast ? "  " : "│ "));
        }
    }
}
