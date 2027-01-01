using SharpJs.Web;
using System.Collections.Concurrent;

[Chunk("concurrent-keys.js")]
public static class ConcurrentKeys
{
    public static int Bag()
    {
        var bag = new ConcurrentBag<int>();
        if (bag.TryTake(out int empty) || empty != 0) return -1;
        bag.Add(1);
        bag.Add(2);
        using var cursor = bag.GetEnumerator();
        if (!bag.TryTake(out int value)) return -2;
        bag.Clear();
        bag.Add(9);
        int snapshot = 0;
        while (cursor.MoveNext()) snapshot = snapshot * 10 + cursor.Current;
        if (!bag.TryTake(out int last) || bag.TryTake(out value) || value != 0) return -3;
        return snapshot * 10 + last;
    }

    public static int Map(bool missing)
    {
        var map = new ConcurrentDictionary<(ushort, int), int>();
        var key = ((ushort)2, 3);
        if (!map.TryAdd(key, 7) || map.TryAdd(key, 8) || !map.TryGetValue(key, out int original)) return -1;
        using var cursor = map.GetEnumerator();
        if (!cursor.MoveNext() || cursor.Current.Value != original) return -2;
        if (!map.TryAdd(((ushort)1, 4), 9)) return -3;
        // ConcurrentDictionary permits concurrent writes without promising that a new key will be observed.
        while (cursor.MoveNext()) { }
        bool removed = map.TryRemove(missing ? ((ushort)1, 2) : key, out int value);
        map.Clear();
        if (map.TryGetValue(key, out int empty) || empty != 0) return -4;
        return (removed ? 100 : 0) + original * 10 + value;
    }
}
