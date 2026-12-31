using SharpJs.BCL.Contracts;
using SharpJs.Web;

namespace SharpJs.BCL;

/// <summary>共享地址由宿主在同一存储上完成原子操作。尚未发布的本地地址使用原有引用协议。</summary>
/// <remarks>显式列出核心库的泛型及各基元特化重载，无需生成器反射展开特化表。</remarks>
[Jazor(Op.Allowed, "System.Threading.Interlocked")]
[SharpJs.Web.Chunk("bcl/InterlockedModule.js")]
internal static class InterlockedModule
{
    private const string Probe = "threading:AtomicProbe.cs";

    // 泛型 Volatile 只允许引用类型。已发布的引用槽由共享字段访问器读写，
    // 普通槽直接读写。两者都在所有实参完成求值后才访问被引用位置。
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
        if (JsRuntime.SharedAddress(ThreadingRuntime.Current, cell) is { } address)
            return JsRuntime.AtomicCompareExchange(address, value, comparand);
        var previous = JsRuntime.GetRef<object?>(cell);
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
        if (JsRuntime.SharedAddress(ThreadingRuntime.Current, cell) is { } address)
            return JsRuntime.AtomicExchange(address, value);
        var previous = JsRuntime.GetRef<object?>(cell);
        JsRuntime.SetRef(cell, value);
        return previous;
    }

    [Jazor(Op.Import, "int32 System.Threading.Interlocked::Increment(int32&)", DifferentialCase = "language:m16-contracts/M16Exchange.cs")]
    [Jazor(Op.Import, "uint32 System.Threading.Interlocked::Increment(uint32&)", DifferentialCase = Probe)]
    public static int Increment(object? cell) => Add(cell, 1);

    [Jazor(Op.Import, "int32 System.Threading.Interlocked::Decrement(int32&)", DifferentialCase = "language:m16-contracts/M16Exchange.cs")]
    [Jazor(Op.Import, "uint32 System.Threading.Interlocked::Decrement(uint32&)", DifferentialCase = Probe)]
    public static int Decrement(object? cell) => Add(cell, -1);

    [Jazor(Op.Import, "int32 System.Threading.Interlocked::Add(int32&, int32)", DifferentialCase = ThreadModule.Probe)]
    [Jazor(Op.Import, "uint32 System.Threading.Interlocked::Add(uint32&, uint32)", DifferentialCase = Probe)]
    public static int Add(object? cell, int delta)
    {
        if (JsRuntime.SharedAddress(ThreadingRuntime.Current, cell) is { } address)
            return JsRuntime.AtomicAdd(address, delta);
        int result = JsRuntime.GetRef<int>(cell) + delta;
        JsRuntime.SetRef(cell, result);
        return result;
    }

    [Jazor(Op.Import, "int64 System.Threading.Interlocked::Increment(int64&)", DifferentialCase = Probe)]
    [Jazor(Op.Import, "uint64 System.Threading.Interlocked::Increment(uint64&)", DifferentialCase = Probe)]
    public static double IncrementWide(object? cell) => AddWide(cell, 1);

    [Jazor(Op.Import, "int64 System.Threading.Interlocked::Decrement(int64&)", DifferentialCase = Probe)]
    [Jazor(Op.Import, "uint64 System.Threading.Interlocked::Decrement(uint64&)", DifferentialCase = Probe)]
    public static double DecrementWide(object? cell) => AddWide(cell, -1);

    /// <summary>长整数以 number 存储。字段和 Float64Array 都通过原地址的位级比较交换更新。</summary>
    /// <remarks>32 位加法会截断高位。竞争失败时直接用交换返回的当前值重试，避免重复解析地址。</remarks>
    [Jazor(Op.Import, "int64 System.Threading.Interlocked::Add(int64&, int64)", DifferentialCase = Probe)]
    [Jazor(Op.Import, "uint64 System.Threading.Interlocked::Add(uint64&, uint64)", DifferentialCase = Probe)]
    public static double AddWide(object? cell, double delta)
    {
        if (JsRuntime.SharedAddress(ThreadingRuntime.Current, cell) is { } address)
        {
            var expected = JsRuntime.AtomicRead<double>(address);
            while (true)
            {
                var next = expected + delta;
                var previous = JsRuntime.AtomicCompareExchange(address, next, expected);
                if (JsRuntime.SameValue(previous, expected)) return next;
                expected = previous;
            }
        }
        var result = JsRuntime.GetRef<double>(cell) + delta;
        JsRuntime.SetRef(cell, result);
        return result;
    }

    // 保留原始地址。核心库通过 Unsafe.As 和私有布局模拟 volatile 访问，会丢失
    // TypedArray 的原子读写位置。double 的位模式转成 number 表示的 long 还会丢失低位。
    [Jazor(Op.Import, "int64 System.Threading.Interlocked::Read(int64&)", DifferentialCase = Probe)]
    [Jazor(Op.Import, "uint64 System.Threading.Interlocked::Read(uint64&)", DifferentialCase = Probe)]
    [Jazor(Op.Import, "bool System.Threading.Volatile::Read(bool&)", DifferentialCase = Probe)]
    [Jazor(Op.Import, "int8 System.Threading.Volatile::Read(int8&)", DifferentialCase = Probe)]
    [Jazor(Op.Import, "uint8 System.Threading.Volatile::Read(uint8&)", DifferentialCase = Probe)]
    [Jazor(Op.Import, "int16 System.Threading.Volatile::Read(int16&)", DifferentialCase = Probe)]
    [Jazor(Op.Import, "uint16 System.Threading.Volatile::Read(uint16&)", DifferentialCase = Probe)]
    [Jazor(Op.Import, "int32 System.Threading.Volatile::Read(int32&)", DifferentialCase = ThreadModule.Probe)]
    [Jazor(Op.Import, "uint32 System.Threading.Volatile::Read(uint32&)", DifferentialCase = Probe)]
    [Jazor(Op.Import, "int64 System.Threading.Volatile::Read(int64&)", DifferentialCase = Probe)]
    [Jazor(Op.Import, "uint64 System.Threading.Volatile::Read(uint64&)", DifferentialCase = Probe)]
    [Jazor(Op.Import, "native int System.Threading.Volatile::Read(native int&)", DifferentialCase = Probe)]
    [Jazor(Op.Import, "native uint System.Threading.Volatile::Read(native uint&)", DifferentialCase = Probe)]
    [Jazor(Op.Import, "float32 System.Threading.Volatile::Read(float32&)", DifferentialCase = Probe)]
    [Jazor(Op.Import, "float64 System.Threading.Volatile::Read(float64&)", DifferentialCase = Probe)]
    public static object? VolatileRead(object? cell) =>
        JsRuntime.SharedAddress(ThreadingRuntime.Current, cell) is { } address
            ? JsRuntime.AtomicRead<object?>(address) : JsRuntime.GetRef<object?>(cell);

    // 共享槽直接接收写入值，不经过普通字段 setter。CIL 的 0/1 必须先还原为布尔值。
    [Jazor(Op.Import, "void System.Threading.Volatile::Write(bool&, bool)", DifferentialCase = Probe)]
    public static void VolatileWriteBoolean(object? cell, bool value) => Exchange(cell, JsRuntime.LiftBool(value));

    [Jazor(Op.Import, "void System.Threading.Volatile::Write(int8&, int8)", DifferentialCase = Probe)]
    [Jazor(Op.Import, "void System.Threading.Volatile::Write(uint8&, uint8)", DifferentialCase = Probe)]
    [Jazor(Op.Import, "void System.Threading.Volatile::Write(int16&, int16)", DifferentialCase = Probe)]
    [Jazor(Op.Import, "void System.Threading.Volatile::Write(uint16&, uint16)", DifferentialCase = Probe)]
    [Jazor(Op.Import, "void System.Threading.Volatile::Write(int32&, int32)", DifferentialCase = ThreadModule.Probe)]
    [Jazor(Op.Import, "void System.Threading.Volatile::Write(uint32&, uint32)", DifferentialCase = Probe)]
    [Jazor(Op.Import, "void System.Threading.Volatile::Write(int64&, int64)", DifferentialCase = Probe)]
    [Jazor(Op.Import, "void System.Threading.Volatile::Write(uint64&, uint64)", DifferentialCase = Probe)]
    [Jazor(Op.Import, "void System.Threading.Volatile::Write(native int&, native int)", DifferentialCase = Probe)]
    [Jazor(Op.Import, "void System.Threading.Volatile::Write(native uint&, native uint)", DifferentialCase = Probe)]
    [Jazor(Op.Import, "void System.Threading.Volatile::Write(float32&, float32)", DifferentialCase = Probe)]
    [Jazor(Op.Import, "void System.Threading.Volatile::Write(float64&, float64)", DifferentialCase = Probe)]
    public static void VolatileWrite(object? cell, object? value) => Exchange(cell, value);
}
