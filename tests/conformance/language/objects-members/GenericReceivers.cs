using System;
using SharpJs.Web;

[ESModule("probe.js")]
public static class Entry
{
    private sealed record Item(int X)
    {
        public override int GetHashCode() => X;
    }

    private static int calls;

    private static object Replace<T>(ref T current, T next, object result)
    {
        calls++;
        current = next;
        return result;
    }

    private static bool Updated<T>(T current, T next, object expected) =>
        current!.Equals(Replace(ref current, next, expected));

    private static bool Same<T>(T current, object? expected) => current!.Equals(expected);
    private static int Hash<T>(T current) => current!.GetHashCode();

    public static int Run(int x)
    {
        var first = new Item(x);
        var next = new Item(x + 1);
        if (!Same(first, new Item(x)) || !Same<object>(first, new Item(x))) return -10;
        if (Hash(first) != x || Hash<object>(first) != x) return -11;
        calls = 0;
        // Roslyn 为引用类型保存调用前的引用。值类型则通过原地址读取替换后的值。
        if (Updated(first, next, next) || !Updated(first, next, first)) return -12;
        if (Updated<object>(first, next, next) || Updated("abc", "def", "def")) return -13;
        if (!Updated(1, 2, 2) || Updated(1, 2, 2L) || Updated(1, 2, 1)) return -14;
        try { Updated<Item>(null!, next, next); return -15; }
        catch (NullReferenceException) { }
        if (calls != 8) return -16;
        int? present = x, empty = null;
        if (!Same(present, x) || Same(present, (long)x) || !Same(empty, null)) return -17;
        if (Hash(present) != x || Hash(empty) != 0) return -18;
        return x + calls;
    }
}
