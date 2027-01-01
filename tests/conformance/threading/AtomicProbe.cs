using System.Threading;

/// <summary>32 位计数越过符号位，64 位从 binary64 无法表示的奇数开始。字段与切片共用原子读写契约。</summary>
[SharpJs.Web.Chunk("atomics.js")]
public static class AtomicProbe
{
    private const long Start = (1L << 54) + 1;
    private const uint Middle = 1U << 31;

    private abstract class BaseCounters
    {
        internal long Signed = Start;
    }

    private sealed class Counters : BaseCounters
    {
        internal ulong Unsigned = Start;
        internal long Sentinel = 0x7ff9_0000_ffff_ffffL;
        internal decimal Price = 12345678901234567890.1200m;
        internal Int128 Extra = ((Int128)1 << 111) + Start;
        internal uint Narrow = Middle - 1;
        internal long[] Totals = [-Start, Start];
        internal ulong[] Counts = [1, Start];
        internal uint[] Words = [0, Middle - 1];
        internal bool Ready;
        internal sbyte Small;
        internal byte Octet;
        internal short SignedShort;
        internal ushort UnsignedShort;
        internal nint Offset;
        internal nuint Length;
        internal float[] Singles = [0.5f, 0];
        internal double[] Doubles = [1.5, 0];

        internal void Accumulate()
        {
            var totals = Totals.AsSpan(1);
            var counts = Counts.AsSpan(1);
            var words = Words.AsSpan(1);
            for (int i = 0; i < 1000; i++)
            {
                Interlocked.Increment(ref Signed);
                Interlocked.Increment(ref Unsigned);
                Interlocked.Increment(ref Narrow);
                Interlocked.Add(ref totals[0], 2L);
                Interlocked.Add(ref counts[0], 3UL);
                Interlocked.Add(ref words[0], 2U);
            }
        }

        internal void Publish()
        {
            if (Sentinel != 0x7ff9_0000_ffff_ffffL || Extra != ((Int128)1 << 111) + Start) return;
            if (Interlocked.CompareExchange(ref Sentinel, long.MaxValue, Sentinel) != 0x7ff9_0000_ffff_ffffL ||
                Interlocked.Increment(ref Sentinel) != long.MinValue ||
                Interlocked.Exchange(ref Sentinel, 0x7ffa_0000_ffff_ffffL) != long.MinValue) return;
            if (Price != 12345678901234567890.1200m || decimal.GetBits(Price)[3] != (4 << 16)) return;
            Price += 0.0001m;
            Volatile.Write(ref Small, (sbyte)-128);
            Volatile.Write(ref Octet, (byte)255);
            Volatile.Write(ref SignedShort, (short)-32768);
            Volatile.Write(ref UnsignedShort, (ushort)65535);
            Volatile.Write(ref Offset, (nint)(-42));
            Volatile.Write(ref Length, (nuint)42);
            Volatile.Write(ref Singles[1], -0.0f);
            // 3.1 的双精度位模式作为整数时超出 number 安全区间，不能通过数值化的 long 往返。
            Volatile.Write(ref Doubles[1], 3.1);
            Volatile.Write(ref Ready, true);
        }

        internal bool Published() => Volatile.Read(ref Ready) && Sentinel == 0x7ffa_0000_ffff_ffffL &&
            Price == 12345678901234567890.1201m &&
            Volatile.Read(ref Small) == -128 && Volatile.Read(ref Octet) == 255 &&
            Volatile.Read(ref SignedShort) == -32768 && Volatile.Read(ref UnsignedShort) == 65535 &&
            Volatile.Read(ref Offset) == -42 && Volatile.Read(ref Length) == 42 &&
            Singles[0] == 0.5f && 1.0f / Volatile.Read(ref Singles[1]) == float.NegativeInfinity &&
            Doubles[0] == 1.5 && Volatile.Read(ref Doubles[1]) == 3.1;
    }

    // JS 可以传入显式共享区的单元素视图。只有取址的元素共享，返回值仍为独立的 int。
    public static int Increment(int[] cells) => Interlocked.Increment(ref cells[0]);

    public static decimal Price(decimal value) => value + 0.0001m;

    public static decimal?[][] Prices(decimal value)
    {
        decimal?[] row = [value, null, value + 0.0001m];
        return [row, row];
    }

    // 安装线程宿主前也能按同一套数值约定更新局部地址。
    public static long Local()
    {
        long n = -Start;
        if (Interlocked.Add(ref n, -1L) != -Start - 1 || Interlocked.Read(ref n) != -Start - 1) return -1;
        Volatile.Write(ref n, Start);
        if (Volatile.Read(ref n) != Start) return -2;
        uint small = uint.MaxValue;
        if (Interlocked.Increment(ref small) != 0 || Interlocked.Decrement(ref small) != uint.MaxValue) return -3;
        int[] local = [int.MaxValue];
        if (Increment(local) != int.MinValue || local[0] != int.MinValue) return -4;
        return Interlocked.Increment(ref n);
    }

    public static long Run()
    {
        var counters = new Counters();
        var a = new Thread(counters.Accumulate);
        var b = new Thread(counters.Accumulate);
        a.Start();
        b.Start();
        a.Join();
        b.Join();
        if (Interlocked.Decrement(ref counters.Signed) != Start + 1999 ||
            Interlocked.Decrement(ref counters.Unsigned) != Start + 1999 ||
            Interlocked.Decrement(ref counters.Narrow) != Middle + 1998) return -1;
        if (counters.Totals[0] != -Start || counters.Counts[0] != 1 || counters.Words[0] != 0) return -2;
        if (Interlocked.Read(ref counters.Totals[1]) != Start + 4000 ||
            Interlocked.Read(ref counters.Counts[1]) != Start + 6000 ||
            Volatile.Read(ref counters.Words[1]) != Middle + 3999) return -3;
        Volatile.Write(ref counters.Totals[1], -Start);
        Volatile.Write(ref counters.Counts[1], (ulong)Start);
        Volatile.Write(ref counters.Words[1], uint.MaxValue);
        if (Volatile.Read(ref counters.Totals[1]) != -Start || Volatile.Read(ref counters.Counts[1]) != Start ||
            Interlocked.Increment(ref counters.Words[1]) != 0 || counters.Words[1] != 0) return -4;
        if (counters.Published()) return -5;
        var publisher = new Thread(counters.Publish);
        publisher.Start();
        publisher.Join();
        if (!counters.Published()) return -6;
        return Interlocked.Read(ref counters.Signed);
    }
}
