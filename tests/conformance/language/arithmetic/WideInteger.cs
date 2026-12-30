using System;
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
        return [
            steps, text, (int)signed, (int)positive, (int)(-(a - b) * b / (Int128)2), (int)(b % (Int128)3),
            (int)((u + v) * (u - v) / v), (int)(u % v), flags, other, exception,
            (int)(uint)b, (int)(uint)v, (int)(long)a, (int)(long)v, (int)(ulong)b, (int)(ulong)v,
            (int)(double)a, (int)(double)v, (int)(Int128)(x - .5), (int)(UInt128)(x + 2.5),
            (int)Int128.One, (int)UInt128.One, (int)UInt128.MinValue,
            Int128.MinValue < a && Int128.MaxValue > b && UInt128.MaxValue > v ? 1 : 0
        ];
    }
}
