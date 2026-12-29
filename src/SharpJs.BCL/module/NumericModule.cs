using SharpJs.BCL.Contracts;
using SharpJs.Web;

namespace SharpJs.BCL;

/// <summary>实现 CIL 整数运算、溢出检查与浮点转换，保留操作数的位宽和符号。</summary>
[SharpJs.Web.ESModule("bcl/NumericModule.js")]
internal static partial class NumericModule
{
    [Jazor(Op.Import, RuntimeOp.CheckFinite)]
    public static double CheckFinite(double number)
    {
        if (!JsRuntime.IsFinite(number)) throw new OverflowException();
        return number;
    }

    /// <summary>将有符号 64 位整数一次舍入到 Single，避免先转 Number 再 fround 的二次舍入。</summary>
    [Jazor(Op.Import, RuntimeOp.ConvI8Float32)]
    public static float Int64ToSingle(long value)
    {
        // 超过 binary64 的精确整数范围后，binary32 的相邻中点至少相隔 2^30。
        // 先丢掉最低 11 位，使中间值可由 53 位有效数字精确表示。若有余数，置保留位
        // 的最低位为 1，确保结果仍在原中点的同一侧。精确中点不变，交由 fround 取偶。
        const long exact = 1L << 53;
        const long unit = 1L << (64 - 53);
        if ((value > exact || value < -exact) && (value & (unit - 1)) != 0)
            value = (value & -unit) | unit;
        return (float)(double)value;
    }

    [Jazor(Op.Import, RuntimeOp.DivI4)]
    public static int DivideInt32(int a, int b)
    {
        if (b == 0) throw new DivideByZeroException();
        if (a == int.MinValue && b == -1) throw new OverflowException();
        return JsRuntime.I32DivRaw(a, b);
    }

    [Jazor(Op.Import, RuntimeOp.RemI4)]
    public static int RemainderInt32(int a, int b)
    {
        if (b == 0) throw new DivideByZeroException();
        if (a == int.MinValue && b == -1) throw new OverflowException();
        return JsRuntime.I32RemRaw(a, b);
    }

    [Jazor(Op.Import, RuntimeOp.DivU4)]
    public static uint DivideUInt32(uint a, uint b)
    {
        if (b == 0) throw new DivideByZeroException();
        return (uint)JsRuntime.U32DivRaw(a, b);
    }

    [Jazor(Op.Import, RuntimeOp.RemU4)]
    public static uint RemainderUInt32(uint a, uint b)
    {
        if (b == 0) throw new DivideByZeroException();
        return (uint)JsRuntime.U32RemRaw(a, b);
    }

    [Jazor(Op.Import, RuntimeOp.DivI8)]
    public static BigInt DivideInt64(BigInt a, BigInt b)
    {
        a = BigInt.AsIntN(64, a);
        b = BigInt.AsIntN(64, b);
        if (BigInt.Equal(b, BigInt.Zero)) throw new DivideByZeroException();
        if (BigInt.Equal(a, BigInt.Int64Min) && BigInt.Equal(b, BigInt.MinusOne)) throw new OverflowException();
        return BigInt.AsIntN(64, a / b);
    }

    [Jazor(Op.Import, RuntimeOp.RemI8)]
    public static BigInt RemainderInt64(BigInt a, BigInt b)
    {
        a = BigInt.AsIntN(64, a);
        b = BigInt.AsIntN(64, b);
        if (BigInt.Equal(b, BigInt.Zero)) throw new DivideByZeroException();
        if (BigInt.Equal(a, BigInt.Int64Min) && BigInt.Equal(b, BigInt.MinusOne)) throw new OverflowException();
        return BigInt.AsIntN(64, a % b);
    }

    [Jazor(Op.Import, RuntimeOp.DivU8)]
    public static BigInt DivideUInt64(BigInt a, BigInt b)
    {
        var x = BigInt.AsUintN(64, a);
        var y = BigInt.AsUintN(64, b);
        if (BigInt.Equal(y, BigInt.Zero)) throw new DivideByZeroException();
        return BigInt.AsIntN(64, x / y);
    }

