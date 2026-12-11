using System;

internal class ItemStack
{
    public string Item { get; }
    public int Count { get; }

    public ItemStack(string item, int count)
    {
        if (string.IsNullOrWhiteSpace(item) || count <= 0)
        {
            throw new ArgumentException("Название предмета должно быть непустым, а количество положительным.");
        }

        Item = item.Trim();
        Count = count;
    }

    public static ItemStack operator +(ItemStack first, ItemStack second)
    {
        if (first.Item != second.Item)
        {
            throw new InvalidOperationException("Нельзя объединить разные предметы.");
        }

        return new ItemStack(first.Item, checked(first.Count + second.Count));
    }

    public static ItemStack[] operator /(ItemStack stack, int partCount)
    {
        if (partCount < 2 || partCount > stack.Count)
        {
            throw new ArgumentException("Недопустимое количество частей.");
        }

        ItemStack[] parts = new ItemStack[partCount];
        int remaining = stack.Count;

        for (int i = 0; i < parts.Length; i++)
        {
            int remainingParts = parts.Length - i;
            int count = remaining / remainingParts;
            if (remaining % remainingParts != 0)
            {
                count++;
            }

            parts[i] = new ItemStack(stack.Item, count);
            remaining -= count;
        }

        return parts;
    }

    public static bool operator >(ItemStack first, ItemStack second)
    {
        return first.Count > second.Count;
    }

    public static bool operator <(ItemStack first, ItemStack second)
    {
        return first.Count < second.Count;
    }

    public static bool operator ==(ItemStack? first, ItemStack? second)
    {
        if (first is null)
        {
            return second is null;
        }

        return first.Equals(second);
    }

    public static bool operator !=(ItemStack? first, ItemStack? second)
    {
        return !(first == second);
    }

    public override bool Equals(object? obj)
    {
        return obj is ItemStack stack && Item == stack.Item && Count == stack.Count;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(Item, Count);
    }

    public override string ToString()
    {
        return $"{Item}: {Count} шт.";
    }
}
