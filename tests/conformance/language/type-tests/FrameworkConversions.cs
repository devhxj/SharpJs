using System;
using System.Collections.Generic;

[SharpJs.Web.Chunk("probe.js")]
public static class Entry
{
    public static int Run(int x)
    {
        object error = x < 0 ? new Exception[1] : new InvalidOperationException[1];
        object value = x < 0 ? "hi" : x == 0 ? (object)x : (long)x;
        object nested = x < 0 ? (object)new string[2][] : new int[2][];
        var score = 0;
        if (error is Exception[]) score |= 1;
        if (error is InvalidOperationException[]) score |= 2;
        if (value is ValueType) score |= 4;
        if (value is IComparable<int>) score |= 8;
        if (value is IEnumerable<char>) score |= 16;
        if (nested is Array[]) score |= 32;
        if (nested is IReadOnlyList<int>[]) score |= 64;
        if (nested is IReadOnlyList<object>[]) score |= 128;
        object[] items = new IComparable<int>[1];
        try { items[0] = value; }
        catch (ArrayTypeMismatchException) { score |= 256; }
        return score;
    }
}
