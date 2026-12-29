using System;
using System.Collections;
using System.Collections.Generic;
using SharpJs.Web;

[ESModule("probe.js")]
public static class Entry
{
    private enum Color : byte { Red = 1, Blue = 2 }

    private static int closed;

    public static IEnumerator<int> Cursor(int x)
    {
        try
        {
            yield return x;
            yield return x + 1;
        }
        finally { closed++; }
    }

    public static IEnumerator Boxed(int x)
    {
        yield return x;
    }

    public static IEnumerable Objects(int x)
    {
        yield return x;
        yield return x + 1;
    }

    private static IEnumerable<int> Values(int x)
    {
        yield return x;
        yield return x + 1;
    }

    private static IEnumerable<Color?> Colors()
    {
        yield return Color.Red;
        yield return null;
        yield return Color.Blue;
    }

    public static int Run(int x)
    {
        closed = 0;
        var cursor = Cursor(x);
        IEnumerator view = cursor;
        if (cursor.Current != 0 || (int)view.Current != 0) return -1;
        if (!view.MoveNext() || cursor.Current != x || ReferenceEquals(view.Current, view.Current)) return -2;
        cursor.Dispose();
        cursor.Dispose();
        if (closed != 1 || cursor.MoveNext() || (int)view.Current != x) return -3;
        var boxed = Boxed(x);
        if (!boxed.MoveNext() || (int)boxed.Current != x || !ReferenceEquals(boxed.Current, boxed.Current)) return -4;
        var sequence = Values(x);
        object value = sequence;
        if (value is not IEnumerable<int> || value is not IEnumerator<int> || value is not IDisposable) return -5;
        var first = sequence.GetEnumerator();
        var second = sequence.GetEnumerator();
        if (!ReferenceEquals(sequence, first) || ReferenceEquals(first, second)) return -6;
        if (!first.MoveNext() || !second.MoveNext() || !first.MoveNext()) return -7;
        if (first.MoveNext() || first.Current != x + 1 || second.Current != x) return -8;
        int total = 0;
        foreach (int v in (IEnumerable)sequence) total += v;
        foreach (int v in Objects(x)) total += v;
        if (total != 4 * x + 2) return -9;
        IEnumerator colors = Colors().GetEnumerator();
        if (!colors.MoveNext() || (Color)colors.Current != Color.Red) return -10;
        if (!colors.MoveNext() || colors.Current != null) return -11;
        if (!colors.MoveNext() || (Color)colors.Current != Color.Blue) return -12;
        return x + 107;
    }
}
