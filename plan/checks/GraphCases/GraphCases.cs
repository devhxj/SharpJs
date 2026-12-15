using System;

public static class GraphCases
{
    public static Func<Node> ReturnReader()
    {
        Func<Node> read = EscapeCase.Save();
        EscapeCase.ChangeAndClear(read);
        return read;
    }

    public static Func<Node> ReplaceCapture()
    {
        Node current = new() { Value = 1 };
        Func<Node> read = () => current;
        current = new() { Value = 2 };
        return read;
    }

    public static Node ClearAlias()
    {
        Node root = new();
        root.Next = new();
        Node other = root;
        other.Next = null;
        return root;
    }

    public static Node ClearChosen(bool flag)
    {
        Node left = new();
        Node right = new();
        left.Next = new();
        Node chosen = flag ? left : right;
        chosen.Next = null;
        return left;
    }

    public static Node CrossedPaths(bool flag)
    {
        Node left = new();
        Node right = new();
        Node payload = new();
        if (flag)
        {
            left.Next = payload;
            return right;
        }
        right.Next = payload;
        return left;
    }

    public static Node DetachChain(int count)
    {
        Node? head = null;
        do
        {
            Node current = new();
            current.Next = head;
            head = current;
            count--;
        }
        while (count > 0);
        head.Next = null;
        return head;
    }

    public static Node? KeepFirst(int count)
    {
        Node? first = null;
        Node last;
        do
        {
            last = new();
            last.Next = new();
            if (first is null)
            {
                first = last;
            }
            count--;
        }
        while (count > 0);
        last.Next = null;
        return first;
    }

    private static Node Create() => new();

    public static Node TwoCalls()
    {
        Node first = Create();
        Node second = Create();
        second.Next = first;
        return first;
    }

    public static void WriteInputs(Node first, Node second)
    {
        first.Next = new();
        second.Next = null;
    }

    public static Node SameInput()
    {
        Node item = new();
        WriteInputs(item, item);
        return item;
    }

    private static Node? cache;

    public static void StoreThroughCache(bool replace)
    {
        if (replace)
        {
            cache = new();
        }
        if (cache is null)
        {
            return;
        }
        Node previous = cache;
        cache = null;
        previous.Next = new();
    }

    public static Node UnknownCall()
    {
        Node root = new();
        GC.KeepAlive(root);
        return root;
    }

    public static Node PendingReturn()
    {
        Node root = new();
        try
        {
            return root;
        }
        finally
        {
            root.Value++;
        }
    }
}
