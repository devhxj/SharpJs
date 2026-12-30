using SharpJs.BCL.Contracts;
using SharpJs.Web;

namespace SharpJs.BCL;

/// <summary>实现 CIL 整数运算、溢出检查与浮点转换，保留操作数的位宽和符号。</summary>
[SharpJs.Web.Chunk("bcl/NumericModule.js")]
internal static partial class NumericModule
{
    [Jazor(Op.Import, "instance string System.Int32::ToString(System.IFormatProvider)",
        DifferentialCase = "language:bcl/DecimalRounding.cs")]
    public static string IntegerText(object? receiver, object? provider)
    {
        CultureInfoModule.RequireInvariant(provider);
        return JsRuntime.ObjectText(RuntimeModule.Deref(receiver));
    }

    // 实例相等和顺序遵循 CLR 浮点比较器，两个 NaN 相等且排在其他数之前。CIL 的 == 仍遵循 IEEE 754。
    [Jazor(Op.Import, "instance int32 System.Single::CompareTo(float32)", DifferentialCase = "language:bcl/FloatingOrder.cs")]
    [Jazor(Op.Import, "instance int32 System.Double::CompareTo(float64)", DifferentialCase = "language:bcl/FloatingOrder.cs")]
    public static int CompareFloat(object? left, object? right) =>
        NullableModule.NullableCompare(RuntimeModule.Deref(left), right);

    [Jazor(Op.Import, "instance bool System.Single::Equals(float32)", DifferentialCase = "language:bcl/FloatingOrder.cs")]
    [Jazor(Op.Import, "instance bool System.Double::Equals(float64)", DifferentialCase = "language:bcl/FloatingOrder.cs")]
    public static bool EqualFloat(object? left, object? right) => CompareFloat(left, right) == 0;

