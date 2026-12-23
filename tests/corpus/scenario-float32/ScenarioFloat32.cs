using SharpJs.Web;
using Math = System.Math;

[ESModule("scenario-float32.js")]
public static class Float32Scenarios
{
    public static float Add(float a, float b) => a + b;
    public static float Sub(float a, float b) => a - b;
    public static float Mul(float a, float b) => a * b;
    public static float Div(float a, float b) => a / b;
    public static float Rem(float a, float b) => a % b;
    public static float Neg(float a) => -a;

    public static float FromInt(int a) => a;
    public static float FromLong(long a) => a;
    public static float FromDouble(double a) => (float)a;
    public static int ToInt(float a) => (int)a;
    public static int ToIntChecked(float a) => checked((int)a);
    public static long ToLong(float a) => (long)a;
    public static double ToDouble(float a) => a;

    public static int Compare(float a, float b)
        => (a < b ? 1 : 0) * 100 + (a == b ? 1 : 0) * 10 + (a > b ? 1 : 0);
    public static int Equal(float a, float b) => a == b ? 1 : 0;
    public static int NotEqual(float a, float b) => a != b ? 1 : 0;

    public static float Abs(float a) => a < 0f ? -a : a;

    public static float Hypot(float a, float b) => NewtonSqrt(a * a + b * b);

    public static float SumLoop(int n)
    {
        var sum = 0f;
        for (var i = 1; i <= n; i++)
            sum += i;
        return sum;
    }

    public static float NewtonSqrt(float value)
    {
        if (value <= 0f) return 0f;
        var guess = value > 1f ? value : 1f;
        for (var i = 0; i < 20; i++)
            guess = 0.5f * (guess + value / guess);
        return guess;
    }
}
