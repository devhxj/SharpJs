using System.Collections.Concurrent;
using SharpJs.Web;

[Chunk("collection-factories.js")]
public static class CollectionFactories
{
    public static string Segment(bool exhausted)
    {
        IEnumerable<byte> segment = new ArraySegment<byte>([11, 12, 13], 1, 2);
        using var cursor = segment.GetEnumerator();
        if (exhausted) while (cursor.MoveNext()) { }
        try { return cursor.Current.ToString(); }
        catch (InvalidOperationException error) { return error.Message + "/" + segment.Select(n => (int)n).Sum(); }
    }

    private sealed class Both : IEnumerable<int>, IEnumerable<string>
    {
        public int Trace;
        IEnumerator<int> IEnumerable<int>.GetEnumerator()
        {
            Trace = Trace * 10 + 1;
            return new Cursor(this);
        }
        IEnumerator<string> IEnumerable<string>.GetEnumerator() => ((IEnumerable<string>)new[] { "text" }).GetEnumerator();
        System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator() => throw new NotSupportedException();

        private sealed class Cursor(Both owner) : IEnumerator<int>
        {
            private int index;
            int IEnumerator<int>.Current => index;
            object System.Collections.IEnumerator.Current => throw new NotSupportedException();
            public bool MoveNext() => ++index <= 2;
            public void Reset() => throw new NotSupportedException();
            public void Dispose() => owner.Trace = owner.Trace * 10 + 2;
        }
    }

    public static string Sequences(int mode)
    {
        IReadOnlyList<int> values = mode == 0 ? [4] : [5, 6];
        var both = new Both();
        IEnumerable<int> numbers = both;
        IEnumerable<string> text = both;
        var stored = new List<IEnumerable<int>> { numbers };
        var query = numbers.Select(value => mode == 2 && value == 2 ? throw new InvalidOperationException() : value * 10);
        if (!ReferenceEquals(stored[0], both) || both.Trace != 0) return "identity or eager";
        int first = query.First();
        int sum = -1;
        try { sum = query.Sum(); }
        catch (InvalidOperationException) { }
        return first + "/" + sum + "/" + both.Trace + "/" + text.First() + "/" +
            values.Select(n => n + 1).Sum() + "/" + new Queue<int>(values).Dequeue();
    }

    public static string Initialize(bool empty)
    {
        string? item = null;
        int calls = 0;
        string Create()
        {
            calls++;
            return empty ? null! : "created";
        }
        string first = LazyInitializer.EnsureInitialized(ref item, Create);
        return first + "/" + LazyInitializer.EnsureInitialized(ref item, Create) + "/" + calls;
    }

    public static string First(bool empty)
    {
        string[] names = empty ? [] : ["Ada", "Bob"];
        int[] values = empty ? [] : [1, 2, 3];
        int calls = 0;
        int even = values.FirstOrDefault(value => { calls++; return value % 2 == 0; });
        return (names.FirstOrDefault() ?? "-") + "/" + values.FirstOrDefault() + "/" + even + "/" + calls;
    }

    public static string Sorted(int mode)
    {
        var items = new SortedSet<int> { 3, 1, 7, 2, 1 };
        if (mode == 1) items.CopyTo(new int[2]);
        if (mode == 2)
        {
            var cursor = items.GetEnumerator();
            items.Add(5);
            cursor.MoveNext();
        }
        if (mode == 3) return ((System.Collections.IEnumerator)items.GetEnumerator()).Current.ToString()!;
        var values = new int[items.Count];
        items.CopyTo(values);
        return string.Join(",", values);
    }

    public static string TupleLinks()
    {
        var list = new LinkedList<(string Name, int Index)>();
        var first = list.AddFirst(("left", 1));
        var last = list.AddLast(("right", 2));
        var detached = first.Value;
        detached.Index++;
        list.Remove(last);
        list.AddFirst(last);
        try { list.AddFirst(last); return "attached twice"; }
        catch (InvalidOperationException error) { return error.Message + "/" + list.First!.Value.Name + "/" + list.Last!.Value.Index + "/" + detached.Index; }
    }

    public static string Average(bool empty)
    {
        string[] rows = empty ? [] : ["AA", "b"];
        try { return (rows.Average(row => row.Length) * 10).ToString(); }
        catch (InvalidOperationException error) { return error.Message; }
    }

    public static int Snapshot(bool missing)
    {
        var source = new Dictionary<(ushort, int), string> { [((ushort)3, 7)] = "abc" };
        var copy = new Dictionary<(ushort, int), string>(source);
        source.Clear();
        var list = new List<int> { 3, 2, 5, 2 };
        int calls = 0;
        int position = list.FindIndex(x => { calls++; return !missing && x == 2; });
        var queue = new Queue<int>(list.Where(x => x > 2));
        list.Clear();
        return copy[((ushort)3, 7)].Length * 10000 + (position + 1) * 1000 + calls * 100
            + queue.Dequeue() * 10 + queue.Dequeue();
    }

    public static int Factory(bool reenter)
    {
        var map = new ConcurrentDictionary<string, int>(StringComparer.OrdinalIgnoreCase);
        int calls = 0;
        int first = map.GetOrAdd("Key", key =>
        {
            calls++;
            if (reenter) map.TryAdd("KEY", 8);
            return key.Length;
        });
        int second = map.GetOrAdd("key", _ => { calls++; return -1; });
        try { map.GetOrAdd("absent", _ => throw new InvalidOperationException()); }
        catch (InvalidOperationException) { }
        try { map.GetOrAdd("Key", (Func<string, int>)null!); return -2; }
        catch (ArgumentNullException e) when (e.ParamName == "valueFactory") { }
        return first * 1000 + second * 100 + calls * 10 + map.Count;
    }

    public static bool Alternate(bool ignoreCase)
    {
        var words = new HashSet<string>(ignoreCase ? StringComparer.OrdinalIgnoreCase : StringComparer.Ordinal);
        var view = words.GetAlternateLookup<ReadOnlySpan<char>>();
        words.Add("word");
        var slice = " WORD!".AsSpan(1, 4);
        if (!view.Contains("word") || view.Contains(slice) != ignoreCase) return false;
        words.Clear();
        if (view.Contains("word")) return false;
        try
        {
            new HashSet<string>(EqualityComparer<object>.Default).GetAlternateLookup<ReadOnlySpan<char>>();
            return false;
        }
        catch (InvalidOperationException) { return true; }
    }

    private sealed class Residue : IComparer<int>
    {
        int IComparer<int>.Compare(int x, int y) => x % 3 - y % 3;
    }

    public static int Order(bool descending)
    {
        int[] input = [5, 1, 6, 4, 8, 2];
        int calls = 0;
        var reverse = Comparer<int>.Create((a, b) => b - a);
        var query = descending
            ? input.OrderByDescending(x => { calls++; return x; }, new Residue()).ThenBy(x => x, reverse)
            : input.OrderBy(x => { calls++; return x; }, new Residue()).ThenByDescending(x => x, reverse);
        if (calls != 0) return -1;
        int result = 0;
        foreach (var value in query) result = result * 10 + value;
        return result * 10 + calls;
    }
}
