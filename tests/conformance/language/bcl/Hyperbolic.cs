using System;

[SharpJs.Web.Chunk("probe.js")]
public static class Entry
{
    public static int Run(int x)
    {
        double v = x < 0 ? -1.0 : x == 0 ? 0.0 : 1.0;
        if (Math.Acosh(1) != 0 || !double.IsNaN(Math.Acosh(0))) return -1;
        if (Math.Acosh(double.PositiveInfinity) != double.PositiveInfinity) return -2;
        if (Math.Atanh(1) != double.PositiveInfinity || Math.Atanh(-1) != double.NegativeInfinity) return -3;
        if (1.0 / Math.Atanh(-0.0) != double.NegativeInfinity || !double.IsNaN(Math.Atanh(2))) return -4;
        // 两个实现可能相差末位。以可表示的相邻值包住参考值，其余用例仍精确对照。
        double a = Math.Acosh(2.0);
        double b = Math.Atanh(0.5);
        if (!(a >= 1.3169578969248164 && a <= 1.3169578969248168)) return -5;
        if (!(b >= 0.5493061443340548 && b <= 0.5493061443340550)) return -6;
        return (double.IsNaN(Math.Acosh(v)) ? 10 : 20) + (Math.Atanh(v) > 0 ? 2 : Math.Atanh(v) < 0 ? 1 : 0);
    }
}
