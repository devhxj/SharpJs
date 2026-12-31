using System;
using SharpJs.Web;

[Chunk("probe.js")]
public static class Entry
{
    private record struct Cell(int Value);
    private sealed class Holder { public object[] Items; }

    public static int Run(int x)
    {
        int[] numbers = null;
        Array.Resize(ref numbers, 0);
        if (numbers == null || numbers == Array.Empty<int>() || numbers.Length != 0) return -1;
        Array.Resize(ref numbers, 3);
        numbers[0] = x;
        numbers[1] = 9;
        var old = numbers;
        Array.Resize(ref numbers, 3);
        if (old != numbers) return -2;
        Array.Resize(ref numbers, 1);
        if (numbers.Length != 1 || numbers[0] != x || old.Length != 3 || old[1] != 9) return -3;
        try { Array.Resize(ref numbers, -1); return -4; }
        catch (ArgumentOutOfRangeException e) { if (e.ParamName != "newSize" || numbers.Length != 1) return -5; }

        var original = new Cell[] { new(x) };
        var cells = original;
        Array.Resize(ref cells, 3);
        cells[0].Value++;
        cells[1].Value = 5;
        if (original[0].Value != x || cells[2].Value != 0) return -6;

        var item = new Holder();
        var holder = new Holder { Items = new Holder[] { item } };
        var alias = holder.Items;
        Array.Resize(ref holder.Items, 1);
        if (holder.Items != alias) return -7;
        Array.Resize(ref holder.Items, 2);
        if (holder.Items == alias || holder.Items[0] != item || holder.Items[1] != null) return -8;
        holder.Items[1] = new object();
        if (alias.Length != 1 || alias[0] != item) return -9;
        return cells[0].Value + numbers[0];
    }
}
