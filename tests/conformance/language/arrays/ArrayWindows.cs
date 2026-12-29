using System;
using SharpJs.Web;

[ESModule("probe.js")]
public static class Entry
{
    private class Parent { }
    private sealed class Child : Parent { }

    private static int Reject(Parent[] items)
    {
        int count = 0;
        try { Span<Parent> window = items; return window.Length; }
        catch (ArrayTypeMismatchException) { count++; }
        try { return new Span<Parent>(items).Length; }
        catch (ArrayTypeMismatchException) { count++; }
        try { return new Span<Parent>(items, -1, 2).Length; }
        catch (ArrayTypeMismatchException) { count++; }
        try { return items.AsSpan().Length; }
        catch (ArrayTypeMismatchException) { count++; }
        try { return items.AsSpan(3).Length; }
        catch (ArrayTypeMismatchException) { count++; }
        try { return items.AsSpan(0, 0).Length; }
        catch (ArrayTypeMismatchException) { count++; }
        try { return items.AsSpan(^5).Length; }
        catch (ArrayTypeMismatchException) { count++; }
        try { return items.AsSpan(0..5).Length; }
        catch (ArrayTypeMismatchException) { count++; }
        return count;
    }

    public static int Run(int x)
    {
        Parent[] items = new Child[] { new(), new() };
        if (Reject(items) != 8 || Reject(new Child[0]) != 8) return -10;
        var window = new ReadOnlySpan<Parent>(items);
        var copy = window.ToArray();
        if (copy is Child[] || copy[0] != items[0]) return -11;
        copy.AsSpan()[0] = new Parent();
        if (copy[0] == items[0] || new ReadOnlySpan<Parent>(items, 1, 1)[0] != items[1]) return -12;
        var numbers = new[] { x, x + 1, x + 2 };
        numbers.AsSpan(1)[0] += 3;
        numbers.AsSpan(^1)[0] += 5;
        numbers.AsSpan(1..^1)[0] += 7;
        if (numbers[1] != x + 11 || numbers[2] != x + 7) return -13;
        try { return numbers.AsSpan(1, 3).Length; }
        catch (ArgumentOutOfRangeException e) { if (e.ParamName != null) return -14; }
        try { return numbers.AsSpan(..5).Length; }
        catch (ArgumentOutOfRangeException e) { if (e.ParamName != "length") return -15; }
        int[] missing = null;
        if (!missing.AsSpan(0..0).IsEmpty || !missing.AsSpan(0).IsEmpty) return -16;
        try { return missing.AsSpan(^0).Length; }
        catch (ArgumentNullException e) { if (e.ParamName != "array") return -17; }
        try { return missing.AsSpan(..).Length; }
        catch (ArgumentNullException e) { if (e.ParamName != "array") return -18; }
        if ("abcd".AsSpan(^2).ToString() != "cd" || "abcdef".AsSpan(1..^2).ToString() != "bcd") return -19;
        string text = null;
        if (!text.AsSpan(0..0).IsEmpty) return -20;
        try { return text.AsSpan(^0).Length; }
        catch (ArgumentOutOfRangeException e) { if (e.ParamName != "startIndex") return -21; }
        try { return text.AsSpan(..).Length; }
        catch (ArgumentNullException e) { if (e.ParamName != "text") return -22; }
        try { return "abc".AsSpan(1, 9).Length; }
        catch (ArgumentOutOfRangeException e) { if (e.ParamName != "start") return -23; }
        return x + 100;
    }
}