    [Jazor(Op.Import, RuntimeOp.RemU8)]
    public static BigInt RemainderUInt64(BigInt a, BigInt b)
    {
        var x = BigInt.AsUintN(64, a);
        var y = BigInt.AsUintN(64, b);
        if (BigInt.Equal(y, BigInt.Zero)) throw new DivideByZeroException();
        return BigInt.AsIntN(64, x % y);
    }

    [Jazor(Op.Import, RuntimeOp.AddOvfI4)]
    public static int AddCheckedInt32(int a, int b)
    {
        var r = (double)a + b;
        if (r < int.MinValue || r > int.MaxValue) throw new OverflowException();
        return JsRuntime.ToInt32(r);
    }

    [Jazor(Op.Import, RuntimeOp.AddOvfU4)]
    public static uint AddCheckedUInt32(uint a, uint b)
    {
        var r = (double)a + b;
        if (r > uint.MaxValue) throw new OverflowException();
        return JsRuntime.ToUInt32(r);
    }

    [Jazor(Op.Import, RuntimeOp.SubOvfI4)]
    public static int SubtractCheckedInt32(int a, int b)
    {
        var r = (double)a - b;
        if (r < int.MinValue || r > int.MaxValue) throw new OverflowException();
        return JsRuntime.ToInt32(r);
    }

    [Jazor(Op.Import, RuntimeOp.SubOvfU4)]
    public static uint SubtractCheckedUInt32(uint a, uint b)
    {
        var r = (double)a - b;
        if (r < 0) throw new OverflowException();
        return JsRuntime.ToUInt32(r);
    }

    [Jazor(Op.Import, RuntimeOp.MulOvfI4)]
    public static int MultiplyCheckedInt32(int a, int b)
    {
        var r = (double)a * b;
        if (r < int.MinValue || r > int.MaxValue) throw new OverflowException();
        return JsRuntime.ToInt32(r);
    }

    [Jazor(Op.Import, RuntimeOp.MulOvfU4)]
    public static uint MultiplyCheckedUInt32(uint a, uint b)
    {
        var r = (double)a * b;
        if (r > uint.MaxValue) throw new OverflowException();
        return JsRuntime.ToUInt32(r);
    }

    [Jazor(Op.Import, RuntimeOp.AddOvfI8)]
    public static BigInt AddCheckedInt64(BigInt a, BigInt b)
    {
        var r = BigInt.AsIntN(64, a) + BigInt.AsIntN(64, b);
        if (r < BigInt.Int64Min || r > BigInt.Int64Max) throw new OverflowException();
        return BigInt.AsIntN(64, r);
    }

    [Jazor(Op.Import, RuntimeOp.AddOvfU8)]
    public static BigInt AddCheckedUInt64(BigInt a, BigInt b)
    {
        var r = BigInt.AsUintN(64, a) + BigInt.AsUintN(64, b);
        if (r > BigInt.UInt64Max) throw new OverflowException();
        return BigInt.AsIntN(64, r);
    }

    [Jazor(Op.Import, RuntimeOp.SubOvfI8)]
    public static BigInt SubtractCheckedInt64(BigInt a, BigInt b)
    {
        var r = BigInt.AsIntN(64, a) - BigInt.AsIntN(64, b);
        if (r < BigInt.Int64Min || r > BigInt.Int64Max) throw new OverflowException();
        return BigInt.AsIntN(64, r);
    }

    [Jazor(Op.Import, RuntimeOp.SubOvfU8)]
    public static BigInt SubtractCheckedUInt64(BigInt a, BigInt b)
    {
        var r = BigInt.AsUintN(64, a) - BigInt.AsUintN(64, b);
        if (r < BigInt.Zero) throw new OverflowException();
        return BigInt.AsIntN(64, r);
    }

