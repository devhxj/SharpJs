using System;

[SharpJs.Web.ESModule("probe.js")]
public static class Entry
{
    private struct Cell { public int Value; }

    public static int Run(int x)
    {
        var cells = new Cell[4];
        Span<Cell> window = cells;
        window.Fill(new Cell { Value = x });
        cells[0].Value += 2;
        window[..3].CopyTo(window[1..]);
        cells[0].Value += 5;
        int trace = cells[0].Value * 100 + cells[1].Value * 10 + cells[2].Value;
        ReadOnlySpan<Cell> read = cells;
        if (read.TryCopyTo(window[1..])) return -1;
        try { read.CopyTo(window[..1]); }
        catch (ArgumentException) { trace += cells[0].Value; }
        return trace + (default(Span<Cell>).TryCopyTo(default) ? 1 : 0);
    }
}
