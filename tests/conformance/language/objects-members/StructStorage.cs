using System;
using System.Runtime.CompilerServices;
using SharpJs.Web;

[InlineArray(2)]
public struct Buffer
{
    private Counter first;
}

public struct Counter(int value)
{
    public int Value = value;

    public int Replace(ref Counter location, int value)
    {
        location = new Counter(value);
        return ++Value;
    }

    public int Observe(Action change)
    {
        change();
        return ++Value;
    }
}

public struct Wrapper(Counter counter)
{
    public Counter Counter = counter;
}

public sealed class Holder
{
    public Wrapper Item;
}

[ESModule("state.js")]
public static class State
{
    internal static Wrapper Current;
}

[ESModule("probe.js")]
public static class Entry
{
    private static int reads;

    private static Holder Get(Holder instance)
    {
        reads++;
        return instance;
    }

    private static int WriteAndObserve(ref Counter target, ref Counter source)
    {
        target = source;
        source.Value++;
        return target.Value;
    }

    private static void Increment(ref int value) => ++value;

    private static bool CheckAliases(int x)
    {
        var counters = new[] { new Counter(1), new Counter(x) };
        int index = 0;
        ref int first = ref counters[index++].Value;
        counters[0] = new Counter(12);
        first += 3;
        if (first != 15 || index != 1) return false;

        // 字段的地址绑定到取址时的元素，重定向外层 ref 不会把该地址也重定向。
        ref var current = ref counters[index++];
        ref int escaped = ref current.Value;
        current = ref counters[0];
        Increment(ref escaped);
        return index == 2 && current.Value == 15 && escaped == x + 1 && counters[1].Value == x + 1;
    }

    private static bool CheckWindows(int x)
    {
        // 每次回调都通过不同 API 覆盖正在执行 Observe 的元素。重叠复制还要保留源顺序。
        var values = new[] { new Counter(1), new Counter(2), new Counter(3) };
        int result = values[1].Observe(() => values.AsSpan(0, 2).CopyTo(values.AsSpan(1, 2)));
        if (result != 2 || values[1].Value != 2 || values[2].Value != 2) return false;
        result = values[0].Observe(() => values.AsSpan().Fill(new Counter(x + 5)));
        if (result != x + 6 || values[0].Value != x + 6 || values[1].Value != x + 5) return false;
        result = values[0].Observe(() => Array.Copy(values, 1, values, 0, 2));
        if (result != x + 6 || values[0].Value != x + 6 || values[1].Value != x + 5) return false;
        var source = new Counter(x + 7);
        Span<Counter> view = values;
        if (WriteAndObserve(ref view[0], ref source) != x + 7 || values[0].Value != x + 7) return false;
        if (WriteAndObserve(ref State.Current.Counter, ref source) != x + 8 || State.Current.Counter.Value != x + 8) return false;
        var matrix = new Counter[1, 1];
        if (WriteAndObserve(ref matrix[0, 0], ref source) != x + 9 || matrix[0, 0].Value != x + 9) return false;
        return source.Value == x + 10;
    }

    public static int Run(int x)
    {
        var holder = new Holder();
        reads = 0;
        int result = holder.Item.Counter.Observe(() => Get(holder).Item = new Wrapper(new Counter(10)));
        if (result != 11 || holder.Item.Counter.Value != 11 || reads != 1) return -1;

        State.Current = new Wrapper(new Counter(x));
        result = State.Current.Counter.Observe(() => State.Current = new Wrapper(new Counter(20)));
        if (result != 21 || State.Current.Counter.Value != 21) return -2;

        var array = new Counter[1];
        result = array[0].Observe(() => array[0] = new Counter(30));
        if (result != 31 || array[0].Value != 31) return -3;
        Span<Counter> span = array;
        if (array[0].Replace(ref span[0], 40) != 41 || span[0].Value != 41) return -4;

        Buffer buffer = default;
        if (buffer[1].Replace(ref buffer[1], 50) != 51 || buffer[1].Value != 51 || buffer[0].Value != 0) return -5;

        object box = new Counter(x);
        var pair = (Item: new Counter(x), Box: box);
        if (pair.Item.Replace(ref pair.Item, 60) != 61 || pair.Item.Value != 61) return -6;
        var copy = pair;
        copy.Item.Value++;
        if (copy.Item.Value != 62 || pair.Item.Value != 61 || !ReferenceEquals(copy.Box, box)) return -7;
        if (!CheckWindows(x)) return -8;
        if (!CheckAliases(x)) return -9;
        return ((Counter)copy.Box).Value + pair.Item.Value;
    }
}
