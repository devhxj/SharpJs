using SharpJs.BCL.Contracts;
using SharpJs.Web;

namespace SharpJs.BCL;

/// <summary>共享 Int32 地址交给 WASM 原子操作。普通托管地址只能在当前 JS 执行环境被访问。</summary>
/// <remarks>显式列出核心库的泛型及各基元特化重载，无需生成器反射展开特化表。</remarks>
[Jazor(Op.Allowed, "System.Threading.Interlocked")]
[SharpJs.Web.Chunk("bcl/InterlockedModule.js")]
internal static class InterlockedModule
{
    // 泛型 Volatile 只允许引用类型。托管引用槽属于当前 JS agent，不能位于共享整型内存。
    // 使用同一个 cell 的读写协议，保证所有实参完成求值后才访问被引用位置。
    [Jazor(Op.Inline, "generic<1> T System.Threading.Volatile::Read(T&)", "(__arg1).get()",
        DifferentialCase = "LibraryNumbers.Publish")]
    public static extern object? ReadReference(object? cell);

    [Jazor(Op.Inline, "generic<1> void System.Threading.Volatile::Write(T&, T)", "(__arg1).set(__arg2)",
        DifferentialCase = "LibraryNumbers.Publish")]
    public static extern void WriteReference(object? cell, object? value);

    [Jazor(Op.Import, "generic<1> T System.Threading.Interlocked::CompareExchange(T&, T, T)", DifferentialCase = "language:m16-contracts/M16Exchange.cs")]
    [Jazor(Op.Import, "int8 System.Threading.Interlocked::CompareExchange(int8&, int8, int8)", DifferentialCase = "language:m16-contracts/M16Exchange.cs")]
    [Jazor(Op.Import, "uint8 System.Threading.Interlocked::CompareExchange(uint8&, uint8, uint8)", DifferentialCase = "language:m16-contracts/M16Exchange.cs")]
    [Jazor(Op.Import, "int16 System.Threading.Interlocked::CompareExchange(int16&, int16, int16)", DifferentialCase = "language:m16-contracts/M16Exchange.cs")]
    [Jazor(Op.Import, "uint16 System.Threading.Interlocked::CompareExchange(uint16&, uint16, uint16)", DifferentialCase = "language:m16-contracts/M16Exchange.cs")]
    [Jazor(Op.Import, "int32 System.Threading.Interlocked::CompareExchange(int32&, int32, int32)", DifferentialCase = "language:m16-contracts/M16Exchange.cs")]
    [Jazor(Op.Import, "uint32 System.Threading.Interlocked::CompareExchange(uint32&, uint32, uint32)", DifferentialCase = "language:m16-contracts/M16Exchange.cs")]
    [Jazor(Op.Import, "int64 System.Threading.Interlocked::CompareExchange(int64&, int64, int64)", DifferentialCase = "language:m16-contracts/M16Exchange.cs")]
    [Jazor(Op.Import, "uint64 System.Threading.Interlocked::CompareExchange(uint64&, uint64, uint64)", DifferentialCase = "language:m16-contracts/M16Exchange.cs")]
    [Jazor(Op.Import, "native int System.Threading.Interlocked::CompareExchange(native int&, native int, native int)", DifferentialCase = "language:m16-contracts/M16Exchange.cs")]
    [Jazor(Op.Import, "native uint System.Threading.Interlocked::CompareExchange(native uint&, native uint, native uint)", DifferentialCase = "language:m16-contracts/M16Exchange.cs")]
    [Jazor(Op.Import, "float32 System.Threading.Interlocked::CompareExchange(float32&, float32, float32)", DifferentialCase = "language:m16-contracts/M16Exchange.cs")]
    [Jazor(Op.Import, "float64 System.Threading.Interlocked::CompareExchange(float64&, float64, float64)", DifferentialCase = "language:m16-contracts/M16Exchange.cs")]
    [Jazor(Op.Import, "object System.Threading.Interlocked::CompareExchange(object&, object, object)", DifferentialCase = "language:m16-contracts/M16Exchange.cs")]
    public static object? CompareExchange(object? cell, object? value, object? comparand)
    {
        var host = ThreadingRuntime.Current;
        int slot = JsRuntime.SharedIndex(host, cell);
        if (slot >= 0) return JsRuntime.AtomicCompareExchange(host!, slot, value, comparand);
        var previous = JsRuntime.GetRef(cell);
        if (JsRuntime.SameValue(previous, comparand)) JsRuntime.SetRef(cell, value);
        return previous;
    }

