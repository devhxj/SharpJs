using SharpJs.Web;
using Math = System.Math;

[ESModule("scenario-int64.js")]
public static class Int64Scenarios
{
    public static long Add(long a, long b) => unchecked(a + b);
    public static long Sub(long a, long b) => unchecked(a - b);
    public static long Mul(long a, long b) => unchecked(a * b);
    public static long Div(long a, long b) => a / b;
    public static long Rem(long a, long b) => a % b;
    public static long Neg(long a) => unchecked(-a);
    public static long Shl(long a, int count) => a << count;
    public static long Shr(long a, int count) => a >> count;
    public static long BitAnd(long a, long b) => a & b;
    public static long BitOr(long a, long b) => a | b;
    public static long BitXor(long a, long b) => a ^ b;
    public static long BitNot(long a) => ~a;

    public static long CheckedAdd(long a, long b) => checked(a + b);
    public static long CheckedSub(long a, long b) => checked(a - b);
    public static long CheckedMul(long a, long b) => checked(a * b);

    public static long Widen(int a) => a;
    public static long FromUInt32(uint a) => a;
    public static int Narrow(long a) => (int)a;
    public static int NarrowChecked(long a) => checked((int)a);
    public static ulong ToUInt64(long a) => unchecked((ulong)a);
    public static long FromUInt64(ulong a) => unchecked((long)a);
    public static long FromUInt64Checked(ulong a) => checked((long)a);

    public static long Compare(long a, long b)
        => (a < b ? 1 : 0) * 100 + (a == b ? 1 : 0) * 10 + (a > b ? 1 : 0);
    public static int Equal(long a, long b) => a == b ? 1 : 0;
    public static int NotEqual(long a, long b) => a != b ? 1 : 0;
    public static long Min(long a, long b) => Math.Min(a, b);
    public static long Max(long a, long b) => Math.Max(a, b);
    public static long MaxViaDelegate(long a, long b)
    {
        var select = new System.Func<long, long, long>(Math.Max);
        return select(a, b);
    }
    public static long Abs(long a) => Math.Abs(a);

    public static long Fib(int n)
    {
        long a = 0;
        long b = 1;
        for (var i = 0; i < n; i++)
        {
            var next = unchecked(a + b);
            a = b;
            b = next;
        }
        return a;
    }

    public static long Factorial(int n)
    {
        long result = 1;
        for (var i = 2; i <= n; i++)
            result = unchecked(result * i);
        return result;
    }

    public static long BitCount(long value)
    {
        ulong v = unchecked((ulong)value);
        long count = 0;
        while (v != 0)
        {
            count += (long)(v & 1UL);
            v >>= 1;
        }
        return count;
    }
}
