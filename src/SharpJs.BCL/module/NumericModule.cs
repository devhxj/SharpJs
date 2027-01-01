using SharpJs.BCL.Contracts;
using SharpJs.Web;

namespace SharpJs.BCL;

/// <summary>实现 CIL 整数运算、溢出检查与浮点转换，保留操作数的位宽和符号。</summary>
[SharpJs.Web.Chunk("bcl/NumericModule.js")]
internal static partial class NumericModule
{
    // CoreCLR 在原语分支递归调用自身，由 JIT 替换。Native 使用目标宿主的截断语义。
    // 只匹配闭合的 Int32，其他位宽和返回自定义整数的分支不能套用 ToInt32。
    [Jazor(Op.Inline, "generic<1> int32 System.Double::ConvertToIntegerNative(float64)", "__arg1 | 0",
        TargetAssembly = "System.Private.CoreLib", DifferentialCase = "NumericText.NativeInteger")]
    [Jazor(Op.Inline, "generic<1> int32 System.Single::ConvertToIntegerNative(float32)", "__arg1 | 0",
        TargetAssembly = "System.Private.CoreLib", DifferentialCase = "NumericText.NativeInteger")]
    public static extern int NativeIntegerFromFloat(double value);

    [Jazor(Op.Import, "instance string System.Int32::ToString(System.IFormatProvider)",
        DifferentialCase = "language:bcl/DecimalRounding.cs")]
    [Jazor(Op.Import, "instance string System.Int64::ToString(System.IFormatProvider)",
        DifferentialCase = "LibraryNumbers.Format")]
    [Jazor(Op.Import, "instance string System.Int128::ToString(System.IFormatProvider)", DifferentialCase = IntegerFormats)]
    [Jazor(Op.Import, "instance string System.UInt128::ToString(System.IFormatProvider)", DifferentialCase = IntegerFormats)]
    [Jazor(Op.Import, "instance string System.UInt16::ToString(System.IFormatProvider)", DifferentialCase = "LibraryNumbers.Unsigned")]
    public static string IntegerText(object? receiver, object? provider)
    {
        CultureInfoModule.RequireInvariant(provider);
        return JsRuntime.ObjectText(RuntimeModule.Deref(receiver));
    }

    [Jazor(Op.Import, "instance string System.UInt64::ToString(System.IFormatProvider)", DifferentialCase = "LibraryNumbers.Unsigned")]
    public static string UnsignedIntegerText(object? receiver, object? provider)
    {
        CultureInfoModule.RequireInvariant(provider);
        return JsRuntime.ObjectText(UnsignedWide(RuntimeModule.Deref(receiver)));
    }

    // 这些类型的存储顺序与 JS 数值顺序一致。UInt64 的高位在 i8 栈槽中表示符号，不能走这里。
    [Jazor(Op.Import, "instance int32 System.Int32::CompareTo(int32)", DifferentialCase = "LibraryNumbers.Compare")]
    [Jazor(Op.Import, "instance int32 System.Int64::CompareTo(int64)", DifferentialCase = "LibraryNumbers.Compare")]
    [Jazor(Op.Import, "instance int32 System.Int128::CompareTo(System.Int128)", DifferentialCase = Int128Module.Probe)]
    [Jazor(Op.Import, "instance int32 System.UInt128::CompareTo(System.UInt128)", DifferentialCase = Int128Module.Probe)]
    public static int CompareInteger(object? left, object? right)
    {
        var value = RuntimeModule.Deref(left);
        return JsRuntime.PrimitiveLess(value, right) ? -1 : JsRuntime.PrimitiveLess(right, value) ? 1 : 0;
    }

    // 字节比较返回实际差值，范围足以放入 int。宽整数减法则可能溢出。
    [Jazor(Op.Inline, "instance int32 System.Byte::CompareTo(uint8)", "__arg1 - __arg2", DifferentialCase = "LibraryNumbers.CompareByte")]
    public static extern int CompareByte(byte left, byte right);

    [Jazor(Op.Inline, "instance int32 System.Char::CompareTo(char)", "__arg1 - __arg2", DifferentialCase = "TextWindows.Compare")]
    public static extern int CompareChar(char left, char right);

    [Jazor(Op.Inline, "instance string System.Boolean::ToString()", "__arg1 ? \"True\" : \"False\"", DifferentialCase = "KeyOperations.Links")]
    public static extern string BooleanText(bool value);

    [Jazor(Op.Inline, "instance bool System.Byte::Equals(uint8)", "__arg1 === __arg2", DifferentialCase = "LibraryNumbers.CompareByte")]
    public static extern bool ByteEquals(byte left, byte right);

    [Jazor(Op.Inline, "instance bool System.Int16::Equals(int16)", "__arg1 === __arg2", DifferentialCase = "LibraryNumbers.Signed")]
    public static extern bool Int16Equals(short left, short right);

