using System;
using SharpJs.Web;

[ESModule("probe.js")]
public static class Entry
{
    private enum Code : uint { High = uint.MaxValue }
    private record struct Cell(int N);
    private class Base { }
    private sealed class Child : Base { }

    public static int Run(int x)
    {
        var codes = new Code?[] { null, Code.High, null };
        var part = codes[1..];
        var boxed = new object[2];
        Array.Copy(part, boxed, 2);
        if (boxed[0] is not Code.High || boxed[1] != null) return -10;
        Array.Copy(new object[] { null, Code.High }, part, 2);
        if (part[0].HasValue || part[1] != Code.High || codes[2].HasValue) return -11;
        var window = codes.AsSpan(1, 2).ToArray();
        Array.Copy(window, boxed, 2);
        if (boxed[0] is not Code.High || boxed[1] != null) return -12;
        var cells = new Cell[] { new(1), new(x) };
        var slice = cells[1..];
        slice[0].N++;
        if (cells[1].N != x || slice[0].N != x + 1) return -13;
        var kids = new Child[] { new(), new() };
        Base[] values = kids;
        object view = kids[1..];
        if (view is not Base[] || values[1..] is not Child[] copy || copy[0] != kids[1]) return -14;
        try { values[1..][0] = new Base(); return -15; }
        catch (ArrayTypeMismatchException) { }
        Base[] first = values[..0], second = values[..0];
        if (first is not Child[] || first == second || first == Array.Empty<Child>()) return -16;
        if (kids[..0] != Array.Empty<Child>()) return -17;
        var chars = "hi".AsSpan().ToArray();
        Array.Copy(chars, boxed, 2);
        if (boxed[0] is not char c || c != 'h') return -18;
        return x + 101;
    }
}
