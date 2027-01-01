using SharpJs.Web;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Collections.ObjectModel;

[Chunk("key-operations.js")]
public static class KeyOperations
{
    public static string Links(int mode)
    {
        var list = new LinkedList<Slot>();
        var last = list.AddFirst(new Slot { Id = 5 });
        var first = list.AddFirst(new Slot { Id = 3 });
        if (list.First != first || list.Last != last || first.Next != last || last.Next != null) return "bad links";
        try
        {
            if (mode == 1) list.Remove(new LinkedListNode<Slot>(new Slot()));
            if (mode == 2) list.Remove((LinkedListNode<Slot>)null!);
            list.Remove(first);
            list.RemoveLast();
            if (mode == 3) list.RemoveLast();
        }
        catch (InvalidOperationException error) { return error.Message; }
        if (first.Next != null || first.List != null || last.List != null) return "still linked";
        var next = list.AddFirst(new Slot { Id = 9 });
        list.Clear();
        return list.Count + "/" + first.Value.Id + "/" + last.Value.Id + "/" + next.Value.Id + "/" + (next.List == null);
    }

    public static bool Empty() => ReadOnlyCollection<int>.Empty.Count == 0 &&
        ReferenceEquals(ReadOnlyCollection<int>.Empty, ReadOnlyCollection<int>.Empty) &&
        !ReferenceEquals(ReadOnlyCollection<int>.Empty, ReadOnlyCollection<string>.Empty) &&
        !ReferenceEquals(ReadOnlyCollection<int>.Empty, new ReadOnlyCollection<int>(Array.Empty<int>()));

    private struct Slot
    {
        public int Id;
    }

    public static int RefSlot()
    {
        var map = new Dictionary<string, Slot>(StringComparer.OrdinalIgnoreCase);
        ref var first = ref CollectionsMarshal.GetValueRefOrAddDefault(map, "Key", out bool found);
        if (found || first.Id != 0) return -1;
        var value = new Slot { Id = 2 };
        first = value;
        value.Id++;
        ref var next = ref CollectionsMarshal.GetValueRefOrAddDefault(map, "KEY", out found);
        if (!found || next.Id != 2) return -2;
        next.Id += 4;
        ref var last = ref CollectionsMarshal.GetValueRefOrNullRef(map, "key");
        if (Unsafe.IsNullRef(ref last) || !Unsafe.IsNullRef(ref CollectionsMarshal.GetValueRefOrNullRef(map, "miss"))) return -3;
        last.Id++;
        return first.Id * 100 + next.Id * 10 + map["Key"].Id;
    }

    public static string Copy(bool duplicate)
    {
        var input = new Dictionary<string, int> { ["A"] = 2, ["B"] = 8 };
        if (duplicate) input.Add("a", 3);
        var copy = new Dictionary<string, int>(input, StringComparer.OrdinalIgnoreCase);
        input["A"] = -30;
        if (copy.TryAdd("b", 10) || !copy.TryAdd("x", 9)) return "failed";
        string result = "";
        foreach (var (key, value) in copy)
            result += key + value;
        return result + "/" + copy.GetValueOrDefault("a") + "/" + copy.GetValueOrDefault("?");
    }

    public static int Remove(bool found)
    {
        var map = new Dictionary<string, int> { ["one"] = 4, ["two"] = 6 };
        int value = 100;
        bool removed = map.Remove(found ? "one" : "other", out value);
        if (!map.TryAdd("new", 2)) return -1;
        return (removed ? 1000 : 0) + value * 100 + map.Count * 10 + map["new"];
    }

    public static int Filter(bool removeFromCallback)
    {
        var set = new HashSet<int> { 1, 3, 4, 2 };
        int visited = 0;
        int count = set.RemoveWhere(item =>
        {
            visited++;
            if (removeFromCallback && item == 3) set.Remove(item);
            return item % 2 == 1;
        });
        IReadOnlySet<int> view = set;
        return count * 1000 + visited * 100 + (view.Contains(3) ? 0 : 10) + (view.Contains(2) ? 1 : 0);
    }
}