    [Jazor(Op.Inline, "instance bool System.UInt16::Equals(uint16)", "__arg1 === __arg2", DifferentialCase = "GenericNumbers.Equal")]
    public static extern bool UInt16Equals(ushort left, ushort right);

    [Jazor(Op.Inline, "instance bool System.UInt32::Equals(uint32)", "__arg1 === __arg2", DifferentialCase = "GenericNumbers.Equal")]
    public static extern bool UInt32Equals(uint left, uint right);

    [Jazor(Op.Inline, "instance bool System.Int32::Equals(int32)", "__arg1 === __arg2", DifferentialCase = "LibraryNumbers.Equal")]
    public static extern bool Int32Equals(int left, int right);

    [Jazor(Op.Inline, "instance bool System.Int64::Equals(int64)", "__arg1 === __arg2", DifferentialCase = Int128Module.Probe)]
    [Jazor(Op.Inline, "instance bool System.UInt64::Equals(uint64)", "__arg1 === __arg2", DifferentialCase = Int128Module.Probe)]
    private static void WideEquals() { }

    [Jazor(Op.Import, "instance bool System.Int64::Equals(object)", Context = ImportContext.PrimitiveReceiver, DifferentialCase = Int128Module.Probe)]
    [Jazor(Op.Import, "instance bool System.UInt64::Equals(object)", Context = ImportContext.PrimitiveReceiver, DifferentialCase = Int128Module.Probe)]
    public static bool WideEqualsObject(object? receiver, object? other, string tag) =>
        RuntimeModule.ScalarEqualsObject(receiver, other, tag);

    [Jazor(Op.Inline, "instance bool System.IntPtr::Equals(native int)", "__arg1 === __arg2", DifferentialCase = "NumericText.Native")]
    public static extern bool NativeEquals(nint left, nint right);

    [Jazor(Op.Inline, "instance bool System.UIntPtr::Equals(native uint)", "__arg1 === __arg2", DifferentialCase = "NumericText.UnsignedNative")]
    public static extern bool UnsignedNativeEquals(nuint left, nuint right);

    [Jazor(Op.Inline, "instance void System.IntPtr::.ctor(int32)", "__arg1", DifferentialCase = "NumericText.Native")]
    [Jazor(Op.Inline, "instance void System.IntPtr::.ctor(int64)", "Number(__arg1)", DifferentialCase = "NumericText.Native")]
    public static extern nint NativeInteger(long value);

    [Jazor(Op.Import, "System.ValueTuple<int32, int32> System.Int32::DivRem(int32, int32)", DifferentialCase = "NumericText.Quotient")]
    public static (int Quotient, int Remainder) DivRem(int left, int right)
    {
        int quotient = DivideInt32(left, right);
        return (quotient, left - quotient * right);
    }

    [Jazor(Op.Import, "instance int32 System.UInt32::CompareTo(uint32)", DifferentialCase = "LibraryNumbers.Unsigned")]
    public static int CompareUInt32(object? receiver, uint right)
    {
        uint left = (uint)JsRuntime.IntegerValue(RuntimeModule.Deref(receiver));
        return left < right ? -1 : left > right ? 1 : 0;
    }

