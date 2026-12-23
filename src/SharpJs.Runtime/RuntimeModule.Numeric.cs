using SharpJs.Web;

namespace SharpJs.Runtime;

public static partial class RuntimeModule
{
    [ESName("__sjs_i32Div")]
    public static int DivideInt32(int a, int b)
    {
        if (b == 0) ThrowException("System.DivideByZeroException", "Attempted to divide by zero.", null);
        if (a == int.MinValue && b == -1) ThrowException("System.OverflowException", "Arithmetic operation resulted in an overflow.", null);
        return JsRuntime.I32DivRaw(a, b);
    }

    [ESName("__sjs_i32Rem")]
    public static int RemainderInt32(int a, int b)
    {
        if (b == 0) ThrowException("System.DivideByZeroException", "Attempted to divide by zero.", null);
        if (a == int.MinValue && b == -1) ThrowException("System.OverflowException", "Arithmetic operation resulted in an overflow.", null);
        return JsRuntime.I32RemRaw(a, b);
    }

    [ESName("__sjs_u32Div")]
    public static uint DivideUInt32(uint a, uint b)
    {
        if (b == 0) ThrowException("System.DivideByZeroException", "Attempted to divide by zero.", null);
        return (uint)JsRuntime.U32DivRaw(a, b);
    }

    [ESName("__sjs_u32Rem")]
    public static uint RemainderUInt32(uint a, uint b)
    {
        if (b == 0) ThrowException("System.DivideByZeroException", "Attempted to divide by zero.", null);
        return (uint)JsRuntime.U32RemRaw(a, b);
    }

    [ESName("__sjs_i64Div")]
    public static JsBigInt DivideInt64(JsBigInt a, JsBigInt b)
    {
        a = JsBigInt.AsIntN(64, a);
        b = JsBigInt.AsIntN(64, b);
        if (JsBigInt.Equal(b, JsBigInt.Zero)) ThrowException("System.DivideByZeroException", "Attempted to divide by zero.", null);
        if (JsBigInt.Equal(a, JsBigInt.Int64Min) && JsBigInt.Equal(b, JsBigInt.MinusOne)) ThrowException("System.OverflowException", "Arithmetic operation resulted in an overflow.", null);
        return JsBigInt.AsIntN(64, a / b);
    }

    [ESName("__sjs_i64Rem")]
    public static JsBigInt RemainderInt64(JsBigInt a, JsBigInt b)
    {
        a = JsBigInt.AsIntN(64, a);
        b = JsBigInt.AsIntN(64, b);
        if (JsBigInt.Equal(b, JsBigInt.Zero)) ThrowException("System.DivideByZeroException", "Attempted to divide by zero.", null);
        if (JsBigInt.Equal(a, JsBigInt.Int64Min) && JsBigInt.Equal(b, JsBigInt.MinusOne)) ThrowException("System.OverflowException", "Arithmetic operation resulted in an overflow.", null);
        return JsBigInt.AsIntN(64, a % b);
    }

    [ESName("__sjs_u64Div")]
    public static JsBigInt DivideUInt64(JsBigInt a, JsBigInt b)
    {
        var x = JsBigInt.AsUintN(64, a);
        var y = JsBigInt.AsUintN(64, b);
        if (JsBigInt.Equal(y, JsBigInt.Zero)) ThrowException("System.DivideByZeroException", "Attempted to divide by zero.", null);
        return JsBigInt.AsIntN(64, x / y);
    }

    [ESName("__sjs_u64Rem")]
    public static JsBigInt RemainderUInt64(JsBigInt a, JsBigInt b)
    {
        var x = JsBigInt.AsUintN(64, a);
        var y = JsBigInt.AsUintN(64, b);
        if (JsBigInt.Equal(y, JsBigInt.Zero)) ThrowException("System.DivideByZeroException", "Attempted to divide by zero.", null);
        return JsBigInt.AsIntN(64, x % y);
    }

    [ESName("__sjs_i32AddOvf")]
    public static int AddCheckedInt32(int a, int b)
    {
        var r = (double)a + b;
        if (r < int.MinValue || r > int.MaxValue) ThrowException("System.OverflowException", "Arithmetic operation resulted in an overflow.", null);
        return JsRuntime.ToInt32(r);
    }

