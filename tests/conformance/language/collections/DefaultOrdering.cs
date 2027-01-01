using System;
using System.Collections.Generic;

[SharpJs.Web.Chunk("probe.js")]
public static class Entry
{
    private enum Code : byte { Low = 1, High = 250 }
    private enum Wide : ulong { Low = 1, High = ulong.MaxValue }

    private sealed class Reverse : Comparer<ulong>
    {
        public override int Compare(ulong left, ulong right) => right.CompareTo(left) * 7;
    }

    private readonly struct Item(int value) : IComparable<Item>
    {
        private readonly int number = value;
        public int CompareTo(Item other) => number - other.number;
    }

    public static int[] Run(int x)
    {
        int n = x + 10;
        long near = (1L << 53) + n;
        ulong high = (1UL << 63) + (uint)n;
        UInt128 top = (UInt128.One << 127) + (uint)n;
        var signed = Comparer<long>.Default;
        IComparer<ulong> unsigned = Comparer<ulong>.Default;
        IComparer<ulong> reverse = new Reverse();
        IComparer<string> words = Comparer<string>.Default;
        var prices = new decimal[] { 10.0m, -2m, 1.20m, 1.2m, 0m };
        Array.Sort(prices);
        var values = new ulong[] { high, 0, ulong.MaxValue, (ulong)n, high - 1 };
        Array.Sort(values, 0, values.Length, unsigned);
        var flags = new bool[] { n > 0, false };
        var fractions = new decimal?[] { 1m, null, -4.0m, -2m };
        Array.Sort(fractions, Comparer<decimal?>.Default);
        var halves = new UInt128[] { top, top + 1, top - 1, 0 };
        Array.Sort(halves);
        return [
            ReferenceEquals(signed, Comparer<long>.Default) ? 1 : 0,
            ReferenceEquals(signed, unsigned) ? 1 : 0,
            unsigned is Comparer<ulong> ? 1 : 0,
            signed.Compare(near, near + 1), unsigned.Compare(high, 1UL), reverse.Compare(high, 1UL),
            Comparer<Int128>.Default.Compare((Int128)top, n),
            Comparer<UInt128>.Default.Compare(top - 1, top), Comparer<ulong?>.Default.Compare(null, high),
            Comparer<decimal>.Default.Compare(1.20m, 1.2m), Comparer<decimal?>.Default.Compare(-2m, 0m),
            Comparer<Item>.Default.Compare(new Item(n), new Item(2)),
            Comparer<Item?>.Default.Compare(new Item(n), null), Comparer<Item?>.Default.Compare(null, new Item(n)),
            Comparer<Item?>.Default.Compare(new Item(n), new Item(3)),
            Comparer<bool>.Default.Compare(flags[0], true), Comparer<bool>.Default.Compare(flags[1], true),
            Comparer<short>.Default.Compare((short)n, (short)1), Comparer<byte>.Default.Compare((byte)3, (byte)n),
            Comparer<sbyte>.Default.Compare(sbyte.MinValue, sbyte.MaxValue),
            Comparer<ushort?>.Default.Compare(ushort.MaxValue, (ushort)n),
            Comparer<char>.Default.Compare('A', 'Z'), Comparer<Code?>.Default.Compare(Code.High, Code.Low),
            Nullable.Compare<Code>(Code.Low, Code.High), Nullable.Compare<Wide>(Wide.High, Wide.Low),
            Nullable.Compare<short>(short.MinValue, short.MaxValue), Nullable.Compare<byte>(null, (byte)n),
            Nullable.Compare<char>('Z', 'A'), Nullable.Compare<ushort>((ushort)n, (ushort)n),
            words.Compare("a", "aa"), StringComparer.Ordinal.Compare("a", "aa"),
            (int)(fractions[0] ?? -1m), (int)(fractions[1] ?? -1m), (int)(fractions[^1] ?? -1m),
            (int)halves[0], (int)halves[1], (int)halves[^1],
            (int)prices[0], (int)prices[^1], (int)values[0], (int)values[1], (int)values[^1]
        ];
    }
}
