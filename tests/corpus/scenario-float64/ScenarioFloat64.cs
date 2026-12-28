using SharpJs.Web;
using Math = System.Math;

[ESModule("scenario-float64.js")]
public static class Float64Scenarios
{
    public static double Add(double a, double b) => a + b;
    public static double Sub(double a, double b) => a - b;
    public static double Mul(double a, double b) => a * b;
    public static double Div(double a, double b) => a / b;
    public static double Rem(double a, double b) => a % b;
    public static double Neg(double a) => -a;

    public static double FromInt(int a) => a;
    public static double FromLong(long a) => a;
    public static double FromDecimal(decimal a) => (double)a;
    public static int ToIntChecked(double a) => checked((int)a);
    public static long ToLongChecked(double a) => checked((long)a);
    public static float ToFloat(double a) => (float)a;

    public static int NarrowSigned(double x) => unchecked((sbyte)x);
    public static int NarrowUnsigned(double x) => unchecked((byte)x);
    public static int ShortSigned(double x) => unchecked((short)x);
    public static int ShortUnsigned(double x) => unchecked((ushort)x);
    public static int ToInt(double x) => unchecked((int)x);
    public static uint ToUInt(double x) => unchecked((uint)x);
    public static long ToLong(double x) => unchecked((long)x);
    public static ulong ToULong(double x) => unchecked((ulong)x);

    // Non-boolean arms keep the four conditional branches visible in Release IL.
    public static int BranchOrder(double x, double y)
        => (x < y ? 2 : 0) + (x > y ? 4 : 0) + (x <= y ? 8 : 0) + (x >= y ? 16 : 0);

    public static int BranchUnordered(double x, double y)
        => (!(x < y) ? 2 : 0) + (!(x > y) ? 4 : 0);

    public static int Compare(double a, double b)
        => (a < b ? 1 : 0) * 100 + (a == b ? 1 : 0) * 10 + (a > b ? 1 : 0);
    public static int Equal(double a, double b) => a == b ? 1 : 0;
    public static int NotEqual(double a, double b) => a != b ? 1 : 0;

    public static double Abs(double a) => Math.Abs(a);
    public static double Sqrt(double a) => Math.Sqrt(a);
    public static double Floor(double a) => Math.Floor(a);
    public static double Ceiling(double a) => Math.Ceiling(a);
    public static double Truncate(double a) => Math.Truncate(a);
    public static double Pow(double a, double b) => Math.Pow(a, b);
    public static double Sin(double a) => Math.Sin(a);
    public static double ScaleB(double a, int b) => Math.ScaleB(a, b);

    // 1 / ±0 暴露 signed zero；1 / Infinity 和 -Infinity 也让溢出边界可观察。
    public static double ScaleBReciprocal(double a, int b) => 1.0 / Math.ScaleB(a, b);
    public static double ScaleBNearOverflowRatio(double a, int b) => Math.ScaleB(a, b) / 8.98846567431158e307d;
    public static double ScaleBSubnormalUnits(double a, int b) => Math.ScaleB(a, b) / 4.9406564584124654e-324d;

    public static double Hypot(double a, double b) => Math.Sqrt(a * a + b * b);

    public static double SumLoop(int n)
    {
        var sum = 0d;
        for (var i = 1; i <= n; i++)
            sum += i;
        return sum;
    }

    public static double Harmonic(int n)
    {
        var sum = 0d;
        for (var i = 1; i <= n; i++)
            sum += 1d / i;
        return sum;
    }

    public static double NewtonSqrt(double value)
    {
        if (value <= 0d) return 0d;
        var guess = value > 1d ? value : 1d;
        for (var i = 0; i < 30; i++)
            guess = 0.5d * (guess + value / guess);
        return guess;
    }

    public static double Poly(double x)
    {
        var result = 0d;
        for (var i = 0; i < 8; i++)
            result = result * x + (i + 1);
        return result;
    }
}
