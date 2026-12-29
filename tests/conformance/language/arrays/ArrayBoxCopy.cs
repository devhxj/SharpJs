using System;
using SharpJs.Web;

[ESModule("probe.js")]
public static class Entry
{
    private enum High : uint { Max = uint.MaxValue }
    private struct Cell(int n) { public int N = n; }

    public static int Run(int x)
    {
        object[] source = { x, null, x + 2 };
        var integers = new int?[3];
        Array.Copy(source, integers, 3);
        if (integers[0] != x || integers[1].HasValue || integers[2] != x + 2) return -10;
        var mixed = new object[3];
        Array.Copy(integers, mixed, 3);
        if (mixed[0] is not int value || value != x || mixed[1] != null || (int)mixed[2] != x + 2) return -11;

        var flags = new High?[2];
        Array.Copy(new object[] { High.Max, null }, flags, 2);
        if (flags[0] != High.Max || flags[1].HasValue) return -12;
        Array.Copy(flags, mixed, 2);
        if (mixed[0] is not High.Max || mixed[1] != null) return -13;
        try { Array.Copy(new object[] { uint.MaxValue }, flags, 1); return -14; }
        catch (InvalidCastException) { }
        try { Array.Copy(new object[] { null }, new High[1], 1); return -15; }
        catch (InvalidCastException) { }

        var partial = new int[] { 9, 8, 7 };
        try { Array.Copy(source, partial, 3); return -16; }
        catch (InvalidCastException) { }
        if (partial[0] != x || partial[1] != 8 || partial[2] != 7) return -17;
        try { Array.Copy(new object[] { 2L }, integers, 1); return -18; }
        catch (InvalidCastException) { }
        try { Array.Copy(integers, partial, 1); return -19; }
        catch (ArrayTypeMismatchException) { }

        var cells = new Cell[] { new(x) };
        Array.Copy(cells, mixed, 1);
        cells[0].N++;
        if (((Cell)mixed[0]).N != x) return -20;
        Array.Copy(mixed, cells, 1);
        cells[0].N += 2;
        if (((Cell)mixed[0]).N != x || cells[0].N != x + 2) return -21;
        return x + 94;
    }
}
