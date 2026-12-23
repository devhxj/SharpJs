using SharpJs.Web;

namespace SharpJs.Runtime;

public static partial class RuntimeModule
{
    [RuntimeIntrinsic(RuntimeOp.DivI4)]
    public static int DivideInt32(int a, int b)
    {
        if (b == 0) ThrowException("System.DivideByZeroException", "Attempted to divide by zero.", null);
        if (a == int.MinValue && b == -1) ThrowException("System.OverflowException", "Arithmetic operation resulted in an overflow.", null);
        return JsRuntime.I32DivRaw(a, b);
    }

    [RuntimeIntrinsic(RuntimeOp.RemI4)]
    public static int RemainderInt32(int a, int b)
    {
        if (b == 0) ThrowException("System.DivideByZeroException", "Attempted to divide by zero.", null);
        if (a == int.MinValue && b == -1) ThrowException("System.OverflowException", "Arithmetic operation resulted in an overflow.", null);
        return JsRuntime.I32RemRaw(a, b);
    }

    [RuntimeIntrinsic(RuntimeOp.DivU4)]
    public static uint DivideUInt32(uint a, uint b)
    {
        if (b == 0) ThrowException("System.DivideByZeroException", "Attempted to divide by zero.", null);
        return (uint)JsRuntime.U32DivRaw(a, b);
    }

    [RuntimeIntrinsic(RuntimeOp.RemU4)]
    public static uint RemainderUInt32(uint a, uint b)
    {
        if (b == 0) ThrowException("System.DivideByZeroException", "Attempted to divide by zero.", null);
        return (uint)JsRuntime.U32RemRaw(a, b);
    }

    [RuntimeIntrinsic(RuntimeOp.DivI8)]
    public static BigInt DivideInt64(BigInt a, BigInt b)
    {
        a = BigInt.AsIntN(64, a);
        b = BigInt.AsIntN(64, b);
        if (BigInt.Equal(b, BigInt.Zero)) ThrowException("System.DivideByZeroException", "Attempted to divide by zero.", null);
        if (BigInt.Equal(a, BigInt.Int64Min) && BigInt.Equal(b, BigInt.MinusOne)) ThrowException("System.OverflowException", "Arithmetic operation resulted in an overflow.", null);
        return BigInt.AsIntN(64, a / b);
    }

    [RuntimeIntrinsic(RuntimeOp.RemI8)]
    public static BigInt RemainderInt64(BigInt a, BigInt b)
    {
        a = BigInt.AsIntN(64, a);
        b = BigInt.AsIntN(64, b);
        if (BigInt.Equal(b, BigInt.Zero)) ThrowException("System.DivideByZeroException", "Attempted to divide by zero.", null);
        if (BigInt.Equal(a, BigInt.Int64Min) && BigInt.Equal(b, BigInt.MinusOne)) ThrowException("System.OverflowException", "Arithmetic operation resulted in an overflow.", null);
        return BigInt.AsIntN(64, a % b);
    }

    [RuntimeIntrinsic(RuntimeOp.DivU8)]
    public static BigInt DivideUInt64(BigInt a, BigInt b)
    {
        var x = BigInt.AsUintN(64, a);
        var y = BigInt.AsUintN(64, b);
        if (BigInt.Equal(y, BigInt.Zero)) ThrowException("System.DivideByZeroException", "Attempted to divide by zero.", null);
        return BigInt.AsIntN(64, x / y);
    }

    [RuntimeIntrinsic(RuntimeOp.RemU8)]
    public static BigInt RemainderUInt64(BigInt a, BigInt b)
    {
        var x = BigInt.AsUintN(64, a);
        var y = BigInt.AsUintN(64, b);
        if (BigInt.Equal(y, BigInt.Zero)) ThrowException("System.DivideByZeroException", "Attempted to divide by zero.", null);
        return BigInt.AsIntN(64, x % y);
    }

    [RuntimeIntrinsic(RuntimeOp.AddOvfI4)]
    public static int AddCheckedInt32(int a, int b)
    {
        var r = (double)a + b;
        if (r < int.MinValue || r > int.MaxValue) ThrowException("System.OverflowException", "Arithmetic operation resulted in an overflow.", null);
        return JsRuntime.ToInt32(r);
    }

