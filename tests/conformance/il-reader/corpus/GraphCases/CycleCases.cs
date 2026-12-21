#nullable enable
using System;

public sealed class Node
{
    public int Value;
    public Node? Next;
}

public static class CycleCase
{
    public static int Run()
    {
        Node root = new() { Value = 21 };
        root.Next = root;
        Node alias = root;

        return ReferenceEquals(alias, root) ? root.Value + alias.Value : 0;
    }
}

public static class EscapeCase
{
    private static Node? saved;

    public static Func<Node> Save()
    {
        Node root = new() { Value = 21 };
        root.Next = root;
        Node alias = root;
        saved = alias;
        return () => alias;
    }

    public static void ChangeAndClear(Func<Node> read)
    {
        if (saved is null || !ReferenceEquals(saved, read()))
        {
            throw new InvalidOperationException("The static field lost the alias");
        }
        saved.Value *= 2;
        saved = null;
    }
}
