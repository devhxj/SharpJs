using System;
using System.Collections.Generic;
using SharpJs.Web;

[Chunk("probe.js")]
public static class Entry
{
    public static int[] Run(int x)
    {
        Int128 a = x, b = (long)x + 7;
        UInt128 u = (uint)(x + 10), v = (ulong)(x + 2);
        Int128 signed = (sbyte)x;
        signed += (byte)(x + 1);
        signed += (short)x;
        signed += (ushort)(x + 3);
        signed += (uint)(x + 3);
        signed += (ulong)(x + 3);
        UInt128 positive = (byte)(x + 1);
        positive += (ushort)(x + 3);
        Int128[] zeros = new Int128[1];
        UInt128 zero = default;
        var flags = (a == Int128.Zero ? 1 : 0) | (a != b ? 2 : 0)
            | (a < b ? 4 : 0) | (b > a ? 8 : 0) | (a <= b ? 16 : 0) | (b >= a ? 32 : 0);
        var other = (zero == UInt128.Zero ? 1 : 0) | (v != u ? 2 : 0)
            | (v < u ? 4 : 0) | (u > v ? 8 : 0) | (v <= u ? 16 : 0) | (u >= v ? 32 : 0);
        int exception = 0;
        try { exception = (int)(a / zeros[0]); }
        catch (DivideByZeroException) { exception = 1; }
        try { exception = (int)(u % zero); }
        catch (DivideByZeroException) { exception += 2; }
        var count = a;
        var start = (UInt128)(x + 4);
        var end = (UInt128)(long)(x + 5);
        int steps = (int)++count + (int)--start + (int)++start + (int)--count;
        int text = a.ToString() == x.ToString() && end.ToString() == (x + 5).ToString() ? 1 : 0;
        // 保留低于二进制浮点精度的最低位，并在 64 位分界两侧读取构造参数。
        Int128 negative = new(0x8000_0000_0000_0001UL, (ulong)(x + 3));
        UInt128 high = new(0x8000_0000_0000_0001UL, (ulong)(x + 3));
        long small = (1L << 53) + x + 4;
        ulong large = (1UL << 63) + (ulong)small;
        var index = new Dictionary<UInt128, int> { [high] = 1, [high + 1] = 2 };
        var signedIndex = new Dictionary<Int128, int> { [negative] = 3, [negative - 1] = 4 };
        // 同一 bigint 可来自不同的托管类型。Equals(object) 必须同时比较箱的类型和值。
        int identity =
            (small.Equals(small + 1) || !small.Equals((object)small) || small.Equals((object)(ulong)small) ? 1 : 0) |
            (!large.Equals(large + 0) || large.Equals((object)(long)large) || !large.Equals((object)large) ? 2 : 0) |
            (!negative.Equals((Int128)high) || negative.Equals(negative + 1) || !negative.Equals((object)negative) ? 4 : 0) |
            (high.Equals(high - 1) || !high.Equals((object)high) || high.Equals((object)negative) ? 8 : 0) |
            (a.Equals((object)(long)x) || u.Equals((object)(ulong)u) || !((object)high).Equals(high) ? 16 : 0) |
            (index[high + 1] != 2 || signedIndex[negative] != 3 ? 32 : 0);
        int shift = x + 128;
        Int128 moved = ((+negative << shift) | (negative >> (x + 66))) ^ (~a & (negative >>> shift));
        UInt128 rotated = ((+high << shift) | (high >> (x + 66))) ^ (~u & (high >>> shift));
        int guarded = 0;
        try { guarded += (int)checked(Int128.MaxValue + b); } catch (OverflowException) { guarded++; }
        try { guarded += (int)checked(UInt128.MaxValue + v); } catch (OverflowException) { guarded++; }
        try { guarded += (int)checked(Int128.MinValue - b); } catch (OverflowException) { guarded++; }
        try { guarded += (int)checked(zero - v); } catch (OverflowException) { guarded++; }
        try { guarded += (int)checked(negative * b); } catch (OverflowException) { guarded++; }
        try { guarded += (int)checked(high * u); } catch (OverflowException) { guarded++; }
        try { guarded += (int)checked((UInt128)negative); } catch (OverflowException) { guarded++; }
        try { guarded += (int)checked((Int128)high); } catch (OverflowException) { guarded++; }
        try { guarded += (int)checked(-Int128.MinValue); } catch (OverflowException) { guarded++; }
        try { guarded += (int)checked(-high); } catch (OverflowException) { guarded++; }
        var min = Int128.MinValue;
        var max = UInt128.MaxValue;
        try { guarded += (int)(min % (Int128)(-1)); } catch (OverflowException) { guarded++; }
        try { guarded += (int)(min / (Int128)(-1)); } catch (OverflowException) { guarded++; }
        try { checked { min--; } } catch (OverflowException) { guarded++; }
        try { checked { max++; } } catch (OverflowException) { guarded++; }
        checked { a++; u--; }
        return [
            identity, small.CompareTo(small + 1), large.CompareTo((ulong)small),
            negative.CompareTo(negative - 1), high.CompareTo(high + 1), high.CompareTo((UInt128)negative),
            guarded, (int)a, (int)u, (int)(-high), (int)moved, (int)(moved >> 64),
            (int)rotated, (int)(rotated >> 64), (int)checked(negative / b), (int)checked(high / v),
            (Int128)high == negative && (UInt128)negative == high ? 1 : 0,
            (negative >>> 127) == 1 && (high >> 127) == 1 ? 1 : 0,
            (UInt128.MaxValue + v) == v - 1 ? 1 : 0,
            steps, text, (int)signed, (int)positive, (int)(-(a - b) * b / (Int128)2), (int)(b % (Int128)3),
            (int)((u + v) * (u - v) / v), (int)(u % v), flags, other, exception,
            (int)(uint)b, (int)(uint)v, (int)(long)a, (int)(long)v, (int)(ulong)b, (int)(ulong)v,
            (int)(double)a, (int)(double)v, (int)(Int128)(x - .5), (int)(UInt128)(x + 2.5),
            (int)Int128.One, (int)UInt128.One, (int)UInt128.MinValue,
            Int128.MinValue < a && Int128.MaxValue > b && UInt128.MaxValue > v ? 1 : 0
        ];
    }
}