    [RuntimeIntrinsic(RuntimeOp.AddOvfU4)]
    public static uint AddCheckedUInt32(uint a, uint b)
    {
        var r = (double)a + b;
        if (r > uint.MaxValue) ThrowException("System.OverflowException", "Arithmetic operation resulted in an overflow.", null);
        return JsRuntime.ToUInt32(r);
    }

    [RuntimeIntrinsic(RuntimeOp.SubOvfI4)]
    public static int SubtractCheckedInt32(int a, int b)
    {
        var r = (double)a - b;
        if (r < int.MinValue || r > int.MaxValue) ThrowException("System.OverflowException", "Arithmetic operation resulted in an overflow.", null);
        return JsRuntime.ToInt32(r);
    }

    [RuntimeIntrinsic(RuntimeOp.SubOvfU4)]
    public static uint SubtractCheckedUInt32(uint a, uint b)
    {
        var r = (double)a - b;
        if (r < 0) ThrowException("System.OverflowException", "Arithmetic operation resulted in an overflow.", null);
        return JsRuntime.ToUInt32(r);
    }

    [RuntimeIntrinsic(RuntimeOp.MulOvfI4)]
    public static int MultiplyCheckedInt32(int a, int b)
    {
        var r = (double)a * b;
        if (r < int.MinValue || r > int.MaxValue) ThrowException("System.OverflowException", "Arithmetic operation resulted in an overflow.", null);
        return JsRuntime.ToInt32(r);
    }

    [RuntimeIntrinsic(RuntimeOp.MulOvfU4)]
    public static uint MultiplyCheckedUInt32(uint a, uint b)
    {
        var r = (double)a * b;
        if (r > uint.MaxValue) ThrowException("System.OverflowException", "Arithmetic operation resulted in an overflow.", null);
        return JsRuntime.ToUInt32(r);
    }

    [RuntimeIntrinsic(RuntimeOp.AddOvfI8)]
    public static BigInt AddCheckedInt64(BigInt a, BigInt b)
    {
        var r = BigInt.AsIntN(64, a) + BigInt.AsIntN(64, b);
        if (r < BigInt.Int64Min || r > BigInt.Int64Max) ThrowException("System.OverflowException", "Arithmetic operation resulted in an overflow.", null);
        return BigInt.AsIntN(64, r);
    }

    [RuntimeIntrinsic(RuntimeOp.AddOvfU8)]
    public static BigInt AddCheckedUInt64(BigInt a, BigInt b)
    {
        var r = BigInt.AsUintN(64, a) + BigInt.AsUintN(64, b);
        if (r > BigInt.UInt64Max) ThrowException("System.OverflowException", "Arithmetic operation resulted in an overflow.", null);
        return BigInt.AsIntN(64, r);
    }

    [RuntimeIntrinsic(RuntimeOp.SubOvfI8)]
    public static BigInt SubtractCheckedInt64(BigInt a, BigInt b)
    {
        var r = BigInt.AsIntN(64, a) - BigInt.AsIntN(64, b);
        if (r < BigInt.Int64Min || r > BigInt.Int64Max) ThrowException("System.OverflowException", "Arithmetic operation resulted in an overflow.", null);
        return BigInt.AsIntN(64, r);
    }

    [RuntimeIntrinsic(RuntimeOp.SubOvfU8)]
    public static BigInt SubtractCheckedUInt64(BigInt a, BigInt b)
    {
        var r = BigInt.AsUintN(64, a) - BigInt.AsUintN(64, b);
        if (r < BigInt.Zero) ThrowException("System.OverflowException", "Arithmetic operation resulted in an overflow.", null);
        return BigInt.AsIntN(64, r);
    }

    [RuntimeIntrinsic(RuntimeOp.MulOvfI8)]
    public static BigInt MultiplyCheckedInt64(BigInt a, BigInt b)
    {
        var r = BigInt.AsIntN(64, a) * BigInt.AsIntN(64, b);
        if (r < BigInt.Int64Min || r > BigInt.Int64Max) ThrowException("System.OverflowException", "Arithmetic operation resulted in an overflow.", null);
        return r;
    }

