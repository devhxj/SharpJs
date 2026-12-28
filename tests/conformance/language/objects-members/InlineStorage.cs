using System;
using System.Runtime.CompilerServices;
using SharpJs.Web;

[InlineArray(2)]
public struct Buffer<T>
{
    private T first;
}

public struct Cell
{
    public int Value;
}

public struct Container
{
    public Buffer<Cell> Cells;
    public Buffer<int[]> Links;
}

[ESModule("probe.js")]
public static class Entry
{
    private static Buffer<Cell> shared;

    private static void Replace(ref Buffer<Cell> target, int n)
    {
        Buffer<Cell> next = default;
        next[0].Value = n;
        target = next;
        next[0].Value = 1;
    }

    private static int EditCopy(Buffer<Cell> value)
    {
        value[0].Value++;
        return value[0].Value;
    }

    private static int Shift(ref Span<int> view)
    {
        view = view.Slice(1);
        return 0;
    }

    private static bool CheckWindow(int x)
    {
        int[] values = [x, x + 3, x + 7];
        Span<int> view = values;
        // 索引的求值会把接收者移到另一个窗口。读取和写入都必须使用新窗口。
        if (view[Shift(ref view)] != x + 3) return false;
        view[Shift(ref view)] = 23;
        return values[0] == x && values[1] == x + 3 && values[2] == 23 && view.Length == 1;
    }

    public static int Run(int x)
    {
        Buffer<Cell> buffer = default;
        Span<Cell> span = buffer;
        ref Cell first = ref buffer[0];
        Replace(ref buffer, x + 12);
        if (first.Value != x + 12 || span[0].Value != x + 12) return -1;
        buffer = default;
        if (first.Value != 0 || span[0].Value != 0) return -2;
        Buffer<Cell> next = default;
        next[0].Value = x + 30;
        buffer = next;
        next[0].Value = 9;
        if (first.Value != x + 30 || span[0].Value != x + 30) return -3;
        if (EditCopy(buffer) != x + 31 || buffer[0].Value != x + 30) return -4;

        Container original = default;
        original.Cells[1].Value = x + 4;
        original.Links[0] = new[] { x };
        var copy = original;
        copy.Cells[1].Value++;
        copy.Links[0][0]++;
        copy.Links[1] = new[] { 1 };
        if (original.Cells[1].Value != x + 4 || original.Links[0][0] != x + 1 || original.Links[1] != null) return -5;
        ref Cell nested = ref original.Cells[1];
        original = copy;
        if (nested.Value != x + 5) return -6;

        var rows = new Buffer<Cell>[2];
        Span<Cell> row = rows[1];
        rows[1] = original.Cells;
        rows[1][1].Value++;
        if (row[1].Value != x + 6 || original.Cells[1].Value != x + 5 || rows[0][1].Value != 0) return -7;
        ref Cell last = ref shared[1];
        shared = rows[1];
        rows[1] = default;
        if (last.Value != x + 6 || row[1].Value != 0) return -8;
        if (!CheckWindow(x)) return -9;
        return first.Value + last.Value;
    }
}