    [Jazor(Op.Import, "instance int32 System.UInt64::CompareTo(uint64)", DifferentialCase = Int128Module.Probe)]
    public static int CompareUInt64(object? receiver, BigInt right)
    {
        var left = UnsignedWide(RuntimeModule.Deref(receiver));
        var value = BigInt.AsUintN(64, right);
        return left < value ? -1 : left > value ? 1 : 0;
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

    // CIL 的 div 和 rem 都在 MinValue / -1 时抛出溢出异常，JS 的 bigint 不会自行报告它。
    private static void CheckDivisor(BigInt a, BigInt b)
    {
        if (b == BigInt.Zero) throw new DivideByZeroException();
        if (a == BigInt.Int64Min && b == BigInt.MinusOne) throw new OverflowException();
    }

    [Jazor(Op.Import, RuntimeOp.DivI8)]
    public static BigInt DivideInt64(BigInt a, BigInt b)
    {
        CheckDivisor(a, b);
        return a / b;
    }

    [Jazor(Op.Import, RuntimeOp.RemI8)]
    public static BigInt RemainderInt64(BigInt a, BigInt b)
    {
        CheckDivisor(a, b);
        return a % b;
    }

    [Jazor(Op.Import, RuntimeOp.DivU8)]
    public static BigInt DivideUInt64(BigInt a, BigInt b)
    {
        if (b == BigInt.Zero) throw new DivideByZeroException();
        return BigInt.AsIntN(64, BigInt.AsUintN(64, a) / BigInt.AsUintN(64, b));
    }

    [Jazor(Op.Import, RuntimeOp.RemU8)]
    public static BigInt RemainderUInt64(BigInt a, BigInt b)
    {
        if (b == BigInt.Zero) throw new DivideByZeroException();
        return BigInt.AsIntN(64, BigInt.AsUintN(64, a) % BigInt.AsUintN(64, b));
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

    [Jazor(Op.Import, "int64 System.Int128::op_CheckedExplicit(System.Int128)", DifferentialCase = Int128Module.ConversionProbe)]
    [Jazor(Op.Import, "int64 System.UInt128::op_CheckedExplicit(System.UInt128)", DifferentialCase = Int128Module.ConversionProbe)]
    public static BigInt CheckedInt64(BigInt value) =>
        ConvertCheckedWide(value, BigInt.Int64Min, BigInt.Int64Max);

    [Jazor(Op.Import, "uint64 System.Int128::op_CheckedExplicit(System.Int128)", DifferentialCase = Int128Module.ConversionProbe)]
    [Jazor(Op.Import, "uint64 System.UInt128::op_CheckedExplicit(System.UInt128)", DifferentialCase = Int128Module.ConversionProbe)]
    public static BigInt CheckedUInt64(BigInt value) =>
        ConvertCheckedWide(value, BigInt.Zero, BigInt.UInt64Max);

    [Jazor(Op.Import, RuntimeOp.AddOvfI8)]
    public static BigInt AddCheckedInt64(BigInt a, BigInt b) => CheckedInt64(a + b);

    [Jazor(Op.Import, RuntimeOp.AddOvfU8)]
    public static BigInt AddCheckedUInt64(BigInt a, BigInt b) => CheckedUInt64(BigInt.AsUintN(64, a) + BigInt.AsUintN(64, b));

    [Jazor(Op.Import, RuntimeOp.SubOvfI8)]
    public static BigInt SubtractCheckedInt64(BigInt a, BigInt b) => CheckedInt64(a - b);

    [Jazor(Op.Import, RuntimeOp.SubOvfU8)]
    public static BigInt SubtractCheckedUInt64(BigInt a, BigInt b) => CheckedUInt64(BigInt.AsUintN(64, a) - BigInt.AsUintN(64, b));

    [Jazor(Op.Import, RuntimeOp.MulOvfI8)]
    public static BigInt MultiplyCheckedInt64(BigInt a, BigInt b) => CheckedInt64(a * b);

    [Jazor(Op.Import, RuntimeOp.MulOvfU8)]
    public static BigInt MultiplyCheckedUInt64(BigInt a, BigInt b) => CheckedUInt64(BigInt.AsUintN(64, a) * BigInt.AsUintN(64, b));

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
        if (x >= 18446744073709551616d) return BigInt.MinusOne;
        return BigInt.AsIntN(64, BigInt.From(JsRuntime.Trunc(x)));
    }

    /// <summary>单次舍入到 binary32。超过 53 位时保留被丢弃部分是否非零，避免先舍入到中点。</summary>
    [Jazor(Op.Import, RuntimeOp.ConvI8Float32)]
    public static float Int64ToSingle(BigInt value)
    {
        // 64 - 53 = 11。这个范围里的 binary32 中点都是 2^11 的偶数倍。
        var unit = BigInt.One << 11;
        if ((value > 9007199254740992d || value < -9007199254740992d) && (value & (unit - BigInt.One)) != BigInt.Zero)
            value = (value & -unit) | unit;
        return (float)BigInt.ToNumber(value);
    }

    // 先按目标宽度饱和，再以 i4 的位模式截断小数。NaN 经 min/max 仍为 NaN，| 0 将其置零。
    [Jazor(Op.Inline, RuntimeOp.ConvFloatI4)]
    [Snippet("Math.min(Math.max(__arg1, __arg2), __arg3) | 0")]
    internal static extern int FloatToInt32(double x, double min, double max);

    [Jazor(Op.Import, RuntimeOp.ConvOvf)]
    public static int ConvertChecked(double value, double min, double max)
    {
        if (!JsRuntime.IsFinite(value)) throw new OverflowException();
        var integer = JsRuntime.Trunc(value);
        if (integer < min || integer > max) throw new OverflowException();
        return JsRuntime.ToInt32(integer);
    }

    /// <summary>先按准确的整数边界校验，再把无符号最高位恢复成 CIL 的有符号栈表示。</summary>
    [Jazor(Op.Import, RuntimeOp.ConvOvfWide)]
    public static BigInt ConvertCheckedWide(BigInt value, BigInt min, BigInt max)
    {
        if (value < min || value > max) throw new OverflowException();
        return value > BigInt.Int64Max ? BigInt.AsIntN(64, value) : value;
    }

    [Jazor(Op.Import, RuntimeOp.ConvOvfFloatWide)]
    public static BigInt ConvertCheckedFloatWide(double value, BigInt min, BigInt max)
    {
        if (!JsRuntime.IsFinite(value)) throw new OverflowException();
        return ConvertCheckedWide(BigInt.From(JsRuntime.Trunc(value)), min, max);
    }
}
