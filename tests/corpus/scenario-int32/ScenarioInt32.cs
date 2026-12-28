using SharpJs.Web;
using Math = System.Math;

[ESModule("scenario-int32.js")]
public static class Int32Scenarios
{
    public static int Add(int a, int b) => unchecked(a + b);
    public static int Sub(int a, int b) => unchecked(a - b);
    public static int Mul(int a, int b) => unchecked(a * b);
    public static int Div(int a, int b) => a / b;
    public static int Rem(int a, int b) => a % b;
    public static int Neg(int a) => unchecked(-a);
    public static int Shl(int a, int count) => a << count;
    public static int Shr(int a, int count) => a >> count;
    public static int BitAnd(int a, int b) => a & b;
    public static int BitOr(int a, int b) => a | b;
    public static int BitXor(int a, int b) => a ^ b;
    public static int BitNot(int a) => ~a;

    public static int CheckedAdd(int a, int b) => checked(a + b);
    public static int CheckedSub(int a, int b) => checked(a - b);
    public static int CheckedMul(int a, int b) => checked(a * b);

    public static int ConvI1(int a) => (sbyte)a;
    public static int ConvU1(int a) => (byte)a;
    public static int ConvI2(int a) => (short)a;
    public static int ConvU2(int a) => (ushort)a;
    public static int ConvI1Checked(int a) => checked((sbyte)a);
    public static int ConvU1Checked(int a) => checked((byte)a);
    public static int ConvI2Checked(int a) => checked((short)a);
    public static int ConvU2Checked(int a) => checked((ushort)a);

    public static long Widen(int a) => a;
    public static uint ToUInt32(int a) => (uint)a;
    public static int FromUInt32(uint a) => (int)a;
    public static long FromUInt32Widen(uint a) => a;
    public static int Narrow(long a) => (int)a;
    public static int NarrowChecked(long a) => checked((int)a);
    public static int FromUInt64(ulong a) => unchecked((int)a);
    public static int FromUInt64Checked(ulong a) => checked((int)a);

    public static int Compare(int a, int b)
        => (a < b ? 1 : 0) * 100 + (a == b ? 1 : 0) * 10 + (a > b ? 1 : 0);
    public static int Equal(int a, int b) => a == b ? 1 : 0;
    public static int NotEqual(int a, int b) => a != b ? 1 : 0;

    public static int MinMax(int a, int b) => Math.Max(a, b) * 100 + Math.Min(a, b);
    public static int Clamp(int value, int low, int high) => Math.Clamp(value, low, high);
    public static int Sign(int value) => Math.Sign(value);
    public static int Abs(int value) => Math.Abs(value);

    public static uint UAdd(uint a, uint b) => unchecked(a + b);
    public static uint USub(uint a, uint b) => unchecked(a - b);
    public static uint UMul(uint a, uint b) => unchecked(a * b);
    public static uint UDiv(uint a, uint b) => a / b;
    public static uint URem(uint a, uint b) => a % b;
    public static uint UShl(uint a, int count) => a << count;
    public static uint UShr(uint a, int count) => a >> count;
    public static uint UBitNot(uint a) => ~a;
    public static ulong UWiden(uint a) => a;

    public static int SumDigits(int value)
    {
        var v = value < 0 ? unchecked(-value) : value;
        var sum = 0;
        while (v > 0)
        {
            sum += v % 10;
            v /= 10;
        }
        return sum;
    }

    public static int Gcd(int a, int b)
    {
        var x = a < 0 ? unchecked(-a) : a;
        var y = b < 0 ? unchecked(-b) : b;
        while (y != 0)
        {
            var t = x % y;
            x = y;
            y = t;
        }
        return x;
    }

    public static int PowMod(int value, int exponent, int modulus)
    {
        var result = 1 % modulus;
        var factor = value % modulus;
        var e = exponent;
        while (e > 0)
        {
            if ((e & 1) != 0) result = unchecked(result * factor) % modulus;
            factor = unchecked(factor * factor) % modulus;
            e >>= 1;
        }
        return result;
    }

    private static int order;

    private static int Record(int digit)
    {
        order = order * 10 + digit;
        return digit;
    }

    public static int OrderedMax(int a, int b)
    {
        order = 0;
        var max = Math.Max(Record(a), Record(b));
        return order * 10 + max;
    }

    // 该重载没有自举绑定或候选模板，需要直接编译共享框架实现。
    public static int ManagedMax(int a, int b) => Math.Max((short)a, (short)b);
}
