using System;
using System.Collections.Generic;
using System.Linq;
using SharpJs.Web;

[ESModule("probe.js")]
public static class Entry
{
    private sealed class Counter
    {
        public int Value;

        public IEnumerable<int> Read(int n)
        {
            yield return n + Value;
        }
    }

    private record struct Cell(int N)
    {
        public IEnumerable<Cell> Step(int n)
        {
            yield return this;
            N += n;
            yield return this;
        }
    }

    private struct Holder<T>
    {
        public T Value;

        public IEnumerable<T> Clear()
        {
            yield return Value;
            Value = default;
            yield return Value;
        }
    }

    private static IEnumerable<int> Echo(int Symbol)
    {
        yield return Symbol;
    }

    public static int Run(int x)
    {
        var counter = new Counter { Value = x };
        Func<int, IEnumerable<int>> read = counter.Read;
        var rows = read(2);
        counter.Value++;
        if (rows.First() != x + 3) return -1;
        var cell = new Cell(x);
        var steps = cell.Step(3);
        cell.N = 40;
        var left = steps.ToArray();
        left[1].N++;
        var right = steps.ToArray();
        if (left[0].N != x || left[1].N != x + 4 || cell.N != 40) return -2;
        if (right[0].N != x || right[1].N != x + 3) return -3;
        var holder = new Holder<int> { Value = x + 4 };
        var values = holder.Clear();
        holder.Value = 50;
        if (values.Sum() != x + 4 || values.Sum() != x + 4 || holder.Value != 50) return -4;
        IEnumerable<int> Capture(int y)
        {
            yield return counter.Value + y;
        }
        var captured = Capture(1);
        counter.Value++;
        if (captured.First() != x + 3) return -5;
        Func<int, IEnumerable<int>> echo = Echo;
        return echo(x).First() + 106;
    }
}
