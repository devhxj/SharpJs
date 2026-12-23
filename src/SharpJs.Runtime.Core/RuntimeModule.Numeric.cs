using SharpJs.Web;

namespace SharpJs.Runtime.Core;

public static partial class RuntimeModule
{
    public static int __sjs_i32Div(int a, int b)
    {
        if (b == 0) __sjs_throw("System.DivideByZeroException", "Attempted to divide by zero.", null);
        if (a == int.MinValue && b == -1) __sjs_throw("System.OverflowException", "Arithmetic operation resulted in an overflow.", null);
        return JsRuntime.I32DivRaw(a, b);
    }

    public static int __sjs_i32Rem(int a, int b)
    {
        if (b == 0) __sjs_throw("System.DivideByZeroException", "Attempted to divide by zero.", null);
        if (a == int.MinValue && b == -1) __sjs_throw("System.OverflowException", "Arithmetic operation resulted in an overflow.", null);
        return JsRuntime.I32RemRaw(a, b);
    }

    public static uint __sjs_u32Div(uint a, uint b)
    {
        if (b == 0) __sjs_throw("System.DivideByZeroException", "Attempted to divide by zero.", null);
        return (uint)JsRuntime.U32DivRaw(a, b);
    }

    public static uint __sjs_u32Rem(uint a, uint b)
    {
        if (b == 0) __sjs_throw("System.DivideByZeroException", "Attempted to divide by zero.", null);
        return (uint)JsRuntime.U32RemRaw(a, b);
    }

    public static JsBigInt __sjs_i64Div(JsBigInt a, JsBigInt b)
    {
        a = JsBigInt.AsIntN(64, a);
        b = JsBigInt.AsIntN(64, b);
        if (JsBigInt.Equal(b, JsBigInt.Zero)) __sjs_throw("System.DivideByZeroException", "Attempted to divide by zero.", null);
        if (JsBigInt.Equal(a, JsBigInt.Int64Min) && JsBigInt.Equal(b, JsBigInt.MinusOne)) __sjs_throw("System.OverflowException", "Arithmetic operation resulted in an overflow.", null);
        return JsBigInt.AsIntN(64, a / b);
    }

    public static JsBigInt __sjs_i64Rem(JsBigInt a, JsBigInt b)
    {
        a = JsBigInt.AsIntN(64, a);
        b = JsBigInt.AsIntN(64, b);
        if (JsBigInt.Equal(b, JsBigInt.Zero)) __sjs_throw("System.DivideByZeroException", "Attempted to divide by zero.", null);
        if (JsBigInt.Equal(a, JsBigInt.Int64Min) && JsBigInt.Equal(b, JsBigInt.MinusOne)) __sjs_throw("System.OverflowException", "Arithmetic operation resulted in an overflow.", null);
        return JsBigInt.AsIntN(64, a % b);
    }

    public static JsBigInt __sjs_u64Div(JsBigInt a, JsBigInt b)
    {
        var x = JsBigInt.AsUintN(64, a);
        var y = JsBigInt.AsUintN(64, b);
        if (JsBigInt.Equal(y, JsBigInt.Zero)) __sjs_throw("System.DivideByZeroException", "Attempted to divide by zero.", null);
        return JsBigInt.AsIntN(64, x / y);
    }

    public static JsBigInt __sjs_u64Rem(JsBigInt a, JsBigInt b)
    {
        var x = JsBigInt.AsUintN(64, a);
        var y = JsBigInt.AsUintN(64, b);
        if (JsBigInt.Equal(y, JsBigInt.Zero)) __sjs_throw("System.DivideByZeroException", "Attempted to divide by zero.", null);
        return JsBigInt.AsIntN(64, x % y);
    }

    public static int __sjs_i32AddOvf(int a, int b)
    {
        var r = (double)a + b;
        if (r < int.MinValue || r > int.MaxValue) __sjs_throw("System.OverflowException", "Arithmetic operation resulted in an overflow.", null);
        return JsRuntime.ToInt32(r);
    }

    public static uint __sjs_u32AddOvf(uint a, uint b)
    {
        var r = (double)a + b;
        if (r > uint.MaxValue) __sjs_throw("System.OverflowException", "Arithmetic operation resulted in an overflow.", null);
        return JsRuntime.ToUInt32(r);
    }

    public static int __sjs_i32SubOvf(int a, int b)
    {
        var r = (double)a - b;
        if (r < int.MinValue || r > int.MaxValue) __sjs_throw("System.OverflowException", "Arithmetic operation resulted in an overflow.", null);
        return JsRuntime.ToInt32(r);
    }

    public static uint __sjs_u32SubOvf(uint a, uint b)
    {
        var r = (double)a - b;
        if (r < 0) __sjs_throw("System.OverflowException", "Arithmetic operation resulted in an overflow.", null);
        return JsRuntime.ToUInt32(r);
    }

    public static int __sjs_i32MulOvf(int a, int b)
    {
        var r = (double)a * b;
        if (r < int.MinValue || r > int.MaxValue) __sjs_throw("System.OverflowException", "Arithmetic operation resulted in an overflow.", null);
        return JsRuntime.ToInt32(r);
    }

    public static uint __sjs_u32MulOvf(uint a, uint b)
    {
        var r = (double)a * b;
        if (r > uint.MaxValue) __sjs_throw("System.OverflowException", "Arithmetic operation resulted in an overflow.", null);
        return JsRuntime.ToUInt32(r);
    }

    public static JsBigInt __sjs_i64AddOvf(JsBigInt a, JsBigInt b)
    {
        var r = JsBigInt.AsIntN(64, a) + JsBigInt.AsIntN(64, b);
        if (r < JsBigInt.Int64Min || r > JsBigInt.Int64Max) __sjs_throw("System.OverflowException", "Arithmetic operation resulted in an overflow.", null);
        return JsBigInt.AsIntN(64, r);
    }

