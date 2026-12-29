using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using SharpJs.Web;

[ESModule("probe.js")]
public static class Entry
{
    private sealed class Custom : IEnumerator
    {
        public int Calls;
        public object Current => Calls;
        public bool MoveNext() => false;
        public void Reset() => Calls++;
    }

    private static void Reset(IEnumerator cursor) => cursor.Reset();

    private static IEnumerator<int> Cursor(int x)
    {
        yield return x;
        yield return x + 1;
    }

    private static bool Restart(IEnumerable source, int expected)
    {
        var it = source.GetEnumerator();
        if (!it.MoveNext() || (int)it.Current != expected) return false;
        it.Reset();
        try { _ = it.Current; return false; }
        catch (InvalidOperationException) { }
        while (it.MoveNext()) { }
        it.Reset();
        return it.MoveNext() && (int)it.Current == expected;
    }

    private static bool Refused(IEnumerator<int> it, int expected)
    {
        if (!it.MoveNext()) return false;
        try { it.Reset(); return false; }
        catch (NotSupportedException e)
        {
            if (e.Message != new NotSupportedException().Message) return false;
        }
        return it.MoveNext() && it.Current == expected;
    }

    private static bool Invalidated(IEnumerable source, Action update)
    {
        var stale = source.GetEnumerator();
        if (!stale.MoveNext()) return false;
        update();
        try { stale.Reset(); return false; }
        catch (InvalidOperationException) { }
        try { stale.MoveNext(); return false; }
        catch (InvalidOperationException) { return true; }
    }

    public static int Run(int x)
    {
        var values = new[] { x, x + 1 };
        var list = new List<int>(values);
        if (!Restart(values, x) || !Restart(list, x) || !Restart(new HashSet<int>(values), x)) return -1;
        if (!Refused(Cursor(x), x + 1) || !Refused(values.Where(n => true).GetEnumerator(), x + 1)) return -2;
        if (!Invalidated(list, () => list.Add(42))) return -3;
        try { _ = new List<int>((IEnumerable<int>)null); return -4; }
        catch (ArgumentNullException e) { if (e.ParamName != "collection") return -5; }
        try { _ = Enumerable.ToList<int>(null); return -6; }
        catch (ArgumentNullException e) { if (e.ParamName != "source") return -7; }
        var set = new HashSet<int>(values);
        var map = new Dictionary<int, int> { [x] = 1 };
        if (!Invalidated(set, () => set.Add(x + 2)) || !Invalidated(map, () => map[x + 1] = 2)) return -8;
        var view = list.AsReadOnly();
        if (!Restart(view, x) || !Invalidated(view, () => list[0] = 56) || view[0] != 56) return -9;
        var custom = new Custom();
        Reset(custom);
        if (custom.Calls != 1) return -10;
        try { Reset(null); return -11; }
        catch (NullReferenceException) { }
        return x + 109;
    }
}