    [ESName("__sjs_u32AddOvf")]
    public static uint AddCheckedUInt32(uint a, uint b)
    {
        var r = (double)a + b;
        if (r > uint.MaxValue) ThrowException("System.OverflowException", "Arithmetic operation resulted in an overflow.", null);
        return JsRuntime.ToUInt32(r);
    }

    [ESName("__sjs_i32SubOvf")]
    public static int SubtractCheckedInt32(int a, int b)
    {
        var r = (double)a - b;
        if (r < int.MinValue || r > int.MaxValue) ThrowException("System.OverflowException", "Arithmetic operation resulted in an overflow.", null);
        return JsRuntime.ToInt32(r);
    }

    [ESName("__sjs_u32SubOvf")]
    public static uint SubtractCheckedUInt32(uint a, uint b)
    {
        var r = (double)a - b;
        if (r < 0) ThrowException("System.OverflowException", "Arithmetic operation resulted in an overflow.", null);
        return JsRuntime.ToUInt32(r);
    }

    [ESName("__sjs_i32MulOvf")]
    public static int MultiplyCheckedInt32(int a, int b)
    {
        var r = (double)a * b;
        if (r < int.MinValue || r > int.MaxValue) ThrowException("System.OverflowException", "Arithmetic operation resulted in an overflow.", null);
        return JsRuntime.ToInt32(r);
    }

    [ESName("__sjs_u32MulOvf")]
    public static uint MultiplyCheckedUInt32(uint a, uint b)
    {
        var r = (double)a * b;
        if (r > uint.MaxValue) ThrowException("System.OverflowException", "Arithmetic operation resulted in an overflow.", null);
        return JsRuntime.ToUInt32(r);
    }

    [ESName("__sjs_i64AddOvf")]
    public static JsBigInt AddCheckedInt64(JsBigInt a, JsBigInt b)
    {
        var r = JsBigInt.AsIntN(64, a) + JsBigInt.AsIntN(64, b);
        if (r < JsBigInt.Int64Min || r > JsBigInt.Int64Max) ThrowException("System.OverflowException", "Arithmetic operation resulted in an overflow.", null);
        return JsBigInt.AsIntN(64, r);
    }

    [ESName("__sjs_u64AddOvf")]
    public static JsBigInt AddCheckedUInt64(JsBigInt a, JsBigInt b)
    {
        var r = JsBigInt.AsUintN(64, a) + JsBigInt.AsUintN(64, b);
        if (r > JsBigInt.UInt64Max) ThrowException("System.OverflowException", "Arithmetic operation resulted in an overflow.", null);
        return JsBigInt.AsIntN(64, r);
    }

    [ESName("__sjs_i64SubOvf")]
    public static JsBigInt SubtractCheckedInt64(JsBigInt a, JsBigInt b)
    {
        var r = JsBigInt.AsIntN(64, a) - JsBigInt.AsIntN(64, b);
        if (r < JsBigInt.Int64Min || r > JsBigInt.Int64Max) ThrowException("System.OverflowException", "Arithmetic operation resulted in an overflow.", null);
        return JsBigInt.AsIntN(64, r);
    }

    [ESName("__sjs_u64SubOvf")]
    public static JsBigInt SubtractCheckedUInt64(JsBigInt a, JsBigInt b)
    {
        var r = JsBigInt.AsUintN(64, a) - JsBigInt.AsUintN(64, b);
        if (r < JsBigInt.Zero) ThrowException("System.OverflowException", "Arithmetic operation resulted in an overflow.", null);
        return JsBigInt.AsIntN(64, r);
    }

    [ESName("__sjs_i64MulOvf")]
    public static JsBigInt MultiplyCheckedInt64(JsBigInt a, JsBigInt b)
    {
        var r = JsBigInt.AsIntN(64, a) * JsBigInt.AsIntN(64, b);
        if (r < JsBigInt.Int64Min || r > JsBigInt.Int64Max) ThrowException("System.OverflowException", "Arithmetic operation resulted in an overflow.", null);
        return r;
    }

