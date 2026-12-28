using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using SharpJs.Web;

// BCL collection interfaces over native carriers (List<T>, T[], Dictionary<K,V>, HashSet<T>),
// over read-only views, and over user implementations, including calls where both kinds reach
// the same call site. Expected failures are caught in-method: matching the catch clause proves
// the exception type, so no resource-string text is compared.
[ESModule("interfaces.js")]
public static class Interfaces
{
    // ---- IEnumerable<T> / IEnumerable ----

    public static int EnumerableSum(IEnumerable<int> source)
    {
        var sum = 0;
        foreach (var item in source) sum += item;
        return sum;
    }

    public static int EnumerableOverList() => EnumerableSum(new List<int> { 1, 2, 3 });

    public static int EnumerableOverArray() => EnumerableSum(new[] { 10, 20, 30 });

    public static int EnumerableOverUser() => EnumerableSum(new UserSeq(4));

    public static int EnumerableOverReadOnlyCollection() => EnumerableSum(new ReadOnlyCollection<int>(new[] { 2, 4, 6 }));

    public static int EnumerableOverHashSet() => EnumerableSum(new HashSet<int> { 7, 8 });

    // An explicit enumerator instead of a foreach loop. Both compile to the same four calls.
    public static int EnumerableExplicitEnumerator()
    {
        IEnumerable<int> source = new List<int> { 5, 6, 7 };
        using var iterator = source.GetEnumerator();
        var digits = 0;
        while (iterator.MoveNext()) digits = digits * 10 + iterator.Current;
        return digits;
    }

    // Non-generic IEnumerable: GetEnumerator returns IEnumerator and Current is object.
    public static int EnumerableNonGenericFirst()
    {
        IEnumerable source = new List<int> { 42, 1 };
        return (int)FirstObject(source)!;
    }

    public static object? FirstObject(IEnumerable source)
    {
        foreach (object? item in source) return item;
        return null;
    }

    public static int NonGenericLoop(int mode)
    {
        var cursor = new ClosingCursor();
        IEnumerable source = mode switch
        {
            0 => new List<int> { 3, 4 },
            1 => new PlainCursor(),
            _ => cursor
        };
        var sum = 0;
        try
        {
            foreach (object item in source)
            {
                sum += (int)item;
                if (mode == 3) break;
                if (mode == 4) throw new InvalidOperationException();
            }
        }
        catch (InvalidOperationException) { sum += 10; }
        return sum + 100 * cursor.Closes;
    }

    // ---- ICollection<T> ----

    public static int CaptureAdd(int kind)
    {
        ICollection<int> source = kind switch
        {
            0 => new List<int>(),
            1 => new UserBag(),
            2 => new ExplicitBag(),
            _ => null!
        };
        Action<int> add;
        try { add = source.Add; }
        catch (NullReferenceException) { return -1; }
        add(3);
        add(4);
        return source.Count;
    }

    public static int CollectionOverList()
    {
        ICollection<int> c = new List<int> { 1, 2 };
        c.Add(3);
        var copy = new int[c.Count];
        c.CopyTo(copy, 0);
        var removed = c.Remove(1);
        c.Clear();
        return (removed ? 1000 : 0) + copy[2] * 100 + c.Count * 10 + (c.IsReadOnly ? 5 : 0) + (c.Contains(3) ? 1 : 0);
    }

    public static string CollectionOverArray()
    {
        ICollection<int> c = new[] { 1, 2, 3 };
        var readOnly = c.IsReadOnly;
        try
        {
            c.Add(4);
            return "added";
        }
        catch (NotSupportedException)
        {
            return $"NSE:{readOnly}:{c.Count}";
        }
    }

    public static string CollectionContainsOverArray()
    {
        ICollection<int> c = new[] { 1, 2, 3 };
        try
        {
            return $"contains:{(c.Contains(2) ? 1 : 0)}:{(c.Contains(9) ? 1 : 0)}";
        }
        catch (NotSupportedException)
        {
            return "NSE";
        }
    }

    public static string CollectionOverReadOnlyCollection()
    {
        ICollection<int> c = new ReadOnlyCollection<int>(new[] { 1, 2, 3 });
        var readOnly = c.IsReadOnly;
        try
        {
            c.Add(4);
            return "added";
        }
        catch (NotSupportedException)
        {
            return $"NSE:{readOnly}:{c.Count}";
        }
    }

    public static int CollectionOverUser()
    {
        ICollection<int> c = new UserBag();
        c.Add(3);
        c.Add(4);
        var copy = new int[2];
        c.CopyTo(copy, 0);
        return (c.Contains(4) ? 1000 : 0) + (c.Remove(3) ? 100 : 0) + c.Count * 10 + (c.IsReadOnly ? 5 : 0) + copy[1];
    }

