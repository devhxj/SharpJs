using SharpJs.Bindings;
using SharpJs.Web;

namespace SharpJs.Bindings.Core;

/// <summary>ES2022 不公开 x86 指令集。能力查询让框架选择自己的软件实现。</summary>
/// <remarks>直接调用硬件指令时仍要先求值实参，再抛出平台异常。这里不替换 BitOperations 的算法。</remarks>
[ESModule("clr/X86Module.js")]
internal static class X86Module
{
    [Jazor(Op.Inline, "bool System.Runtime.Intrinsics.X86.Popcnt::get_IsSupported()", "false", DifferentialCase = "MathOps.PopCount32")]
    [Jazor(Op.Inline, "bool System.Runtime.Intrinsics.X86.Popcnt/X64::get_IsSupported()", "false", DifferentialCase = "MathOps.PopCount64")]
    [Jazor(Op.Inline, "bool System.Runtime.Intrinsics.X86.Lzcnt::get_IsSupported()", "false", DifferentialCase = "MathOps.LeadingZeros32")]
    [Jazor(Op.Inline, "bool System.Runtime.Intrinsics.X86.Lzcnt/X64::get_IsSupported()", "false", DifferentialCase = "MathOps.LeadingZeros64")]
    [Jazor(Op.Inline, "bool System.Runtime.Intrinsics.X86.X86Base::get_IsSupported()", "false", DifferentialCase = "MathOps.Log2Bits32")]
    [Jazor(Op.Inline, "bool System.Runtime.Intrinsics.X86.X86Base/X64::get_IsSupported()", "false", DifferentialCase = "MathOps.Log2Bits64")]
    public static extern bool IsSupported();

    [Jazor(Op.Import, "uint32 System.Runtime.Intrinsics.X86.Popcnt::PopCount(uint32)", DifferentialCase = "MathOps.PopCount32")]
    [Jazor(Op.Import, "uint32 System.Runtime.Intrinsics.X86.Lzcnt::LeadingZeroCount(uint32)", DifferentialCase = "MathOps.LeadingZeros32")]
    [Jazor(Op.Import, "uint32 System.Runtime.Intrinsics.X86.X86Base::BitScanReverse(uint32)", DifferentialCase = "MathOps.Log2Bits32")]
    public static uint Unsupported32(uint value) => throw new PlatformNotSupportedException();

    [Jazor(Op.Import, "uint64 System.Runtime.Intrinsics.X86.Popcnt/X64::PopCount(uint64)", DifferentialCase = "MathOps.PopCount64")]
    [Jazor(Op.Import, "uint64 System.Runtime.Intrinsics.X86.Lzcnt/X64::LeadingZeroCount(uint64)", DifferentialCase = "MathOps.LeadingZeros64")]
    [Jazor(Op.Import, "uint64 System.Runtime.Intrinsics.X86.X86Base/X64::BitScanReverse(uint64)", DifferentialCase = "MathOps.Log2Bits64")]
    public static ulong Unsupported64(ulong value) => throw new PlatformNotSupportedException();
}