    [Jazor(Op.Import, "generic<1> T System.Threading.Interlocked::Exchange(T&, T)", DifferentialCase = "language:m16-contracts/M16Exchange.cs")]
    [Jazor(Op.Import, "int8 System.Threading.Interlocked::Exchange(int8&, int8)", DifferentialCase = "language:m16-contracts/M16Exchange.cs")]
    [Jazor(Op.Import, "uint8 System.Threading.Interlocked::Exchange(uint8&, uint8)", DifferentialCase = "language:m16-contracts/M16Exchange.cs")]
    [Jazor(Op.Import, "int16 System.Threading.Interlocked::Exchange(int16&, int16)", DifferentialCase = "language:m16-contracts/M16Exchange.cs")]
    [Jazor(Op.Import, "uint16 System.Threading.Interlocked::Exchange(uint16&, uint16)", DifferentialCase = "language:m16-contracts/M16Exchange.cs")]
    [Jazor(Op.Import, "int32 System.Threading.Interlocked::Exchange(int32&, int32)", DifferentialCase = "language:m16-contracts/M16Exchange.cs")]
    [Jazor(Op.Import, "uint32 System.Threading.Interlocked::Exchange(uint32&, uint32)", DifferentialCase = "language:m16-contracts/M16Exchange.cs")]
    [Jazor(Op.Import, "int64 System.Threading.Interlocked::Exchange(int64&, int64)", DifferentialCase = "language:m16-contracts/M16Exchange.cs")]
    [Jazor(Op.Import, "uint64 System.Threading.Interlocked::Exchange(uint64&, uint64)", DifferentialCase = "language:m16-contracts/M16Exchange.cs")]
    [Jazor(Op.Import, "native int System.Threading.Interlocked::Exchange(native int&, native int)", DifferentialCase = "language:m16-contracts/M16Exchange.cs")]
    [Jazor(Op.Import, "native uint System.Threading.Interlocked::Exchange(native uint&, native uint)", DifferentialCase = "language:m16-contracts/M16Exchange.cs")]
    [Jazor(Op.Import, "float32 System.Threading.Interlocked::Exchange(float32&, float32)", DifferentialCase = "language:m16-contracts/M16Exchange.cs")]
    [Jazor(Op.Import, "float64 System.Threading.Interlocked::Exchange(float64&, float64)", DifferentialCase = "language:m16-contracts/M16Exchange.cs")]
    [Jazor(Op.Import, "object System.Threading.Interlocked::Exchange(object&, object)", DifferentialCase = "language:m16-contracts/M16Exchange.cs")]
    public static object? Exchange(object? cell, object? value)
    {
        var host = ThreadingRuntime.Current;
        int slot = JsRuntime.SharedIndex(host, cell);
        if (slot >= 0) return JsRuntime.AtomicExchange(host!, slot, value);
        var previous = JsRuntime.GetRef(cell);
        JsRuntime.SetRef(cell, value);
        return previous;
    }

    [Jazor(Op.Import, "int32 System.Threading.Interlocked::Increment(int32&)", DifferentialCase = "language:m16-contracts/M16Exchange.cs")]
    public static int Increment(object? cell) => Add(cell, 1);

    [Jazor(Op.Import, "int32 System.Threading.Interlocked::Decrement(int32&)", DifferentialCase = "language:m16-contracts/M16Exchange.cs")]
    public static int Decrement(object? cell) => Add(cell, -1);

    [Jazor(Op.Import, "int32 System.Threading.Interlocked::Add(int32&, int32)", DifferentialCase = ThreadModule.Probe)]
    public static int Add(object? cell, int delta)
    {
        var host = ThreadingRuntime.Current;
        int slot = JsRuntime.SharedIndex(host, cell);
        if (slot >= 0) return JsRuntime.AtomicAdd(host!, slot, delta);
        int result = JsRuntime.IntegerValue(JsRuntime.GetRef(cell)) + delta;
        JsRuntime.SetRef(cell, JsRuntime.ToI32Object(result));
        return result;
    }

    [Jazor(Op.Import, "int32 System.Threading.Volatile::Read(int32&)", DifferentialCase = ThreadModule.Probe)]
    public static int VolatileRead(object? cell)
    {
        var host = ThreadingRuntime.Current;
        int slot = JsRuntime.SharedIndex(host, cell);
        return slot >= 0 ? JsRuntime.AtomicRead(host!, slot) : JsRuntime.IntegerValue(JsRuntime.GetRef(cell));
    }

    [Jazor(Op.Import, "void System.Threading.Volatile::Write(int32&, int32)", DifferentialCase = ThreadModule.Probe)]
    public static void VolatileWrite(object? cell, int value) => Exchange(cell, JsRuntime.ToI32Object(value));
}