    // An explicit interface implementation is private in CIL (MethodImpl), invisible to a source-level model.
    public static int CollectionOverExplicitUser()
    {
        ICollection<int> c = new ExplicitBag();
        c.Add(20);
        c.Add(3);
        return (c.Contains(23) ? 1000 : 0) + c.Count * 10 + (c.IsReadOnly ? 5 : 0) + (c.Remove(23) ? 1 : 0);
    }

    // ---- IList<T> ----

    public static int ListOverList()
    {
        IList<int> l = new List<int> { 1, 2, 3 };
        l[1] = 20;
        l.Insert(0, 9);
        l.RemoveAt(3);
        return l.Count * 1000 + l[0] * 100 + l[1] * 10 + l.IndexOf(3);
    }

    public static int ListOverArray()
    {
        IList<int> l = new[] { 1, 2, 3 };
        l[1] = 20;
        return l.Count * 1000 + l[1] * 10 + l.IndexOf(3) + (l.IsReadOnly ? 5 : 0);
    }

    public static string ListSetOnArrayThrows()
    {
        IList<int> l = new[] { 1, 2, 3 };
        try
        {
            l.Insert(0, 9);
            return "inserted";
        }
        catch (NotSupportedException)
        {
            return $"NSE:{l.Count}";
        }
    }

    public static string ListSetOnReadOnlyCollectionThrows()
    {
        IList<int> l = new ReadOnlyCollection<int>(new[] { 1, 2, 3 });
        try
        {
            l[0] = 9;
            return "set";
        }
        catch (NotSupportedException)
        {
            return $"NSE:{l[0]}:{l.Count}:{(l.IsReadOnly ? "ro" : "rw")}";
        }
    }

    public static int ListOverUser()
    {
        IList<int> l = new UserList();
        l.Add(6);
        l[0] = 2;
        l.Add(5);
        return l.Count * 1000 + l[0] * 10 + l.IndexOf(5) + (l.IsReadOnly ? 5 : 0);
    }

    // ---- IReadOnlyCollection<T> / IReadOnlyList<T> ----

    public static int ReadOnlyListOverList() => ReadOnlyTotal(new List<int> { 1, 2, 3 });

    public static int ReadOnlyListOverArray() => ReadOnlyTotal(new[] { 4, 5, 6 });

    public static int ReadOnlyListOverUser() => ReadOnlyTotal(new UserList().Fill(7, 8));

    private static int ReadOnlyTotal(IReadOnlyList<int> l) => l.Count * 100 + l[0] * 10 + l[l.Count - 1];

    // ReadOnlyCollection<T> itself: the read-only wrapper over a carrier, including CopyTo into a fresh array.
    public static int ReadOnlyCollectionMembers()
    {
        var ro = new ReadOnlyCollection<int>(new[] { 4, 5, 6 });
        var copy = new int[3];
        ro.CopyTo(copy, 0);
        return ro.Count * 1000 + ro[1] * 100 + (ro.Contains(5) ? 10 : 0) + copy[2];
    }

    // ---- IDictionary<TKey, TValue> / IReadOnlyDictionary<TKey, TValue> ----

    public static int DictionaryOverDictionary()
    {
        IDictionary<string, int> d = new Dictionary<string, int> { ["a"] = 1 };
        d.Add("b", 2);
        d["c"] = 3;
        return d.Count * 1000 + d["b"] * 100 + (d.ContainsKey("a") ? 50 : 0) + (d.TryGetValue("c", out var c) ? c : 0)
            + (d.Remove("a") ? 1 : 0) + (d.TryGetValue("a", out _) ? 1 : 0);
    }

    public static int ReadOnlyDictionaryOverDictionary()
    {
        IReadOnlyDictionary<string, int> d = new Dictionary<string, int> { ["k"] = 7, ["m"] = 8 };
        return d.Count * 100 + (d.TryGetValue("m", out var m) ? m : 0) + (d.ContainsKey("k") ? d["k"] : 0);
    }

    public static string ReadOnlyDictionaryType()
    {
        var inner = new Dictionary<string, int> { ["k"] = 7 };
        IReadOnlyDictionary<string, int> ro = new ReadOnlyDictionary<string, int>(inner);
        IDictionary<string, int> d = new ReadOnlyDictionary<string, int>(inner);
        try
        {
            d["x"] = 1;
            return $"set:{ro["k"]}";
        }
        catch (NotSupportedException)
        {
            return $"NSE:{ro["k"]}:{ro.Count}:{d.Count}";
        }
    }

    // ReadOnlyDictionary<K, V> itself, not through IDictionary.
    public static int ReadOnlyDictionaryMembers()
    {
        var inner = new Dictionary<string, int> { ["k"] = 7, ["m"] = 8 };
        var ro = new ReadOnlyDictionary<string, int>(inner);
        return ro.Count * 100 + (ro.TryGetValue("m", out var m) ? m : 0) + (ro.ContainsKey("k") ? ro["k"] : 0);
    }

    // ---- ISet<T> ----