    [ESName("__sjs_u64MulOvf")]
    public static JsBigInt MultiplyCheckedUInt64(JsBigInt a, JsBigInt b)
    {
        var r = JsBigInt.AsUintN(64, a) * JsBigInt.AsUintN(64, b);
        if (r > JsBigInt.UInt64Max) ThrowException("System.OverflowException", "Arithmetic operation resulted in an overflow.", null);
        return JsBigInt.AsIntN(64, r);
    }

    [ESName("__sjs_floatToI64")]
    public static JsBigInt FloatToInt64(double x)
    {
        if (SharpJs.Web.Number.IsNaN(x)) return JsBigInt.Zero;
        if (x <= -9223372036854775808d) return JsBigInt.Int64Min;
        if (x >= 9223372036854775808d) return JsBigInt.Int64Max;
        return JsBigInt.From(JsRuntime.Trunc(x));
    }

    [ESName("__sjs_floatToU64")]
    public static JsBigInt FloatToUInt64(double x)
    {
        if (SharpJs.Web.Number.IsNaN(x) || x <= 0) return JsBigInt.Zero;
        if (x >= 18446744073709551616d) return JsBigInt.AsIntN(64, JsBigInt.UInt64Max);
        return JsBigInt.AsIntN(64, JsBigInt.From(JsRuntime.Trunc(x)));
    }

    // CoreCLR saturates to the target width before placing the bits on the I4 stack.
    [ESName("__sjs_floatToI32")]
    public static int FloatToInt32(double x, double min, double max)
    {
        if (x < min) return JsRuntime.ToInt32(min);
        if (x > max) return JsRuntime.ToInt32(max);
        return JsRuntime.ToInt32(x); // Also truncates fractions and maps NaN to zero.
    }

    [ESName("__sjs_convOvf")]
    public static object? ConvertChecked(object? val, object? min, object? max, bool isBigInt)
    {
        if (isBigInt)
        {
            if (SharpJs.Web.String.Equal(JsRuntime.TypeOf(val), "number"))
            {
                if (!JsRuntime.IsFiniteObject(val)) ThrowException("System.OverflowException", "Arithmetic operation resulted in an overflow.", null);
                var t = JsRuntime.Trunc(JsRuntime.ToNumber(val));
                if (t == 0) return JsBigInt.Zero;
                var bi = JsBigInt.From(t);
                var minB = JsRuntime.ToBigInt(min);
                var maxB = JsRuntime.ToBigInt(max);
                if (bi < minB || bi > maxB) ThrowException("System.OverflowException", "Arithmetic operation resulted in an overflow.", null);
                return JsBigInt.AsIntN(64, bi);
            }
            var valueB = JsRuntime.ToBigInt(val);
            var minBig = JsRuntime.ToBigInt(min);
            var maxBig = JsRuntime.ToBigInt(max);
            if (valueB < minBig || valueB > maxBig) ThrowException("System.OverflowException", "Arithmetic operation resulted in an overflow.", null);
            return JsBigInt.AsIntN(64, valueB);
        }
        if (SharpJs.Web.String.Equal(JsRuntime.TypeOf(val), "bigint"))
        {
            var valueB = JsRuntime.ToBigInt(val);
            var minB = JsRuntime.ToBigInt(min);
            var maxB = JsRuntime.ToBigInt(max);
            if (valueB < minB || valueB > maxB) ThrowException("System.OverflowException", "Arithmetic operation resulted in an overflow.", null);
            return JsRuntime.ToI32Object(JsBigInt.ToNumber(valueB));
        }
        if (!JsRuntime.IsFiniteObject(val)) ThrowException("System.OverflowException", "Arithmetic operation resulted in an overflow.", null);
        var tValue = JsRuntime.Trunc(JsRuntime.ToNumber(val));
        if (tValue < JsRuntime.ToNumber(min) || tValue > JsRuntime.ToNumber(max)) ThrowException("System.OverflowException", "Arithmetic operation resulted in an overflow.", null);
        return JsRuntime.ToI32Object(tValue);
    }
}
