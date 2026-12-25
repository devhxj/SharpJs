using System;

[SharpJs.Web.ESModule("probe.js")]
public static class Entry
{
    private sealed class Cell { public int Value; }

    public static int Run(int x)
    {
        var item = new Cell { Value = x };
        var cells = new Cell[4];
        Span<Cell> window = cells;
        window.Fill(item);
        cells[1] = new Cell { Value = 11 };
        window[1..].CopyTo(window);
        cells[1].Value++;
        return cells[0].Value + cells[2].Value * 10 + item.Value;
    }
}
