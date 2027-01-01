using SharpJs.BCL.Contracts;
using SharpJs.Web;

namespace SharpJs.BCL;

/// <summary>以同宽 DataView 读写实现浮点与整数之间的位重解释。</summary>
/// <remarks>
/// 仅匹配两个类型都已确定的 BitCast。CIL 的有符号和无符号整数共用同一栈槽表示，
/// 因此每个方向只需一个实现。读写使用相同字节序，BigInt 只用于 DataView 的整数读写。
/// JS 引擎可归一化 NaN 的载荷，不能用 Number 保存任意二进制数据。
/// </remarks>
[Chunk("bcl/UnsafeModule.js")]
internal static partial class UnsafeModule
{
    // 实参在进入方法前已经求值。写入到读回之间没有回调或挂起点，可以复用模块私有的八字节缓冲区。
    private static DataView? _bits;
    private static DataView Bits => _bits ??= new(new ArrayBuffer(8), 0, 8);

    /// <summary>DataView 默认大端，首个有符号字直接给出符号，包括负零和宿主保留的 NaN 符号。</summary>
    internal static bool DoubleSign(double value)
    {
        Bits.SetFloat64(0, value);
        return Bits.GetInt32(0) < 0;
    }

    /// <summary>按 binary32 舍入后读取全部 32 位，包括负零的符号位。</summary>
    [Jazor(Op.Import, "generic<2> int32 System.Runtime.CompilerServices.Unsafe::BitCast(float32)",
        DifferentialCase = "MathOps.SingleBits")]
    [Jazor(Op.Import, "generic<2> uint32 System.Runtime.CompilerServices.Unsafe::BitCast(float32)",
        DifferentialCase = "MathOps.SingleUnsignedBits")]
    public static int SingleBits(float value)
    {
        Bits.SetFloat32(0, value);
        return Bits.GetInt32(0);
    }

    /// <summary>按 binary32 解释整数槽的低 32 位。</summary>
    [Jazor(Op.Import, "generic<2> float32 System.Runtime.CompilerServices.Unsafe::BitCast(int32)",
        DifferentialCase = "MathOps.SingleFromBits")]
    [Jazor(Op.Import, "generic<2> float32 System.Runtime.CompilerServices.Unsafe::BitCast(uint32)",
        DifferentialCase = "MathOps.SingleFromUnsignedBits")]
    public static float SingleFromBits(int value)
    {
        Bits.SetInt32(0, value);
        return Bits.GetFloat32(0);
    }

    /// <summary>按 i8 位模式读出 binary64，保留完整尾数和符号位。</summary>
    [Jazor(Op.Import, "generic<2> int64 System.Runtime.CompilerServices.Unsafe::BitCast(float64)",
        DifferentialCase = "MathOps.DoubleBits")]
    [Jazor(Op.Import, "generic<2> uint64 System.Runtime.CompilerServices.Unsafe::BitCast(float64)",
        DifferentialCase = "MathOps.DoubleUnsignedBits")]
    public static BigInt DoubleBits(double value) => Binary64Bits(value);

    /// <summary>按相同端序读取整数与浮点数。</summary>
    internal static BigInt Binary64Bits(double value)
    {
        Bits.SetFloat64(0, value);
        return Bits.GetBigInt64(0, false);
    }

    /// <summary>按 binary64 解释整数的低 64 位。</summary>
    [Jazor(Op.Import, "generic<2> float64 System.Runtime.CompilerServices.Unsafe::BitCast(int64)",
        DifferentialCase = "MathOps.DoubleFromBits")]
    [Jazor(Op.Import, "generic<2> float64 System.Runtime.CompilerServices.Unsafe::BitCast(uint64)",
        DifferentialCase = "MathOps.DoubleFromUnsignedBits")]
    public static double DoubleFromBits(BigInt value)
    {
        Bits.SetBigInt64(0, value, false);
        return Bits.GetFloat64(0);
    }
}
