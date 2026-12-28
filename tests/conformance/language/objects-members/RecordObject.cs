using System.Text;
using SharpJs.Web;

public record Item(string Name, int Number);
public readonly record struct Cell(int Value)
{
    public override int GetHashCode() => Value * 3;
}

[ESModule("probe.js")]
public static class Entry
{
    public static int Run(int x)
    {
        object first = new Item("A", x);
        object second = new Item("A", x);
        if (!first.Equals(second) || !object.Equals(first, second) || first.Equals(new Item("B", x))) return 1;
        if (first.Equals(null) || !((object)x).Equals(x) || ((object)x).Equals((long)x)) return 2;
        if (first.GetHashCode() != second.GetHashCode()) return 5;
        object plain = new object();
        if (plain.Equals(new object()) || plain.GetHashCode() != plain.GetHashCode()) return 6;
        if (first.GetType() != typeof(Item) || ((object)x).GetHashCode() != x) return 7;
        var cell = new Cell(x);
        if (cell.GetHashCode() != x * 3 || ((object)cell).GetHashCode() != x * 3 ||
            !cell.Equals((object)new Cell(x)) || !((object)cell).Equals(new Cell(x))) return 8;
        object tuple = (x, "a");
        if (!tuple.Equals((x, "a")) || tuple.Equals((x, "b")) ||
            tuple.GetHashCode() != (x, "a").GetHashCode()) return 9;
        var output = new StringBuilder().Append((object)null).Append(first);
        return output.ToString() == $"Item {{ Name = A, Number = {x} }}" &&
            first.ToString() == output.ToString() ? x : 4;
    }
}
