using SharpJs.Web;

[Chunk("scenario-decimal.js")]
public static class DecimalScenarios
{
    public static decimal Add(decimal a, decimal b) => a + b;
    public static decimal Sub(decimal a, decimal b) => a - b;
    public static decimal Mul(decimal a, decimal b) => a * b;
    public static decimal Div(decimal a, decimal b) => a / b;
    public static decimal Neg(decimal a) => -a;

    public static decimal FromInt(int a) => a;
    public static decimal FromLong(long a) => a;
    public static decimal FromUnsigned(uint value) => value;
    public static decimal FromUnsignedLong(ulong value) => value;
    public static decimal CreateSigned(int value) => new decimal(value);
    public static decimal CreateUnsigned(uint value) => new decimal(value);
    public static decimal CreateLong(long value) => new decimal(value);
    public static decimal CreateUnsignedLong(ulong value) => new decimal(value);
    public static bool AtLeast(decimal value, decimal floor) => value >= floor;
    public static decimal Zero() => decimal.Zero;
    public static decimal UpperLimit() => decimal.MaxValue;
    public static decimal LowerLimit() => decimal.MinValue;
    public static int ToInt(decimal a) => (int)a;
    public static int ToIntChecked(decimal a) => checked((int)a);
    public static long ToLong(decimal a) => (long)a;
    public static ulong ToUnsignedLong(decimal a) => (ulong)a;
    public static double ToDouble(decimal a) => (double)a;

    public static int Compare(decimal a, decimal b)
        => (a < b ? 1 : 0) * 100 + (a == b ? 1 : 0) * 10 + (a > b ? 1 : 0);
    public static int Equal(decimal a, decimal b) => a == b ? 1 : 0;
    public static int NotEqual(decimal a, decimal b) => a != b ? 1 : 0;
    public static string ToText(decimal a) => a.ToString();

    public static decimal SumLoop(int n)
    {
        decimal sum = 0m;
        var i = 1;
        while (i <= n)
        {
            sum = Add(sum, i);
            i++;
        }
        return sum;
    }

    public static decimal Harmonic(int n)
    {
        decimal sum = 0m;
        var i = 1;
        while (i <= n)
        {
            sum = Add(sum, Div(1m, i));
            i++;
        }
        return sum;
    }

    public static decimal Compounding(decimal principal, decimal rate, int periods)
    {
        var result = principal;
        for (var i = 0; i < periods; i++)
            result *= 1m + rate;
        return result;
    }
}
