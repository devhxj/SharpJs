using System;
using System.Collections.Generic;
using System.Linq;
using SharpJs.Web;

[ESModule("probe.js")]
public static class Entry
{
    private record struct Cell(int N);
    private record Item(int N);

    private static IEnumerable<T> Rows<T>(T value)
    {
        var first = value;
        yield return value;
        yield return first;
        yield return default;
    }

    private static IEnumerable<T> Values<T, U>(U ignored, T value)
    {
        var list = new List<T> { value };
        yield return list[0];
        list.Add(value);
        yield return list[1];
    }

    private static IEnumerable<T> Elements<T>(T[] items)
    {
        foreach (var item in items) yield return item;
    }

    public static int Run(int x)
    {
        var cells = Rows(new Cell(x)).ToArray();
        var item = new Item(x);
        var refs = Rows(item).ToArray();
        var ints = Rows(x).ToArray();
        cells[0].N++;
        if (cells[1].N != x || cells[2].N != 0) return -10;
        if (!ReferenceEquals(refs[0], item) || !ReferenceEquals(refs[1], item) || refs[2] != null) return -11;
        if (ints[0] != x || ints[1] != x || ints[2] != 0) return -12;
        var items = Values("a", new Cell(x)).ToArray();
        items[0].N++;
        if (items[1].N != x || Values(new Cell(x), x + 1).Sum() != 2 * (x + 1)) return -13;
        var copy = Elements(items).ToArray();
        copy[0].N++;
        if (items[0].N != x + 1 || copy[0].N != x + 2 || Elements(ints).Sum() != x * 2) return -14;
        if (!ReferenceEquals(Elements(refs).First(), item)) return -15;
        // 具体集合的 foreach 不能迫使上面的纯查询生成托管游标。
        int sum = 0;
        foreach (int value in new List<int>(ints)) sum += value;
        if (sum != 2 * x) return -16;
        return x + 104;
    }
}