    [Jazor(Op.Import, RuntimeOp.MulOvfI8)]
    public static BigInt MultiplyCheckedInt64(BigInt a, BigInt b)
    {
        var r = BigInt.AsIntN(64, a) * BigInt.AsIntN(64, b);
        if (r < BigInt.Int64Min || r > BigInt.Int64Max) throw new OverflowException();
        return r;
    }

    [Jazor(Op.Import, RuntimeOp.MulOvfU8)]
    public static BigInt MultiplyCheckedUInt64(BigInt a, BigInt b)
    {
        var r = BigInt.AsUintN(64, a) * BigInt.AsUintN(64, b);
        if (r > BigInt.UInt64Max) throw new OverflowException();
        return BigInt.AsIntN(64, r);
    }

    [Jazor(Op.Import, RuntimeOp.ConvFloatI8)]
    public static BigInt FloatToInt64(double x)
    {
        if (SharpJs.Web.Number.IsNaN(x)) return BigInt.Zero;
        if (x <= -9223372036854775808d) return BigInt.Int64Min;
        if (x >= 9223372036854775808d) return BigInt.Int64Max;
        return BigInt.From(JsRuntime.Trunc(x));
    }

    [Jazor(Op.Import, RuntimeOp.ConvFloatU8)]
    public static BigInt FloatToUInt64(double x)
    {
        if (SharpJs.Web.Number.IsNaN(x) || x <= 0) return BigInt.Zero;
        if (x >= 18446744073709551616d) return BigInt.AsIntN(64, BigInt.UInt64Max);
        return BigInt.AsIntN(64, BigInt.From(JsRuntime.Trunc(x)));
    }

    // CoreCLR saturates to the target width before placing the bits on the I4 stack.
    [Jazor(Op.Import, RuntimeOp.ConvFloatI4)]
    public static int FloatToInt32(double x, double min, double max)
    {
        if (x < min) return JsRuntime.ToInt32(min);
        if (x > max) return JsRuntime.ToInt32(max);
        return JsRuntime.ToInt32(x); // Also truncates fractions and maps NaN to zero.
    }

    [Jazor(Op.Import, RuntimeOp.ConvOvf)]
    public static object? ConvertChecked(object? val, object? min, object? max, bool isBigInt)
    {
        if (isBigInt)
        {
            if (JsRuntime.Equal(JsRuntime.TypeOf(val), "number"))
            {
                if (!JsRuntime.IsFiniteObject(val)) throw new OverflowException();
                var t = JsRuntime.Trunc(JsRuntime.ToNumber(val));
                if (t == 0) return BigInt.Zero;
                var bi = BigInt.From(t);
                var minB = JsRuntime.ToBigInt(min);
                var maxB = JsRuntime.ToBigInt(max);
                if (bi < minB || bi > maxB) throw new OverflowException();
                return BigInt.AsIntN(64, bi);
            }
            var valueB = JsRuntime.ToBigInt(val);
            var minBig = JsRuntime.ToBigInt(min);
            var maxBig = JsRuntime.ToBigInt(max);
            if (valueB < minBig || valueB > maxBig) throw new OverflowException();
            return BigInt.AsIntN(64, valueB);
        }
        if (JsRuntime.Equal(JsRuntime.TypeOf(val), "bigint"))
        {
            var valueB = JsRuntime.ToBigInt(val);
            var minB = JsRuntime.ToBigInt(min);
            var maxB = JsRuntime.ToBigInt(max);
            if (valueB < minB || valueB > maxB) throw new OverflowException();
            return JsRuntime.ToI32Object(BigInt.ToNumber(valueB));
        }
        if (!JsRuntime.IsFiniteObject(val)) throw new OverflowException();
        var tValue = JsRuntime.Trunc(JsRuntime.ToNumber(val));
        if (tValue < JsRuntime.ToNumber(min) || tValue > JsRuntime.ToNumber(max)) throw new OverflowException();
        return JsRuntime.ToI32Object(tValue);
    }
}
