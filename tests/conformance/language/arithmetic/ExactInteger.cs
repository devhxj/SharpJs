using System;
using System.Numerics;
using SharpJs.Web;

[Chunk("probe.js")]
public static class Entry
{
    public static string[] Run(int x)
    {
        BigInteger a = x;
        BigInteger b = uint.MaxValue;
        BigInteger c = 10000000000L;
        BigInteger d = ulong.MaxValue;
        BigInteger[] zero = new BigInteger[1];
        var wide = (BigInteger.One << 140) | ((b ^ c) & d);
        var value = (wide + a) * (b - a);
        var negated = -value;
        var divisor = (BigInteger)17;
        var quotient = negated / divisor;
        if (quotient * divisor + negated % divisor != negated) return ["division"];
        if (!(wide > d && d >= b && a < b && c <= d)) return ["comparison"];
        if (~BigInteger.Zero != BigInteger.MinusOne || (wide >> 140) != BigInteger.One) return ["bits"];
        if (zero[0] == BigInteger.Zero)
        {
            try { return [(value / zero[0]).ToString()]; }
            catch (DivideByZeroException) { }
            try { return [(value % zero[0]).ToString()]; }
            catch (DivideByZeroException) { }
        }
        else return ["zero"];
        return [wide.ToString(), d.ToString(), quotient.ToString(), (quotient ^ (wide << -3)).ToString()];
    }
}