    public static JsBigInt __sjs_u64AddOvf(JsBigInt a, JsBigInt b)
    {
        var r = JsBigInt.AsUintN(64, a) + JsBigInt.AsUintN(64, b);
        if (r > JsBigInt.UInt64Max) __sjs_throw("System.OverflowException", "Arithmetic operation resulted in an overflow.", null);
        return JsBigInt.AsIntN(64, r);
    }

    public static JsBigInt __sjs_i64SubOvf(JsBigInt a, JsBigInt b)
    {
        var r = JsBigInt.AsIntN(64, a) - JsBigInt.AsIntN(64, b);
        if (r < JsBigInt.Int64Min || r > JsBigInt.Int64Max) __sjs_throw("System.OverflowException", "Arithmetic operation resulted in an overflow.", null);
        return JsBigInt.AsIntN(64, r);
    }

    public static JsBigInt __sjs_u64SubOvf(JsBigInt a, JsBigInt b)
    {
        var r = JsBigInt.AsUintN(64, a) - JsBigInt.AsUintN(64, b);
        if (r < JsBigInt.Zero) __sjs_throw("System.OverflowException", "Arithmetic operation resulted in an overflow.", null);
        return JsBigInt.AsIntN(64, r);
    }

    public static JsBigInt __sjs_i64MulOvf(JsBigInt a, JsBigInt b)
    {
        var r = JsBigInt.AsIntN(64, a) * JsBigInt.AsIntN(64, b);
        if (r < JsBigInt.Int64Min || r > JsBigInt.Int64Max) __sjs_throw("System.OverflowException", "Arithmetic operation resulted in an overflow.", null);
        return r;
    }

    public static JsBigInt __sjs_u64MulOvf(JsBigInt a, JsBigInt b)
    {
        var r = JsBigInt.AsUintN(64, a) * JsBigInt.AsUintN(64, b);
        if (r > JsBigInt.UInt64Max) __sjs_throw("System.OverflowException", "Arithmetic operation resulted in an overflow.", null);
        return JsBigInt.AsIntN(64, r);
    }

    public static JsBigInt __sjs_floatToI64(double x)
    {
        if (SharpJs.Web.Number.IsNaN(x)) return JsBigInt.Zero;
        if (x <= -9223372036854775808d) return JsBigInt.Int64Min;
        if (x >= 9223372036854775808d) return JsBigInt.Int64Max;
        return JsBigInt.From(JsRuntime.Trunc(x));
    }

    public static JsBigInt __sjs_floatToU64(double x)
    {
        if (SharpJs.Web.Number.IsNaN(x) || x <= 0) return JsBigInt.Zero;
        if (x >= 18446744073709551616d) return JsBigInt.AsIntN(64, JsBigInt.UInt64Max);
        return JsBigInt.AsIntN(64, JsBigInt.From(JsRuntime.Trunc(x)));
    }

    // CoreCLR saturates to the target width before placing the bits on the I4 stack.
    public static int __sjs_floatToI32(double x, double min, double max)
    {
        if (x < min) return JsRuntime.ToInt32(min);
        if (x > max) return JsRuntime.ToInt32(max);
        return JsRuntime.ToInt32(x); // Also truncates fractions and maps NaN to zero.
    }

    public static object? __sjs_convOvf(object? val, object? min, object? max, bool isBigInt)
    {
        if (isBigInt)
        {
            if (SharpJs.Web.String.Equal(JsRuntime.TypeOf(val), "number"))
            {
                if (!JsRuntime.IsFiniteObject(val)) __sjs_throw("System.OverflowException", "Arithmetic operation resulted in an overflow.", null);
                var t = JsRuntime.Trunc(JsRuntime.ToNumber(val));
                if (t == 0) return JsBigInt.Zero;
                var bi = JsBigInt.From(t);
                var minB = JsRuntime.ToBigInt(min);
                var maxB = JsRuntime.ToBigInt(max);
                if (bi < minB || bi > maxB) __sjs_throw("System.OverflowException", "Arithmetic operation resulted in an overflow.", null);
                return JsBigInt.AsIntN(64, bi);
            }
            var valueB = JsRuntime.ToBigInt(val);
            var minBig = JsRuntime.ToBigInt(min);
            var maxBig = JsRuntime.ToBigInt(max);
            if (valueB < minBig || valueB > maxBig) __sjs_throw("System.OverflowException", "Arithmetic operation resulted in an overflow.", null);
            return JsBigInt.AsIntN(64, valueB);
        }
        if (SharpJs.Web.String.Equal(JsRuntime.TypeOf(val), "bigint"))
        {
            var valueB = JsRuntime.ToBigInt(val);
            var minB = JsRuntime.ToBigInt(min);
            var maxB = JsRuntime.ToBigInt(max);
            if (valueB < minB || valueB > maxB) __sjs_throw("System.OverflowException", "Arithmetic operation resulted in an overflow.", null);
            return JsRuntime.ToI32Object(JsBigInt.ToNumber(valueB));
        }
        if (!JsRuntime.IsFiniteObject(val)) __sjs_throw("System.OverflowException", "Arithmetic operation resulted in an overflow.", null);
        var tValue = JsRuntime.Trunc(JsRuntime.ToNumber(val));
        if (tValue < JsRuntime.ToNumber(min) || tValue > JsRuntime.ToNumber(max)) __sjs_throw("System.OverflowException", "Arithmetic operation resulted in an overflow.", null);
        return JsRuntime.ToI32Object(tValue);
    }
}
