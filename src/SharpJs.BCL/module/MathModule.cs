using SharpJs.BCL.Contracts;

namespace SharpJs.BCL;

/// <summary>
/// 整数选择的白名单改写和框架内部的整数异常适配。
/// </summary>
[SharpJs.Web.Chunk("bcl/MathModule.js")]
internal static partial class MathModule
{
    // Math.abs 直接处理 binary64 的符号位，包括负零，无需在浮点数与整数位模式间转换。
    [Jazor(Op.Inline, "float64 System.Math::Abs(float64)", "Math.abs(__arg1)", DifferentialCase = "MathOps.DoubleOps")]
    public static extern double Absolute(double value);

    /// <summary>保留 Math.Round 的托管舍入算法。直接读取 y 的符号位，以区分正负零与带符号的 NaN。</summary>
    [Jazor(Op.Import, "float64 System.Math::CopySign(float64, float64)",
        DifferentialCase = "language:audit/numeric/CopySign.cs")]
    public static double CopySign(double x, double y)
    {
        double magnitude = Math.Abs(x);
        return UnsafeModule.DoubleSign(y) ? -magnitude : magnitude;
    }

    [Jazor(Op.Import, "int64 System.Math::Abs(int64)", DifferentialCase = "MathOps.LongAbsMin")]
    public static long AbsoluteInt64(long value)
    {
        if (value == long.MinValue) throw new OverflowException(FrameworkResources.Overflow_NegateTwosCompNum);
        return value < 0 ? -value : value;
    }

    [Jazor(Op.Import, "native int System.Math::Abs(native int)", DifferentialCase = "MathOps.AbsNative")]
    public static double AbsoluteNative(double value)
    {
        if (value == long.MinValue) throw new OverflowException(FrameworkResources.Overflow_NegateTwosCompNum);
        return System.Math.Abs(value);
    }

    // 保留 CoreLib 的比较与返回分支供 ILAst 核对。只有实参可安全复用时才内联。
    [Jazor(Op.Inline, "int8 System.Math::Max(int8, int8)",
        Optimize = ScalarRewrite.SelectGreater, DifferentialCase = "language:audit/numeric/IntegerSelection.cs")]
    public static extern sbyte Max(sbyte a, sbyte b);

    [Jazor(Op.Inline, "int8 System.Math::Min(int8, int8)",
        Optimize = ScalarRewrite.SelectLesser, DifferentialCase = "language:audit/numeric/IntegerSelection.cs")]
    public static extern sbyte Min(sbyte a, sbyte b);

    [Jazor(Op.Inline, "uint8 System.Math::Max(uint8, uint8)",
        Optimize = ScalarRewrite.SelectGreater, DifferentialCase = "language:audit/numeric/IntegerSelection.cs")]
    public static extern byte Max(byte a, byte b);

    [Jazor(Op.Inline, "uint8 System.Math::Min(uint8, uint8)",
        Optimize = ScalarRewrite.SelectLesser, DifferentialCase = "language:audit/numeric/IntegerSelection.cs")]
    public static extern byte Min(byte a, byte b);

    [Jazor(Op.Inline, "int16 System.Math::Max(int16, int16)",
        Optimize = ScalarRewrite.SelectGreater, DifferentialCase = "language:audit/numeric/IntegerSelection.cs")]
    public static extern short Max(short a, short b);

    [Jazor(Op.Inline, "int16 System.Math::Min(int16, int16)",
        Optimize = ScalarRewrite.SelectLesser, DifferentialCase = "language:audit/numeric/IntegerSelection.cs")]
    public static extern short Min(short a, short b);

    [Jazor(Op.Inline, "uint16 System.Math::Max(uint16, uint16)",
        Optimize = ScalarRewrite.SelectGreater, DifferentialCase = "language:audit/numeric/IntegerSelection.cs")]
    public static extern ushort Max(ushort a, ushort b);

    [Jazor(Op.Inline, "uint16 System.Math::Min(uint16, uint16)",
        Optimize = ScalarRewrite.SelectLesser, DifferentialCase = "language:audit/numeric/IntegerSelection.cs")]
    public static extern ushort Min(ushort a, ushort b);

    [Jazor(Op.Inline, "native int System.Math::Max(native int, native int)",
        Optimize = ScalarRewrite.SelectGreater, DifferentialCase = "language:audit/numeric/IntegerSelection.cs")]
    public static extern nint Max(nint a, nint b);

    [Jazor(Op.Inline, "native int System.Math::Min(native int, native int)",
        Optimize = ScalarRewrite.SelectLesser, DifferentialCase = "language:audit/numeric/IntegerSelection.cs")]
    public static extern nint Min(nint a, nint b);

