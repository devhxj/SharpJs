using System;
using SharpJs.Web;

[Chunk("probe.js")]
public static class Entry
{
    private static int order;
    private static double Observe(double value, int step)
    {
        order = order * 10 + step;
        return value;
    }

    public static int[] Run(int x)
    {
        order = 0;
        double precise = 1.0000000000000002;
        double negative = Math.CopySign(Observe(precise, 1), Observe(-0.0, 2));
        double sign = x == 0 ? -0.0 : x;
        return [
            order, negative == -precise ? 1 : 0,
            Math.CopySign(-precise, 0.0) == precise ? 1 : 0,
            (int)Math.CopySign(-1, sign),
            (int)Math.CopySign(1, double.NegativeInfinity),
            (int)Math.CopySign(1, double.NaN),
            (int)Math.CopySign(1, -double.NaN),
            1 / Math.CopySign(0, sign) < 0 ? 1 : 0,
            double.IsNaN(Math.CopySign(double.NaN, sign)) ? 1 : 0,
            Math.CopySign(double.NegativeInfinity, 1) == double.PositiveInfinity ? 1 : 0,
            (int)Math.Round(x + 0.5), (int)Math.Round(x - 0.5),
            1 / Math.Round(-0.5) < 0 ? 1 : 0
        ];
    }
}
