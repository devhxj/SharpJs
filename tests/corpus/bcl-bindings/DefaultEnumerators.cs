using SharpJs.Web;

[Chunk("default-enumerators.js")]
public static class DefaultEnumerators
{
    private struct Item { public int Value; }

    public static int Current(int mode)
    {
        switch (mode)
        {
            case 0:
                var list = default(List<Item>.Enumerator);
                var copy = list.Current;
                copy.Value = 3;
                list.Dispose();
                return copy.Value * 10 + list.Current.Value;
            case 1:
                var map = default(Dictionary<int, string>.Enumerator);
                var pair = map.Current;
                map.Dispose();
                return pair.Key + (pair.Value == null ? 1 : -1);
            case 2:
                var keys = default(Dictionary<int, string>.KeyCollection.Enumerator);
                int key = keys.Current;
                keys.Dispose();
                return key;
            case 3:
                var values = default(Dictionary<int, string>.ValueCollection.Enumerator);
                var value = values.Current;
                values.Dispose();
                return value == null ? 1 : -1;
            case 4:
                var set = default(HashSet<int>.Enumerator);
                var member = set.Current;
                set.Dispose();
                return member;
            case 5:
                var stack = default(Stack<string>.Enumerator);
                var top = stack.Current;
                stack.Dispose();
                return top == null ? 1 : -1;
            default:
                var queue = default(Queue<int>.Enumerator);
                int first = queue.Current;
                queue.Dispose();
                return first;
        }
    }

    public static bool Advance(int mode) => mode switch
    {
        0 => default(List<int>.Enumerator).MoveNext(),
        1 => default(Dictionary<int, string>.Enumerator).MoveNext(),
        2 => default(Dictionary<int, string>.KeyCollection.Enumerator).MoveNext(),
        3 => default(Dictionary<int, string>.ValueCollection.Enumerator).MoveNext(),
        4 => default(HashSet<int>.Enumerator).MoveNext(),
        5 => default(Stack<int>.Enumerator).MoveNext(),
        _ => default(Queue<int>.Enumerator).MoveNext()
    };

    public static async Task<int> Suspend(int mode)
    {
        var cursor = default(List<int>.Enumerator);
        if (mode != 0) cursor = new List<int> { 7, 9 }.GetEnumerator();
        try
        {
            await Task.Yield();
            return mode == 0 ? cursor.Current : cursor.MoveNext() ? cursor.Current : -1;
        }
        finally
        {
            cursor.Dispose();
            cursor = default;
        }
    }
}
