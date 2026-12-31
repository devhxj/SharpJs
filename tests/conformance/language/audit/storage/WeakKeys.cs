using System;
using System.Runtime.CompilerServices;
using SharpJs.Web;

[Chunk("probe.js")]
public static class Entry
{
    private sealed record Key(int Value);

    public static int Run(int x)
    {
        var table = new ConditionalWeakTable<object, object>();
        var key = new Key(x);
        var equal = new Key(x);
        object box = x;
        object otherBox = x;
        table.Add(key, box);
        if (!table.TryGetValue(key, out var value) || value != box) return -10;
        if (table.TryGetValue(equal, out value) || value != null) return -11;
        table.Add(equal, null);
        if (!table.TryGetValue(equal, out value) || value != null) return -12;
        try { table.Add(key, equal); return -13; }
        catch (ArgumentException) { }
        if (!table.TryGetValue(key, out value) || value != box) return -14;
        try { table.TryGetValue(null, out value); return -15; }
        catch (ArgumentNullException e) { if (e.ParamName != "key" || value != box) return -16; }
        if (!table.Remove(equal) || table.Remove(equal) || table.TryGetValue(equal, out _)) return -17;
        if (new ConditionalWeakTable<object, object>().TryGetValue(key, out _)) return -18;
        table.Add(box, key);
        if (table.TryGetValue(otherBox, out _) || !table.TryGetValue(box, out value) || value != key) return -19;
        try { ((ConditionalWeakTable<object, object>)null).Remove(null); return -20; }
        catch (NullReferenceException) { }
        object alias = table;
        if (alias is not ConditionalWeakTable<object, object> other || alias is ConditionalWeakTable<Key, object>) return -21;
        other.Clear();
        if (table.TryGetValue(key, out _) || table.Remove(box)) return -22;
        table.Add(table, key);
        if (!other.TryGetValue(table, out value) || value != key) return -23;
        try { table.Add(null, null); return -24; }
        catch (ArgumentNullException e) { if (e.ParamName != "key") return -25; }
        try { table.Remove(null); return -26; }
        catch (ArgumentNullException e) { if (e.ParamName != "key") return -27; }
        return x + 1;
    }
}
