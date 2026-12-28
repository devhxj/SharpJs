using SharpJs.Bindings;
using SharpJs.Runtime;
using BigInt = SharpJs.Web.BigInt;

namespace SharpJs.Bindings.Core;

/// <summary>
/// System.Math 的缺省实现和框架内部的整数异常适配。
/// </summary>
[SharpJs.Web.ESModule("clr/MathModule.js")]
internal static partial class MathModule
{

    /// <summary>float64 System.Math::ScaleB(float64, int32)</summary>
    /// <remarks>用 CoreCLR scalbln 的分段算法避免先构造 <c>2^n</c> 造成 overflow/underflow；
    /// JavaScript Number 保留 IEEE-754 binary64 的 signed zero 和 round-to-nearest-even 语义。</remarks>
    [Jazor(Op.Import,
        "float64 System.Math::ScaleB(float64, int32)",
        Fallback = true,
        Note = "Self-hosted C# binding; CoreCLR scalbln algorithm preserves signed zeros and exact boundary rounding.",
        DifferentialCase = "Float64Scenarios.ScaleB")]
    public static double _efb7586772024aea(double x, int n)
    {
        // SCALEB_C1 = 2^1023. 先分段乘，使最终指数落在 [-1022, 1023] 内。
        const double scaleUp = 8.98846567431158e307;
        // SCALEB_C2 * SCALEB_C3 = 2^-1022 * 2^53。先把 y 移回正常精度，再做最终一次乘法。
        const double scaleDown = 2.2250738585072014e-308 * 9007199254740992;

        double y = x;
        if (n > 1023)
        {
            y *= scaleUp;
            n -= 1023;
            if (n > 1023)
            {
                y *= scaleUp;
                n -= 1023;
                if (n > 1023)
                    n = 1023;
            }
        }
        else if (n < -1022)
        {
            y *= scaleDown;
            n += 1022 - 53;
            if (n < -1022)
            {
                y *= scaleDown;
                n += 1022 - 53;
                if (n < -1022)
                    n = -1022;
            }
        }

        return y * Math.Pow(2, n);
    }

    /// <summary>int32 System.Math::Abs(int32)</summary>
    [Jazor(Op.Import,
        "int32 System.Math::Abs(int32)",
        Fallback = true,
        Note = "Self-hosted C# binding; throws OverflowException on int.MinValue, matching CoreCLR.",
        DifferentialCase = "MathOps.AbsI32")]
    public static int _5fb82e66304f4dd5(int x)
    {
        if (x == int.MinValue)
            throw new OverflowException(FrameworkResources.Overflow_NegateTwosCompNum);
        return x < 0 ? -x : x;
    }

    /// <summary>int64 System.Math::Abs(int64)</summary>
    [Jazor(Op.Import,
        "int64 System.Math::Abs(int64)",
        Fallback = true,
        Note = "Self-hosted C# binding; throws OverflowException on long.MinValue, matching CoreCLR.",
        DifferentialCase = "MathOps.LongOps")]
    public static long _599af0bedcf789b5(long x)
    {
        if (x == long.MinValue)
            throw new OverflowException(FrameworkResources.Overflow_NegateTwosCompNum);
        return x < 0L ? -x : x;
    }

    /// <summary>int32 System.Math::Max(int32, int32)</summary>
    [Jazor(Op.Import,
        "int32 System.Math::Max(int32, int32)",
        Fallback = true,
        Optimize = "__arg1 >= __arg2 ? __arg1 : __arg2",
        Note = "Self-hosted C# binding; exact 32-bit signed max.",
        DifferentialCase = "MathOps.MinMax")]
    public static int _07ad61ecbf88c974(int a, int b) => a >= b ? a : b;

    /// <summary>int32 System.Math::Min(int32, int32)</summary>
    [Jazor(Op.Import,
        "int32 System.Math::Min(int32, int32)",
        Fallback = true,
        Optimize = "__arg1 <= __arg2 ? __arg1 : __arg2",
        Note = "Self-hosted C# binding; exact 32-bit signed min.",
        DifferentialCase = "MathOps.MinMax")]
    public static int _5a555223f7c1b939(int a, int b) => a <= b ? a : b;

    /// <summary>int64 System.Math::Max(int64, int64)</summary>
    [Jazor(Op.Import,
        "int64 System.Math::Max(int64, int64)",
        Fallback = true,
        Optimize = "__arg1 >= __arg2 ? __arg1 : __arg2",
        Note = "Self-hosted C# binding; exact 64-bit signed max.",
        DifferentialCase = "MathOps.LongOps")]
    public static long _e84d7d61458439a3(long a, long b) => a >= b ? a : b;

    /// <summary>int64 System.Math::Min(int64, int64)</summary>
    [Jazor(Op.Import,
        "int64 System.Math::Min(int64, int64)",
        Fallback = true,
        Optimize = "__arg1 <= __arg2 ? __arg1 : __arg2",
        Note = "Self-hosted C# binding; exact 64-bit signed min.",
        DifferentialCase = "MathOps.LongOps")]
    public static long _3b6c6ab686a0a9d5(long a, long b) => a <= b ? a : b;

    /// <summary>int32 System.Math::Clamp(int32, int32, int32)</summary>
    [Jazor(Op.Import,
        "int32 System.Math::Clamp(int32, int32, int32)",
        Fallback = true,
        Note = "Self-hosted C# binding; throws ArgumentException when min > max.",
        DifferentialCase = "MathOps.Clamp")]
    public static int _5b723acf68cb7cfb(int value, int min, int max)
    {
        if (min > max) ThrowInvalidBounds(JsRuntime.ToI32Object(min), JsRuntime.ToI32Object(max));
        if (value < min) return min;
        if (value > max) return max;
        return value;
    }

    /// <summary>按闭合的整数表示生成上下界文本，保留 CoreLib 的异常类型和中性消息。</summary>
    /// <remarks>签名中的 object 接收原始 JS 数值。8/16 位参数已按各自符号扩展，
    /// 有符号 64 位和本机宽度参数保持 BigInt。直接转十进制不会损失低位。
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
    [Jazor(Op.Import, "generic<1> void System.Math::ThrowMinMaxException(native int, native int)",
        TargetAssembly = "System.Private.CoreLib", DifferentialCase = "MathOps.ClampNative")]
    public static void ThrowInvalidBounds(object? min, object? max) =>
        throw new ArgumentException(RuntimeModule.Argument_MinMaxValue(JsRuntime.ObjectText(min), JsRuntime.ObjectText(max)));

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
    public static void ThrowInvalidUnsignedWideBounds(BigInt min, BigInt max) =>
        ThrowInvalidBounds(BigInt.AsUintN(64, min), BigInt.AsUintN(64, max));

    /// <summary>int32 System.Math::Sign(int32)</summary>
    [Jazor(Op.Import,
        "int32 System.Math::Sign(int32)",
        Fallback = true,
        Note = "Self-hosted C# binding; returns -1, 0, or 1.",
        DifferentialCase = "MathOps.Sign")]
    public static int _34734214e812623a(int value)
    {
        if (value < 0) return -1;
        if (value > 0) return 1;
        return 0;
    }
}
