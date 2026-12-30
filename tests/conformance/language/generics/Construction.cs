using System;
using System.Collections.Generic;
using System.Reflection;

[SharpJs.Web.Chunk("probe.js")]
public static class Entry
{
    private struct Value { public int N; public Value() { N = ++count; } }
    private struct Zero { public int N; public Zero(int n) { N = n; } }
    private sealed class Private { private Private() { count--; } }
    private abstract class Abstract { public Abstract() { count--; } }
    private sealed class Broken { public Broken() => throw new InvalidOperationException(); }
    private class Base { public virtual int Read() => -1; }
    private sealed class Box<T> : Base
    {
        private readonly int n;
        public Box() { n = ++count; }
        public override int Read() => n;
    }
    private static int count;
    private static T New<T>() where T : new() => new T();
    private static bool Missing<T>()
    {
        try { Activator.CreateInstance<T>(); return false; }
        catch (MissingMethodException) { return true; }
    }

    public static int Run(int x)
    {
        count = 0;
        if (!Missing<Private>() || !Missing<Abstract>() || !Missing<string>() || !Missing<int[]>()) return -10;
        if (Activator.CreateInstance<int?>() != null || New<int>() != 0 || New<Zero>().N != 0) return -11;
        if (New<Value>().N != 1 || default(Value).N != 0) return -12;
        Base a = New<Box<int>>();
        Func<Box<int>> create = Activator.CreateInstance<Box<int>>;
        Base b = create();
        if (a.Read() != 2 || b.Read() != 3 || count != 3 || ReferenceEquals(a, b)) return -13;
        if (ReferenceEquals(New<object>(), New<object>())) return -14;
        if (New<List<int>>().Count != 0 || New<decimal>() != 0m) return -15;
        try { New<Broken>(); return -16; }
        catch (TargetInvocationException error) { if (error.InnerException is not InvalidOperationException) return -17; }
        return 20 + x + count;
    }
}
