using System;

[SharpJs.Web.Chunk("probe.js")]
public static class Entry
{
    public static int Run(int x)
    {
        decimal a = new decimal(0, 0, 0, x < 0, 2);
        decimal b = -0.0m;
        if (decimal.IsNegative(a) != (x < 0) || !decimal.IsNegative(b)) return -1;
        if (1 / decimal.ToDouble(decimal.Negate(a)) < 0 != (x >= 0)) return -2;
        if (a.ToString() != "0.00" || a.GetHashCode() != 0) return -3;
        var bits = decimal.GetBits(new decimal(x, 12, 34, true, 5));
        var restored = new decimal(bits);
        if (restored.Scale != 5 || !decimal.IsNegative(restored) || decimal.GetBits(restored)[0] != x) return -4;
        bits[0] ^= 42;
        if (decimal.GetBits(restored)[0] != x) return -5;
        bits[0] ^= 42;
        decimal wide = (decimal)ulong.MaxValue - Math.Abs(x);
        if ((ulong)wide != ulong.MaxValue - (uint)Math.Abs(x) || decimal.ToUInt64(wide) != (ulong)wide) return -6;
        if (decimal.ToInt64(-wide / 10) != (long)(-wide / 10)) return -7;
        decimal narrowed = (decimal)uint.MaxValue - Math.Abs(x) + 0.9m;
        if ((uint)narrowed != uint.MaxValue - (uint)Math.Abs(x) || decimal.ToUInt32(narrowed) != (uint)narrowed) return -8;
        if (a.CompareTo(0m) != 0 || decimal.Compare(a, wide) >= 0 || !decimal.Equals(a, b) || !a.Equals(b)) return -9;
        if (!a.Equals((object)b) || a.Equals((object)0) || a.Equals((object)decimal.GetBits(b))) return -10;
        if (wide.CompareTo(-wide) <= 0 || wide.Equals(-wide)) return -11;
        try { _ = (uint)wide; return -12; }
        catch (OverflowException) { }
        return bits[0] ^ bits[1] ^ bits[2] ^ bits[3] ^ a.Scale ^ decimal.GetBits(a + b)[3]
            ^ decimal.GetBits(a * -1m)[3] ^ decimal.GetBits(b / -1m)[3];
    }
}
