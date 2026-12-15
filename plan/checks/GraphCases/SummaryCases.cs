public static class SummaryCases
{
    private static Node? saved;

    public static Node MixedAliases()
    {
        Node left = new();
        Node right = new();
        GraphCases.WriteInputs(left, left);
        GraphCases.WriteInputs(left, right);
        return left;
    }

    public static Node Ambiguous(bool flag)
    {
        Node left = new();
        Node right = new();
        GraphCases.WriteInputs(left, flag ? left : right);
        return left;
    }

    public static Node SameChoice(bool flag)
    {
        Node left = new();
        Node right = new();
        Node chosen = flag ? left : right;
        GraphCases.WriteInputs(chosen, chosen);
        return chosen;
    }

    public static void SameExternal(Node item)
    {
        GraphCases.WriteInputs(item, item);
    }

    public static void PreserveOther(Node other, Node item)
    {
        other.Next = new();
        GraphCases.WriteInputs(item, item);
    }

    public static void SeparateInputs(Node first, Node second)
    {
        GraphCases.WriteInputs(first, second);
    }

    public static Node ReassignedArgument()
    {
        Node first = new();
        Node current = first;
        GraphCases.WriteInputs(current, current = new());
        return first;
    }

    private static Node? Observe(Node first, Node second)
    {
        first.Next = new();
        Node? observed = second.Next;
        second.Next = null;
        return observed;
    }

    public static Node? ObserveBeforeClear(Node item)
    {
        return Observe(item, item);
    }

    public static Node ReboundReceiver()
    {
        Node first = new();
        Node current = first;
        current.Next = new() { Next = current = new() };
        return first;
    }

    private static System.Func<Node> MakeReader(Node replacement)
    {
        Node current = new();
        System.Func<Node> read = () => current;
        current = replacement;
        return read;
    }

    public static Node PairReaders()
    {
        Node first = new() { Value = 21 };
        Node second = new() { Value = 42 };
        var left = MakeReader(first);
        var right = MakeReader(second);
        left().Next = right();
        return first;
    }

    public static System.Func<Node> RepeatReader(int count)
    {
        System.Func<Node> read;
        do
        {
            read = MakeReader(new());
            count--;
        }
        while (count > 0);
        return read;
    }

    private static Node? TakeNext(Node item)
    {
        Node? previous = item.Next;
        item.Next = null;
        return previous;
    }

    public static Node? ReadBeforeClear()
    {
        Node item = new();
        item.Next = new() { Value = 42 };
        return TakeNext(item);
    }

    private static Node? ClearThenRead(Node first, Node second)
    {
        first.Next = null;
        return second.Next;
    }

    public static Node? ReadAfterClear()
    {
        Node left = new();
        Node right = new();
        left.Next = new();
        right.Next = new() { Value = 42 };
        saved = ClearThenRead(left, left);
        return ClearThenRead(left, right);
    }

    private static Node Store(Node item)
    {
        saved = item;
        return item;
    }

    private static Node Select(Node first, Node second) => second;

    public static Node NamedArguments()
    {
        Node left = new() { Value = 21 };
        Node right = new() { Value = 42 };
        return Select(second: Store(right), first: Store(left));
    }

    public static Node? Exchange(Node? value)
    {
        Node? previous = saved;
        saved = value;
        return previous;
    }

    public static Node? ExchangeTwice()
    {
        Node item = new() { Value = 42 };
        Exchange(item);
        return Exchange(null);
    }

    private static Node Push(Node? previous)
    {
        Node current = new();
        current.Next = previous;
        return current;
    }

    public static Node LoopCalls(int count)
    {
        Node? head = null;
        do
        {
            head = Push(head);
            count--;
        }
        while (count > 0);
        head.Next = null;
        return head;
    }

    private static void MaybeClear(Node item, bool clear)
    {
        if (clear)
        {
            item.Next = null;
        }
    }

    public static Node ConditionalClear(bool clear)
    {
        Node item = new();
        item.Next = new();
        MaybeClear(item, clear);
        return item;
    }

    public static Node Recursive(Node item) => Recursive(item);

    private static void UnknownEffect(Node item)
    {
        item.Next = new();
        System.GC.KeepAlive(item);
    }

    public static Node CallsUnknown()
    {
        Node item = new();
        UnknownEffect(item);
        return item;
    }
}
