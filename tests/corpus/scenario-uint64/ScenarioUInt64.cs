using SharpJs.Web;

[ESModule("scenario-uint64.js")]
public static class UInt64Scenarios
{
    public static ulong Add(ulong a, ulong b) => unchecked(a + b);
    public static ulong Sub(ulong a, ulong b) => unchecked(a - b);
    public static ulong Mul(ulong a, ulong b) => unchecked(a * b);
    public static ulong Div(ulong a, ulong b) => a / b;
    public static ulong Rem(ulong a, ulong b) => a % b;
    public static ulong Shl(ulong a, int count) => a << count;
    public static ulong Shr(ulong a, int count) => a >> count;
    public static ulong BitAnd(ulong a, ulong b) => a & b;
    public static ulong BitOr(ulong a, ulong b) => a | b;
    public static ulong BitXor(ulong a, ulong b) => a ^ b;
    public static ulong BitNot(ulong a) => ~a;

    public static ulong CheckedAdd(ulong a, ulong b) => checked(a + b);
    public static ulong CheckedSub(ulong a, ulong b) => checked(a - b);
    public static ulong CheckedMul(ulong a, ulong b) => checked(a * b);

    public static ulong WidenUInt32(uint a) => a;
    public static ulong WidenInt32(int a) => unchecked((ulong)(long)a);
    public static uint NarrowUInt32(ulong a) => (uint)a;
    public static uint NarrowUInt32Checked(ulong a) => checked((uint)a);
    public static long ToInt64(ulong a) => unchecked((long)a);
    public static long ToInt64Checked(ulong a) => checked((long)a);

    public static ulong Compare(ulong a, ulong b)
        => (a < b ? 1UL : 0UL) * 100UL + (a == b ? 1UL : 0UL) * 10UL + (a > b ? 1UL : 0UL);
    public static int Equal(ulong a, ulong b) => a == b ? 1 : 0;
    public static int NotEqual(ulong a, ulong b) => a != b ? 1 : 0;

    public static ulong RotateLeft(ulong value, int count)
    {
        var s = count & 63;
        return s == 0 ? value : (value << s) | (value >> (64 - s));
    }

    public static ulong RotateRight(ulong value, int count)
    {
        var s = count & 63;
        return s == 0 ? value : (value >> s) | (value << (64 - s));
    }

    public static ulong Gcd(ulong a, ulong b)
    {
        while (b != 0)
        {
            var t = a % b;
            a = b;
            b = t;
        }
        return a;
    }

    public static ulong PopCount(ulong value)
    {
        ulong count = 0;
        while (value != 0)
        {
            count += value & 1UL;
            value >>= 1;
        }
        return count;
    }

    public static ulong PowMod(ulong value, ulong exponent, ulong modulus)
    {
        ulong result = 1UL % modulus;
        ulong factor = value % modulus;
        var e = exponent;
        while (e > 0)
        {
            if ((e & 1UL) != 0) result = unchecked(result * factor) % modulus;
            factor = unchecked(factor * factor) % modulus;
            e >>= 1;
        }
        return result;
    }
}
