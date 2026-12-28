using SharpJs.Bindings;
using SharpJs.Runtime;
using BigInt = SharpJs.Web.BigInt;

namespace SharpJs.Bindings.Core;

/// <summary>
/// 有符号整数选择的可选改写和框架内部的整数异常适配。
/// </summary>
[SharpJs.Web.ESModule("clr/MathModule.js")]
internal static partial class MathModule
{
    // 保留 CoreLib 的比较与返回分支供 ILAst 核对。只有实参可安全复用时才内联。
    [Jazor(Op.Inline, "int32 System.Math::Max(int32, int32)",
        Optimize = "__arg1 >= __arg2 ? __arg1 : __arg2", DifferentialCase = "MathOps.MinMax")]
    public static extern int Max(int a, int b);

    [Jazor(Op.Inline, "int32 System.Math::Min(int32, int32)",
        Optimize = "__arg1 <= __arg2 ? __arg1 : __arg2", DifferentialCase = "MathOps.MinMax")]
    public static extern int Min(int a, int b);

    [Jazor(Op.Inline, "int64 System.Math::Max(int64, int64)",
        Optimize = "__arg1 >= __arg2 ? __arg1 : __arg2", DifferentialCase = "MathOps.LongOps")]
    public static extern long Max(long a, long b);

    [Jazor(Op.Inline, "int64 System.Math::Min(int64, int64)",
        Optimize = "__arg1 <= __arg2 ? __arg1 : __arg2", DifferentialCase = "MathOps.LongOps")]
    public static extern long Min(long a, long b);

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
}