    [RuntimeIntrinsic(RuntimeOp.MulOvfU8)]
    public static BigInt MultiplyCheckedUInt64(BigInt a, BigInt b)
    {
        var r = BigInt.AsUintN(64, a) * BigInt.AsUintN(64, b);
        if (r > BigInt.UInt64Max) ThrowException("System.OverflowException", "Arithmetic operation resulted in an overflow.", null);
        return BigInt.AsIntN(64, r);
    }

    [RuntimeIntrinsic(RuntimeOp.ConvFloatI8)]
    public static BigInt FloatToInt64(double x)
    {
        if (SharpJs.Web.Number.IsNaN(x)) return BigInt.Zero;
        if (x <= -9223372036854775808d) return BigInt.Int64Min;
        if (x >= 9223372036854775808d) return BigInt.Int64Max;
        return BigInt.From(JsRuntime.Trunc(x));
    }

    [RuntimeIntrinsic(RuntimeOp.ConvFloatU8)]
    public static BigInt FloatToUInt64(double x)
    {
        if (SharpJs.Web.Number.IsNaN(x) || x <= 0) return BigInt.Zero;
        if (x >= 18446744073709551616d) return BigInt.AsIntN(64, BigInt.UInt64Max);
        return BigInt.AsIntN(64, BigInt.From(JsRuntime.Trunc(x)));
    }

    // CoreCLR saturates to the target width before placing the bits on the I4 stack.
    [RuntimeIntrinsic(RuntimeOp.ConvFloatI4)]
    public static int FloatToInt32(double x, double min, double max)
    {
        if (x < min) return JsRuntime.ToInt32(min);
        if (x > max) return JsRuntime.ToInt32(max);
        return JsRuntime.ToInt32(x); // Also truncates fractions and maps NaN to zero.
    }

    [RuntimeIntrinsic(RuntimeOp.ConvOvf)]
    public static object? ConvertChecked(object? val, object? min, object? max, bool isBigInt)
    {
        if (isBigInt)
        {
            if (SharpJs.Web.String.Equal(JsRuntime.TypeOf(val), "number"))
            {
                if (!JsRuntime.IsFiniteObject(val)) ThrowException("System.OverflowException", "Arithmetic operation resulted in an overflow.", null);
                var t = JsRuntime.Trunc(JsRuntime.ToNumber(val));
                if (t == 0) return BigInt.Zero;
                var bi = BigInt.From(t);
                var minB = JsRuntime.ToBigInt(min);
                var maxB = JsRuntime.ToBigInt(max);
                if (bi < minB || bi > maxB) ThrowException("System.OverflowException", "Arithmetic operation resulted in an overflow.", null);
                return BigInt.AsIntN(64, bi);
            }
            var valueB = JsRuntime.ToBigInt(val);
            var minBig = JsRuntime.ToBigInt(min);
            var maxBig = JsRuntime.ToBigInt(max);
            if (valueB < minBig || valueB > maxBig) ThrowException("System.OverflowException", "Arithmetic operation resulted in an overflow.", null);
            return BigInt.AsIntN(64, valueB);
        }
        if (SharpJs.Web.String.Equal(JsRuntime.TypeOf(val), "bigint"))
        {
            var valueB = JsRuntime.ToBigInt(val);
            var minB = JsRuntime.ToBigInt(min);
            var maxB = JsRuntime.ToBigInt(max);
            if (valueB < minB || valueB > maxB) ThrowException("System.OverflowException", "Arithmetic operation resulted in an overflow.", null);
            return JsRuntime.ToI32Object(BigInt.ToNumber(valueB));
        }
        if (!JsRuntime.IsFiniteObject(val)) ThrowException("System.OverflowException", "Arithmetic operation resulted in an overflow.", null);
        var tValue = JsRuntime.Trunc(JsRuntime.ToNumber(val));
        if (tValue < JsRuntime.ToNumber(min) || tValue > JsRuntime.ToNumber(max)) ThrowException("System.OverflowException", "Arithmetic operation resulted in an overflow.", null);
        return JsRuntime.ToI32Object(tValue);
    }
}
