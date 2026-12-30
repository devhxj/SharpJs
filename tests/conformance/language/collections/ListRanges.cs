using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;

[SharpJs.Web.Chunk("probe.js")]
public static class Entry
{
    private static int trace;

    private static IEnumerable<int> Fail(int x)
    {
        try
        {
            yield return x + 1;
            throw new InvalidOperationException();
        }
        finally { trace++; }
    }

    public static int Run(int x)
    {
        trace = 0;
        try { _ = new List<int>(-1); return -1; }
        catch (ArgumentOutOfRangeException ex) { if (ex.ParamName != "capacity") return -2; }
        var list = new List<int>(4) { x, 2 };
        list.AddRange(list);
        if (list.Count != 4 || list[2] != x) return -3;
        try { list.AddRange(Fail(x)); return -4; }
        catch (InvalidOperationException) { if (trace != 1 || list.Count != 5 || list[4] != x + 1) return -5; }
        try { list.AddRange(null); return -6; }
        catch (ArgumentNullException e) { if (e.ParamName != "collection") return -7; }
        var cursor = list.GetEnumerator();
        CollectionsMarshal.AsSpan(list)[0] = 18;
        if (!cursor.MoveNext() || cursor.Current != 18) return -8;
        CollectionsMarshal.SetCount(list, 2);
        try { cursor.MoveNext(); return -9; } catch (InvalidOperationException) { }
        if (!CollectionsMarshal.AsSpan<int>(null).IsEmpty) return -10;
        CollectionsMarshal.SetCount(list, 3);
        CollectionsMarshal.AsSpan(list)[2] = x;
        List<int> copy = [.. list, x, .. list];
        return copy.Count * 10 + copy[2] + copy[6];
    }
}