    public static int SetOverHashSet()
    {
        ISet<int> s = new HashSet<int> { 1, 2 };
        var added = s.Add(3);
        var again = s.Add(3);
        var removed = s.Remove(1);
        return (added ? 1000 : 0) + (again ? 500 : 0) + (removed ? 100 : 0) + s.Count * 10 + (s.Contains(2) ? 1 : 0);
    }

    // ---- Mixed polymorphism: native carriers and user implementations reach the same call site ----

    public static int MixedCollectionOneCallSite()
    {
        // List<T> carries a native Array; UserBag is a user class with its own Add/Count.
        return DescribeCollection(new List<int> { 1, 2 }) + DescribeCollection(new UserBag()) + DescribeCollection(new ExplicitBag());
    }

    private static int DescribeCollection(ICollection<int> c)
    {
        var before = c.Count;
        c.Add(7);
        return before * 100 + (c.Count - before) * 10 + (c.IsReadOnly ? 1 : 0);
    }

    public static int MixedEnumerableOneCallSite() =>
        EnumerableSum(new List<int> { 1, 2, 3 }) + EnumerableSum(new[] { 20 }) + EnumerableSum(new UserSeq(5));

    // One generic method, three instantiations over three different interface representations.
    public static int GenericCountOverMixed() =>
        CountOf(new List<int> { 1, 2 }) * 100 + CountOf(new[] { 1, 2, 3 }) * 10 + CountOf(new UserBag());

    private static int CountOf<T>(ICollection<T> c) => c.Count;
}

internal class PlainCursor : IEnumerable, IEnumerator
{
    private int _index;
    public IEnumerator GetEnumerator() => this;
    public object Current => _index;
    public bool MoveNext() => ++_index <= 2;
    public void Reset() => _index = 0;
}

internal sealed class ClosingCursor : PlainCursor, IDisposable
{
    public int Closes;
    void IDisposable.Dispose() => Closes++;
}

internal sealed class UserCursor(int count) : IEnumerator<int>
{
    private int _index = -1;
    public int Current => _index * 2 + 1;
    object? IEnumerator.Current => Current;
    public bool MoveNext() => ++_index < count;
    public void Reset() => _index = -1;
    public void Dispose() { }
}

public sealed class UserSeq(int count) : IEnumerable<int>
{
    public IEnumerator<int> GetEnumerator() => new UserCursor(count);
    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}

public sealed class UserBag : ICollection<int>
{
    private readonly int[] _items = new int[16];
    private int _count;

    public void Add(int item) => _items[_count++] = item;
    public int Count => _count * 10;
    public bool IsReadOnly => false;
    public void Clear() => _count = 0;
    public bool Contains(int item)
    {
        for (var i = 0; i < _count; i++) if (_items[i] == item) return true;
        return false;
    }
    public void CopyTo(int[] array, int arrayIndex) => Array.Copy(_items, 0, array, arrayIndex, _count);
    public bool Remove(int item) => false;
    public IEnumerator<int> GetEnumerator() => new UserCursor(_count);
    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}

/// <summary>Every member is an explicit interface implementation, which CIL stores as a private MethodImpl.</summary>
public sealed class ExplicitBag : ICollection<int>
{
    private int _sum;

    void ICollection<int>.Add(int item) => _sum += item;
    int ICollection<int>.Count => _sum;
    bool ICollection<int>.IsReadOnly => true;
    void ICollection<int>.Clear() => _sum = 0;
    bool ICollection<int>.Contains(int item) => item == _sum;
    void ICollection<int>.CopyTo(int[] array, int arrayIndex) => array[arrayIndex] = _sum;
    bool ICollection<int>.Remove(int item) => false;
    IEnumerator<int> IEnumerable<int>.GetEnumerator() => new UserCursor(1);
    IEnumerator IEnumerable.GetEnumerator() => ((IEnumerable<int>)this).GetEnumerator();
}

public sealed class UserList : IList<int>, IReadOnlyList<int>
{
    private readonly int[] _items = new int[16];
    private int _count;

    public int this[int index] { get => _items[index] * 100; set => _items[index] = value; }
    public void Add(int item) => _items[_count++] = item;
    public int Count => _count;
    public bool IsReadOnly => false;
    public void Clear() => _count = 0;
    public bool Contains(int item)
    {
        for (var i = 0; i < _count; i++) if (_items[i] == item) return true;
        return false;
    }
    public void CopyTo(int[] array, int arrayIndex) => Array.Copy(_items, 0, array, arrayIndex, _count);
    public int IndexOf(int item)
    {
        for (var i = 0; i < _count; i++) if (_items[i] == item) return i;
        return -1;
    }
    public void Insert(int index, int item) => _items[_count++] = item;
    public void RemoveAt(int index) { }
    public bool Remove(int item) => false;
    public IEnumerator<int> GetEnumerator() => new UserCursor(_count);
    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

    public UserList Fill(int first, int second)
    {
        Add(first);
        Add(second);
        return this;
    }
}
