using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using SharpJs.Web;

[Chunk("probe.js")]
public static class Entry
{
    private sealed class Value<T>
    {
        public static int Count;
        public int Id = ++Count;
    }

    private sealed class Broken { public Broken() => throw new InvalidOperationException(); }
    private sealed class Missing { public Missing(int x) { } }

    public static int Run(int x)
    {
        var table = new ConditionalWeakTable<object, object>();
        object key = x;
        var other = new object();
        int calls = 0;
        object Supply(object k) { calls++; return k; }
        if (table.GetValue(key, Supply) != key || table.GetValue(key, Supply) != key || calls != 1) return -10;
        try { table.GetValue(key, null); return -11; }
        catch (ArgumentNullException e) { if (e.ParamName != "createValueCallback") return -12; }
        try { table.GetValue(null, null); return -13; }
        catch (ArgumentNullException e) { if (e.ParamName != "createValueCallback") return -14; }
        try { table.GetValue(other, _ => throw new InvalidOperationException()); return -15; }
        catch (InvalidOperationException) { if (table.TryGetValue(other, out _)) return -16; }
        var result = table.GetValue(other, k =>
        {
            table.Clear();
            table.Add(k, null);
            return key;
        });
        if (result != null || table.GetValue(other, Supply) != null || calls != 1 || table.Remove(key)) return -17;
        var values = new ConditionalWeakTable<object, Value<int>>();
        Value<int>.Count = 0;
        var item = values.GetOrCreateValue(key);
        if (item.Id != 1 || item != values.GetOrCreateValue(key) || values.GetOrCreateValue(other).Id != 2) return -18;
        var missing = new ConditionalWeakTable<object, Missing>();
        missing.Add(key, new Missing(x));
        if (missing.GetOrCreateValue(key) == null) return -19;
        try { missing.GetOrCreateValue(other); return -20; }
        catch (MissingMethodException) { }
        var broken = new ConditionalWeakTable<object, Broken>();
        try { broken.GetOrCreateValue(key); return -21; }
        catch (TargetInvocationException e) { if (e.InnerException is not InvalidOperationException) return -22; }
        return x + Value<int>.Count;
    }
}
