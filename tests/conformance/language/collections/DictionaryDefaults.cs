using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using SharpJs.Web;

[ESModule("probe.js")]
public static class Entry
{
    private struct Cell
    {
        public int Number;
        public Cell() => throw new InvalidOperationException();
        public Cell(int number) => Number = number;
    }

    private enum Kind : long { Active = 7 }
    private delegate bool Lookup(int key, out Guid value);

    private static bool Find<T>(IDictionary<int, T> map, int key, out T value) =>
        map.TryGetValue(key, out value);

    private static bool CellStorage(int x)
    {
        var map = new Dictionary<int, Cell> { [1] = new Cell(3) };
        var item = new Cell(x);
        ref int field = ref item.Number;
        if (!Find(map, 1, out item) || field != 3) return false;
        field++;
        if (map[1].Number != 3 || Find(map, 0, out item) || field != 0) return false;
        var array = new[] { new Cell(4) };
        ref int element = ref array[0].Number;
        if (!map.TryGetValue(1, out array[0]) || element != 3) return false;
        element++;
        if (map[1].Number != 3 || map.TryGetValue(0, out array[0]) || element != 0) return false;

        var text = new Dictionary<string, Cell>();
        field = 17;
        try { text.TryGetValue(null!, out item); return false; }
        catch (ArgumentNullException ex) { return field == 17 && ex.ParamName == "key"; }
    }

    private static bool Views(int x)
    {
        var map = new Dictionary<int, int?> { [0] = null, [1] = x };
        var view = new ReadOnlyDictionary<int, int?>(map);
        IReadOnlyDictionary<int, int?> read = view;
        int? number = 12;
        if (!view.TryGetValue(0, out number) || number.HasValue) return false;
        if (!read.TryGetValue(1, out number) || number != x) return false;
        if (read.TryGetValue(2, out number) || number.HasValue) return false;
        number = x;
        if (view.TryGetValue(2, out number) || number.HasValue) return false;
        var decimals = new Dictionary<int, decimal>();
        decimal amount = 12m;
        if (Find(decimals, 2, out amount) || amount != 0m) return false;
        var pairs = new Dictionary<int, (Cell, Guid)>();
        var pair = (new Cell(x), Guid.NewGuid());
        if (pairs.TryGetValue(2, out pair) || pair.Item1.Number != 0 || pair.Item2 != Guid.Empty) return false;
        var kinds = new Dictionary<int, Kind>();
        var kind = Kind.Active;
        return !kinds.TryGetValue(2, out kind) && kind == 0;
    }

    private static int ThroughDelegate()
    {
        IDictionary<int, Guid> map = new Dictionary<int, Guid>();
        Lookup find = map.TryGetValue;
        var value = Guid.NewGuid();
        if (find(1, out value)) return -10;
        return value == Guid.Empty ? 1 : 0;
    }

    public static int Run(int x)
    {
        if (!CellStorage(x)) return -11;
        if (!Views(x)) return -12;
        if (ThroughDelegate() != 1) return -13;
        return x + 44;
    }
}