    [Jazor(Op.Inline, "int32 System.Math::Max(int32, int32)",
        Optimize = ScalarRewrite.SelectGreater, DifferentialCase = "MathOps.MinMax")]
    public static extern int Max(int a, int b);

    [Jazor(Op.Inline, "int32 System.Math::Min(int32, int32)",
        Optimize = ScalarRewrite.SelectLesser, DifferentialCase = "MathOps.MinMax")]
    public static extern int Min(int a, int b);

    [Jazor(Op.Inline, "int64 System.Math::Max(int64, int64)",
        Optimize = ScalarRewrite.SelectGreater, DifferentialCase = "MathOps.LongOps")]
    public static extern long Max(long a, long b);

    [Jazor(Op.Inline, "int64 System.Math::Min(int64, int64)",
        Optimize = ScalarRewrite.SelectLesser, DifferentialCase = "MathOps.LongOps")]
    public static extern long Min(long a, long b);

    /// <summary>按闭合的整数表示生成上下界文本，保留 CoreLib 的异常类型和中性消息。</summary>
    /// <remarks>签名中的 object 接收原始 JS 数值。8/16 位参数已按各自符号扩展，
    /// 宽整数按 bigint 保留全部有效位。
    /// 该规则不适用于任意装箱值，因此不能接管 SR.Format。</remarks>
    [Jazor(Op.Import, "generic<1> void System.Math::ThrowMinMaxException(int8, int8)",
        TargetAssembly = "System.Private.CoreLib", DifferentialCase = "MathOps.ClampSByte")]
    [Jazor(Op.Import, "generic<1> void System.Math::ThrowMinMaxException(uint8, uint8)",
        TargetAssembly = "System.Private.CoreLib", DifferentialCase = "MathOps.ClampByte")]
    [Jazor(Op.Import, "generic<1> void System.Math::ThrowMinMaxException(int16, int16)",
        TargetAssembly = "System.Private.CoreLib", DifferentialCase = "MathOps.ClampShort")]
    [Jazor(Op.Import, "generic<1> void System.Math::ThrowMinMaxException(uint16, uint16)",
        TargetAssembly = "System.Private.CoreLib", DifferentialCase = "MathOps.ClampUShort")]
    [Jazor(Op.Import, "generic<1> void System.Math::ThrowMinMaxException(int32, int32)",
        TargetAssembly = "System.Private.CoreLib", DifferentialCase = "MathOps.ClampMessage")]
    [Jazor(Op.Import, "generic<1> void System.Math::ThrowMinMaxException(int64, int64)",
        TargetAssembly = "System.Private.CoreLib", DifferentialCase = "MathOps.ClampLong")]
    public static void ThrowInvalidBounds(object? min, object? max) =>
        throw new ArgumentException(SRModule.Argument_MinMaxValue(JsRuntime.ObjectText(min), JsRuntime.ObjectText(max)));

    [Jazor(Op.Import, "generic<1> void System.Math::ThrowMinMaxException(native int, native int)",
        TargetAssembly = "System.Private.CoreLib", DifferentialCase = "MathOps.ClampNative")]
    public static void ThrowInvalidNativeBounds(object? min, object? max) =>
        ThrowInvalidBounds(NumericModule.NativeSignedBits(min), NumericModule.NativeSignedBits(max));

    /// <summary>uint32 在 CIL 栈上可能为负。按无符号值恢复上下界后再转成文本。</summary>
    [Jazor(Op.Import, "generic<1> void System.Math::ThrowMinMaxException(uint32, uint32)",
        TargetAssembly = "System.Private.CoreLib", DifferentialCase = "MathOps.ClampUInt")]
    public static void ThrowInvalidUnsignedBounds(object? min, object? max) =>
        ThrowInvalidBounds(JsRuntime.UnsignedNumber(min), JsRuntime.UnsignedNumber(max));

    /// <summary>无符号的 64 位值必须按完整的低 64 位解释。</summary>
    [Jazor(Op.Import, "generic<1> void System.Math::ThrowMinMaxException(uint64, uint64)",
        TargetAssembly = "System.Private.CoreLib", DifferentialCase = "MathOps.ClampULong")]
    [Jazor(Op.Import, "generic<1> void System.Math::ThrowMinMaxException(native uint, native uint)",
        TargetAssembly = "System.Private.CoreLib", DifferentialCase = "MathOps.ClampUNative")]
    public static void ThrowInvalidUnsignedWideBounds(object? min, object? max) =>
        ThrowInvalidBounds(NumericModule.UnsignedWide(min), NumericModule.UnsignedWide(max));
}