    [Jazor(Op.Import, RuntimeOp.CheckFinite)]
    public static double CheckFinite(double number)
    {
        if (!JsRuntime.IsFinite(number)) throw new OverflowException();
        return number;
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

    // i8 也是 number。仅在无符号指令处恢复高位，不能用 JS 的 |0 来做整数除法。
    internal static double Unsigned(double value) => value < 0 ? value + 18446744073709551616d : value;

    internal static double Signed(double value) => value < 9223372036854775808d ? value :
        value >= 18446744073709551616d ? -1 : value - 18446744073709551616d;

    [Jazor(Op.Import, RuntimeOp.DivI8)]
    public static double DivideInt64(double a, double b)
    {
        if (b == 0) throw new DivideByZeroException();
        if (a == long.MinValue && b == -1) throw new OverflowException();
        return JsRuntime.Trunc(a / b);
    }

    [Jazor(Op.Import, RuntimeOp.RemI8)]
    public static double RemainderInt64(double a, double b)
    {
        if (b == 0) throw new DivideByZeroException();
        if (a == long.MinValue && b == -1) throw new OverflowException();
        return a % b;
    }

    [Jazor(Op.Import, RuntimeOp.DivU8)]
    public static double DivideUInt64(double a, double b)
    {
        if (b == 0) throw new DivideByZeroException();
        return IntegerResult(UnsignedBits(a) / UnsignedBits(b));
    }

    [Jazor(Op.Import, RuntimeOp.RemU8)]
    public static double RemainderUInt64(double a, double b)
    {
        if (b == 0) throw new DivideByZeroException();
        return IntegerResult(UnsignedBits(a) % UnsignedBits(b));
    }

    [Jazor(Op.Import, RuntimeOp.AddOvfI4)]
    public static int AddCheckedInt32(int a, int b)
    {
        var r = (double)a + b;
        if (r < int.MinValue || r > int.MaxValue) throw new OverflowException();
        return JsRuntime.ToInt32(r);
    }

    // 无符号运算先在 number 域检查溢出，再还原 CIL i4 位模式。调用方将结果
    // 重新解释为 int 时没有 conv 指令，不能让正的 0x80000000 越过这个边界。
    private static uint CheckedUInt32(double value)
    {
        if (value < 0 || value > uint.MaxValue) throw new OverflowException();
        return unchecked((uint)JsRuntime.ToInt32(value));
    }

    [Jazor(Op.Import, RuntimeOp.AddOvfU4)]
    public static uint AddCheckedUInt32(uint a, uint b) => CheckedUInt32((double)a + b);

    [Jazor(Op.Import, RuntimeOp.SubOvfI4)]
    public static int SubtractCheckedInt32(int a, int b)
    {
        var r = (double)a - b;
        if (r < int.MinValue || r > int.MaxValue) throw new OverflowException();
        return JsRuntime.ToInt32(r);
    }

    [Jazor(Op.Import, RuntimeOp.SubOvfU4)]
    public static uint SubtractCheckedUInt32(uint a, uint b) => CheckedUInt32((double)a - b);

    [Jazor(Op.Import, RuntimeOp.MulOvfI4)]
    public static int MultiplyCheckedInt32(int a, int b)
    {
        var r = (double)a * b;
        if (r < int.MinValue || r > int.MaxValue) throw new OverflowException();
        return JsRuntime.ToInt32(r);
    }

    [Jazor(Op.Import, RuntimeOp.MulOvfU4)]
    public static uint MultiplyCheckedUInt32(uint a, uint b) => CheckedUInt32((double)a * b);

    // 受检操作必须先判断越界。不能先把负槽变成 2^64 + x 的浮点数，这一步会吞掉低位。
    // 正上界舍入为 2^63，在有符号输入域中将它解释为最接近的可用整数。
    internal static BigInt SignedBits(double value) => value == long.MaxValue ? BigInt.Int64Max : BigInt.From(value);
    internal static BigInt UnsignedBits(double value) => BigInt.AsUintN(64, SignedBits(value));
    private static double IntegerResult(BigInt value) => BigInt.ToNumber(BigInt.AsIntN(64, value));

    private static double CheckedInt64(BigInt value)
    {
        if (value < BigInt.Int64Min || value > BigInt.Int64Max) throw new OverflowException();
        return BigInt.ToNumber(value);
    }

    private static double CheckedUInt64(BigInt value)
    {
        if (value < BigInt.Zero || value > BigInt.UInt64Max) throw new OverflowException();
        return IntegerResult(value);
    }

    [Jazor(Op.Import, RuntimeOp.AddOvfI8)]
    public static double AddCheckedInt64(double a, double b) => CheckedInt64(SignedBits(a) + SignedBits(b));

    [Jazor(Op.Import, RuntimeOp.AddOvfU8)]
    public static double AddCheckedUInt64(double a, double b) => CheckedUInt64(UnsignedBits(a) + UnsignedBits(b));

    [Jazor(Op.Import, RuntimeOp.SubOvfI8)]
    public static double SubtractCheckedInt64(double a, double b) => CheckedInt64(SignedBits(a) - SignedBits(b));

    [Jazor(Op.Import, RuntimeOp.SubOvfU8)]
    public static double SubtractCheckedUInt64(double a, double b) => CheckedUInt64(UnsignedBits(a) - UnsignedBits(b));

    [Jazor(Op.Import, RuntimeOp.MulOvfI8)]
    public static double MultiplyCheckedInt64(double a, double b) => CheckedInt64(SignedBits(a) * SignedBits(b));

    [Jazor(Op.Import, RuntimeOp.MulOvfU8)]
    public static double MultiplyCheckedUInt64(double a, double b) => CheckedUInt64(UnsignedBits(a) * UnsignedBits(b));

    [Jazor(Op.Import, RuntimeOp.ConvFloatI8)]
    public static double FloatToInt64(double x)
    {
        if (SharpJs.Web.Number.IsNaN(x)) return 0;
        if (x <= long.MinValue) return long.MinValue;
        if (x >= long.MaxValue) return long.MaxValue;
        return JsRuntime.Trunc(x);
    }

    [Jazor(Op.Import, RuntimeOp.ConvFloatU8)]
    public static double FloatToUInt64(double x) =>
        SharpJs.Web.Number.IsNaN(x) || x <= 0 ? 0 : Signed(JsRuntime.Trunc(x));

    // CoreCLR saturates to the target width before placing the bits on the I4 stack.
    [Jazor(Op.Import, RuntimeOp.ConvFloatI4)]
    public static int FloatToInt32(double x, double min, double max)
    {
        if (x < min) return JsRuntime.ToInt32(min);
        if (x > max) return JsRuntime.ToInt32(max);
        return JsRuntime.ToInt32(x); // Also truncates fractions and maps NaN to zero.
    }

    [Jazor(Op.Import, RuntimeOp.ConvOvf)]
    public static double ConvertChecked(double value, double min, double max, bool wide, bool exclusiveLimit)
    {
        if (!JsRuntime.IsFinite(value)) throw new OverflowException();
        var integer = JsRuntime.Trunc(value);
        // 转为 number 后 Int64.MaxValue 和 2^63 完全相同。整数来源保留可表示的上界，
        // 浮点来源的 2^63（无符号为 2^64）则已经越界。
        if (integer < min || (exclusiveLimit ? integer >= max : integer > max)) throw new OverflowException();
        if (!wide) return JsRuntime.ToInt32(integer);
        // 整数源已经是有符号存储槽。仅从浮点数进入无符号 64 位存储才需要恢复高位。
        return min == 0 && exclusiveLimit ? Signed(integer) : integer;
    }
}
