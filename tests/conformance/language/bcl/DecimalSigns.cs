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
        return bits[0] ^ bits[1] ^ bits[2] ^ bits[3] ^ a.Scale ^ decimal.GetBits(a + b)[3]
            ^ decimal.GetBits(a * -1m)[3] ^ decimal.GetBits(b / -1m)[3];
    }
}
