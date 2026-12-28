using System;
using System.Collections.Generic;
using SharpJs.Web;

[ESModule("probe.js")]
public static class Entry
{
    private interface ICell<T> { }

    private class Cell<T>(T value) : ICell<T>
    {
        public readonly T Value = value;
        public override int GetHashCode() => Value!.GetHashCode();
    }

    private sealed class Child<T>(T value) : Cell<T>(value)
    {
        public override int GetHashCode() => base.GetHashCode() + 10;
    }

    private sealed class Unused
    {
        public override int GetHashCode() => throw new InvalidOperationException();
    }

    public static int Run(int x)
    {
        var unused = new Child<Unused>(new Unused());
        var item = new Child<int>(x);
        if (unused.Value == null) return -10;
        if (EqualityComparer<Cell<int>>.Default.GetHashCode(item) != x + 10) return -11;
        return EqualityComparer<ICell<int>>.Default.GetHashCode(item);
    }
}
