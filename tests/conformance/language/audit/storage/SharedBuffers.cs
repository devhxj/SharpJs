using System;
using System.Buffers;
using SharpJs.Web;

[Chunk("probe.js")]
public static class Entry
{
    private record struct Cell(int Value);

    public static int Run(int x)
    {
        var pool = ArrayPool<char>.Shared;
        if (pool != ArrayPool<char>.Shared || ReferenceEquals(pool, ArrayPool<ushort>.Shared)) return -10;
        if (pool.Rent(0) != Array.Empty<char>()) return -11;
        try { pool.Rent(-1); return -12; }
        catch (ArgumentOutOfRangeException e) { if (e.ParamName != "minimumLength") return -13; }
        try { pool.Return(null); return -14; }
        catch (ArgumentNullException e) { if (e.ParamName != "array") return -15; }
        var invalid = new char[] { 'a' };
        try { pool.Return(invalid, true); return -16; }
        catch (ArgumentException e) { if (e.ParamName != "array" || invalid[0] != 0) return -17; }

        int count = x + 2;
        char[] first = pool.Rent(count);
        char[] second = pool.Rent(count);
        if (first == second || first.Length < count || second.Length < count) return -18;
        first[0] = 'x';
        first[first.Length - 1] = 'z';
        int size = first.Length;
        pool.Return(first, true);
        try
        {
            var again = pool.Rent(count);
            if (again[0] != 0 || again[again.Length - 1] != 0) return -19;
            pool.Return(again);
        }
        finally { pool.Return(second); }

        var structs = ArrayPool<Cell>.Shared;
        var cells = structs.Rent(2);
        cells[0] = new Cell(x + 2);
        structs.Return(cells, true);
        var cleared = structs.Rent(2);
        if (cleared[0].Value != 0) return -20;
        cleared[0].Value = 7;
        if (cleared[1].Value != 0) return -21;
        structs.Return(cleared);

        // 当前 Shared 实现在同一线程、同一档位紧接着再次租用时复用数组。
        // 先保留装箱对象，再要求清空，覆盖普通宿主投影会复制或拆箱的情况。
        var objects = ArrayPool<object>.Shared;
        object boxed = x;
        var values = objects.Rent(count);
        values[0] = boxed;
        objects.Return(values);
        var reused = objects.Rent(count);
        if (!ReferenceEquals(reused, values) || !ReferenceEquals(reused[0], boxed)) return -22;
        objects.Return(reused, true);
        var empty = objects.Rent(count);
        if (empty[0] != null) return -23;
        objects.Return(empty);
        return size;
    }
}
