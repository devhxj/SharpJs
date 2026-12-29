using System;
using System.Collections.Generic;
using System.Linq;
using SharpJs.Web;

[ESModule("probe.js")]
public static class Entry
{
    private static int trace;
    private static void Mark() => trace++;

    private static IEnumerable<int> Empty(int x)
    {
        try
        {
            trace += x;
            if (x < 0) throw new InvalidOperationException();
            yield break;
        }
        finally
        {
            trace += 4;
        }
    }

    private static IEnumerable<int> Sequential(int x)
    {
        try { yield return x; }
        finally
        {
            Mark();
        }
        try { yield return x + 1; }
        finally
        {
            Mark();
        }
    }

    private static IEnumerable<int> Nested(int x)
    {
        try { yield return x; }
        finally
        {
            try { trace += 2; }
            finally { trace += 3; }
        }
    }

    private static IEnumerable<int> Deep(int x)
    {
        try
        {
            try
            {
                try { yield return x; }
                finally { Mark(); }
            }
            finally { Mark(); }
        }
        finally { Mark(); }
    }

    private static IEnumerable<int> Branches(int x)
    {
        if (x > 0)
        {
            try { yield return x; }
            finally { Mark(); }
        }
        else
        {
            try { yield return -x; }
            finally { Mark(); }
        }
    }

    private static IEnumerable<int> Joined(int x)
    {
        try
        {
            try { yield return x; }
            finally { Mark(); }
            try { yield return x + 1; }
            finally { Mark(); }
        }
        finally { Mark(); }
    }

    public static int Run(int x)
    {
        trace = 0;
        var empty = Empty(x);
        empty.GetEnumerator().Dispose();
        if (trace != 0) return -1;
        try
        {
            if (empty.Count() != 0 || x < 0) return -2;
        }
        catch (InvalidOperationException)
        {
            if (x >= 0) return -3;
        }
        if (trace != x + 4) return -4;
        trace = 0;
        var cursor = Sequential(x).GetEnumerator();
        if (!cursor.MoveNext() || trace != 0) return -5;
        if (!cursor.MoveNext() || trace != 1) return -6;
        cursor.Dispose();
        if (trace != 2) return -7;
        if (Nested(x).First() != x || trace != 7) return -8;
        trace = 0;
        if (Deep(x).First() != x || trace != 3) return -9;
        if (Branches(x).Single() != (x > 0 ? x : -x) || trace != 4) return -10;
        if (Joined(x).First() != x || trace != 6) return -11;
        if (Joined(x).Sum() != 2 * x + 1 || trace != 9) return -12;
        return x + 108;
    }
}
