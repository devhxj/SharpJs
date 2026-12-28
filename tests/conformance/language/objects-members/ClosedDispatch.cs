using System;
using SharpJs.Web;

public struct Cell<T>(int n)
{
    public static int Salt;
    public override int GetHashCode() => n + Salt;
}

public class Holder<T>(int n)
{
    public override int GetHashCode() => n + 3;
}

public sealed class Derived(int n) : Holder<string>(n)
{
    public override int GetHashCode() => base.GetHashCode() + 17;
}

[ESModule("probe.js")]
public static class Entry
{
    private static int Make<T>(int n) => ((object)new Cell<T>(n)).GetHashCode();
    private static int Box<T>(T t) => ((object)t).GetHashCode();
    private static Func<int> Capture<T>(T value) => ((object)value).GetHashCode;
    private static int Select<T>(T item, int n)
    {
        object value = n == 0 ? new Cell<int>(n) : (object)item;
        return value.GetHashCode();
    }

    public static int Exact(int n) => ((object)new Cell<int>(n)).GetHashCode();
    public static int Class(int n) => ((object)new Holder<string>(n)).GetHashCode();

    public static int Same(int n)
    {
        object value = n == 0 ? (object)new Cell<int>(n) : new Cell<int>(n + 1);
        return value.GetHashCode();
    }

    public static int Mixed(int n)
    {
        object value = n == 0 ? new Cell<int>(n) : new Cell<string>(n + 1);
        return value.GetHashCode();
    }

    public static int Maybe(int n)
    {
        Cell<int>? value = n >= 0 ? new Cell<int>(n) : null;
        return ((object)value)?.GetHashCode() ?? 2;
    }

    public static int Run(int x)
    {
        Cell<int>.Salt = 10;
        Cell<string>.Salt = 30;
        int expected = x + 10;
        if (Exact(x) != expected || Class(x) != x + 3) return -1;
        if (Make<int>(x) != expected || Make<string>(x) != x + 30) return -2;
        if (Same(x) != (x == 0 ? expected : expected + 1)) return -3;
        if (Mixed(x) != (x == 0 ? expected : x + 31)) return -4;
        if (Maybe(x) != (x < 0 ? 2 : expected)) return -5;
        if (Box(new Cell<int>(x)) != expected || Box(new Cell<string>(x)) != x + 30) return -6;
        // box !!T 对引用只保留同一个对象，不能按形参 Holder<string> 固定实现。
        Holder<string> holder = x < 0 ? new Holder<string>(x) : new Derived(x);
        if (Box(holder) != (x < 0 ? x + 3 : x + 20)) return -7;
        if (Select(new Cell<string>(x), x) != (x == 0 ? expected : x + 30)) return -8;
        object boxed = new Cell<string>(x);
        Func<int> callback = boxed.GetHashCode;
        if (callback != Capture(boxed) || callback() != x + 30 || Capture(holder)() != Box(holder)) return -9;
        return Mixed(x) + Maybe(x);
    }
}
