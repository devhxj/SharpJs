using System;
using SharpJs.Web;

public record struct Count(int X);

[ESModule("probe.js")]
public static class Entry
{
    private static void Assign(ref (Count? Item, int N) target, (Count? Item, int N) source)
        => target = source;

    private static bool CheckRest(int x)
    {
        var values = ValueTuple.Create(1, 2, 3, 4, 5, 6, 7, new Count(x));
        var copy = values;
        copy.Item8.X++;
        if (values.Item8.X != x || copy.Item8.X != x + 1) return false;
        ref Count last = ref values.Item8;
        values = (7, 6, 5, 4, 3, 2, 1, new Count(x + 2));
        return last.X == x + 2 && copy.Item8.X == x + 1;
    }

    public static int Run(int x)
    {
        Count? optional = new Count(x);
        var pair = (Item: optional, N: 12);
        // 可空字段持有自己的值。通过 ref 覆写元组不能改变先前保存的载荷。
        pair.Item = optional;
        var original = pair.Item;
        Assign(ref pair, (new Count(20), 42));
        if (original.Value.X != x || optional.Value.X != x || pair.N != 42) return -1;

        object box = new Count(x);
        var mixed = (Box: box, Item: new Count(x + 1), Link: new[] { x }, Optional: optional);
        var copy = mixed;
        copy.Item.X++;
        copy.Link[0]++;
        if (!ReferenceEquals(copy.Box, box) || !ReferenceEquals(copy.Link, mixed.Link) ||
            mixed.Link[0] != x + 1 || mixed.Item.X != x + 1 || copy.Item.X != x + 2) return -2;
        if (!CheckRest(x)) return -3;
        return original.Value.X + pair.Item.Value.X;
    }
}
