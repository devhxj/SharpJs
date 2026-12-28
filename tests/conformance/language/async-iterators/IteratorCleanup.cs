using System;
using System.Collections.Generic;
using SharpJs.Web;

[ESModule("probe.js")]
public static class Entry
{
    private static int trace;

    private static int Next(int value)
    {
        trace = trace * 10 + value;
        return value;
    }

    private static void Mark(int value) => trace = trace * 10 + value;

    private static IEnumerable<int> Nested()
    {
        try
        {
            try
            {
                yield return Next(1);
                yield return Next(2);
            }
            finally
            {
                Next(3);
            }
            yield return Next(4);
        }
        finally
        {
            Next(5);
        }
    }

    private static IEnumerable<int> Sequential(int x)
    {
        // 两个独立清理方法在相同 IL 偏移调用同一个成员。
        try { yield return x; }
        finally
        {
            Mark(1);
        }
        try { yield return x; }
        finally
        {
            Mark(2);
        }
    }

    private static IEnumerable<int> Fault(int x)
    {
        try
        {
            yield return x;
            throw null!;
        }
        finally
        {
            Mark(6);
            trace += 1;
        }
    }

    public static int Run(int x)
    {
        trace = 0;
        var items = Nested();
        if (trace != 0) return -10;
        foreach (var n in items)
        {
            if (n != 1 || trace != 1) return -11;
            break;
        }
        if (trace != 135) return -12;
        trace = 0;
        int sum = 0;
        foreach (var n in items) sum += n;
        if (trace != 12345 || sum != 7) return -13;
        trace = 0;
        foreach (var n in Sequential(x)) break;
        if (trace != 1) return -14;
        trace = 0;
        foreach (var n in Sequential(x)) sum += n;
        if (trace != 12 || sum != 7 + 2 * x) return -15;
        trace = 0;
        try
        {
            foreach (var n in Fault(x)) sum += n;
            return -16;
        }
        catch (NullReferenceException)
        {
            if (trace != 7 || sum != 7 + 3 * x) return -17;
        }
        return x + 43;
    }
}
