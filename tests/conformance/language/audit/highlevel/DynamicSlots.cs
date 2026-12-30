using Microsoft.CSharp.RuntimeBinder;

class BaseCell
{
    public int Count = 1;
    public virtual int Read(string key) => 7;
}

class Cell<T> : BaseCell
{
    public new int Count;
    public Cell(string key) { Count = 3; }
    public Cell(int x) { Count = x; }
    public override int Read(string key) => 2;
    public int Read(bool value) => value ? 3 : 4;
    public int Read(int value) => 5;
    public int Read<U>(U value) => 6;
    public int Read__Suffix(int value) => 8;
    public int this[string key] { get => Count; set => Count = value; }
    public int this[int key] { get => Count * 2; set => Count = value; }
}

[SharpJs.Web.Chunk("probe.js")]
public static class Entry
{
    private static int Observe<T>(dynamic x, T value)
    {
        var cell = new Cell<T>(x);
        dynamic view = cell;
        view["n"] += 3;
        view.Count++;
        int result = view[0] + ((BaseCell)cell).Count;
        result = result * 31 + view.Read(value);
        result = result * 37 + view.Read<T>(value);
        return result * 41 + view.Read(x);
    }

    public static int Run(int x)
    {
        int value = Observe(x, x > 0);
        value = value * 43 + Observe("s", x);
        dynamic cell = new Cell<int>(x);
        int suffix = cell.Read__Suffix(x);
        try { return cell.Unknown(x); }
        catch (RuntimeBinderException) { return value + suffix; }
    }
}
