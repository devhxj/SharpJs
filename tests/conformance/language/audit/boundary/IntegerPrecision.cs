using System;
using SharpJs.Web;

[Chunk("probe.js")]
public static class Entry
{
    private enum Index { None, First }

    private static string Change(ref int value)
    {
        value += 129;
        return "X4";
    }

    private static string Dynamic(int value, string spec)
    {
        try { return value.ToString(spec); }
        catch (FormatException) { return "bad integer"; }
    }

    private static string EnumText(Index value, string spec)
    {
        try { return value.ToString(spec); }
        catch (FormatException) { return "bad enum"; }
    }

    public static string[] Run(int x)
    {
        int value = x;
        var changed = value.ToString(Change(ref value));
        int n = x switch { 0 => int.MinValue, 1 => 995, 2 => 125, 3 => -245, _ => x };
        return [
            changed, value.ToString("X4"), Dynamic(n, "D6"), Dynamic(n, "F"), Dynamic(n, "f0"),
            Dynamic(n, "E"), Dynamic(n, "e1"), Dynamic(n, "G2"), Dynamic(n, "g3"),
            Dynamic(n, "G0"), Dynamic(n, "X0008"), Dynamic(n, "Z"), Dynamic(n, "D1000000000"),
            EnumText((Index)x, "B"), EnumText((Index)x, "X2"),
            $"{n,8:D5}|{n,10:E1}|{n:g2}|{n:F2}"
        ];
    }
}
