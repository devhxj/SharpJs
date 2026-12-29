using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using SharpJs.Web;

[ESModule("probe.js")]
public static class Entry
{
    private enum Large : ulong { High = 1UL << 63, Max = ulong.MaxValue }

    private static bool Matches<T>(T[] values, T first, T second)
    {
        var set = new HashSet<T>(values);
        if (set.Count != 2 || !set.Contains(first) || !set.Contains(second)) return false;
        if (!Enumerable.Contains(values, first) || !Enumerable.Contains(values, second, null)) return false;
        var list = values.ToList();
        if (!list.Contains(first) || !list.Contains(second)) return false;
        var view = new ReadOnlyCollection<T>(values);
        if (!view.Contains(first) || !view.ToList().Contains(second)) return false;
        if (!EqualityComparer<T>.Default.Equals(values.First(), first)) return false;
        var array = new object[2];
        System.Array.Copy(values, array, 2);
        var enumerator = ((IEnumerable)values).GetEnumerator();
        return enumerator.MoveNext() && enumerator.Current is T value && array[1] is T copy &&
            EqualityComparer<T>.Default.Equals(value, first) && EqualityComparer<T>.Default.Equals(copy, second);
    }

    public static int Run(int x)
    {
        if (!Matches(new uint[] { uint.MaxValue, 1U << 31 }, uint.MaxValue, 1U << 31)) return -10;
        if (!Matches(new ulong[] { ulong.MaxValue, 1UL << 63 }, ulong.MaxValue, 1UL << 63)) return -11;
        if (!Matches(new[] { Large.High, Large.Max }, Large.High, Large.Max)) return -12;
        if (!Matches(new ushort[] { ushort.MaxValue, 32768 }, (ushort)65535, (ushort)32768)) return -13;
        var array = new uint[] { uint.MaxValue, 1 };
        var sequence = array.Select(i => i);
        array[1] = uint.MaxValue;
        return array.Contains(uint.MaxValue) && sequence.Distinct().Count() == 1 ? x + 89 : -14;
    }
}
