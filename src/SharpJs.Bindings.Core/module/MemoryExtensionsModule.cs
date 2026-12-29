using SharpJs.Bindings;
using SharpJs.Runtime;

namespace SharpJs.Bindings.Core;

/// <summary>System.MemoryExtensions 扩展绑定。</summary>
[SharpJs.Web.ESModule("clr/MemoryExtensionsModule.js")]
internal static class MemoryExtensionsModule
{
    [Jazor(Op.Import, "generic<1> bool System.MemoryExtensions::Contains(System.Span<T>, T)", PassEqualityType = "T",
        DifferentialCase = "language:arrays/ArraySpan.cs")]
    [Jazor(Op.Import, "generic<1> bool System.MemoryExtensions::Contains(System.ReadOnlySpan<T>, T)", PassEqualityType = "T",
        DifferentialCase = "language:arrays/ArraySpan.cs")]
    public static bool Contains(object? span, object? value, string tag)
        => RuntimeModule.ContainsSpanValue(span, value, tag, null, null);

    [Jazor(Op.Import, "generic<1> bool System.MemoryExtensions::Contains(System.Span<T>, T, System.Collections.Generic.IEqualityComparer<T>)",
        PassEqualityType = "T", PassComparerSlots = "T", DifferentialCase = "language:linq/QueryComparers.cs")]
    [Jazor(Op.Import, "generic<1> bool System.MemoryExtensions::Contains(System.ReadOnlySpan<T>, T, System.Collections.Generic.IEqualityComparer<T>)",
        PassEqualityType = "T", PassComparerSlots = "T", DifferentialCase = "language:linq/QueryComparers.cs")]
    public static bool ContainsWithComparer(object? span, object? value, object? comparer, string tag, string? equals)
        => RuntimeModule.ContainsSpanValue(span, value, tag, comparer, equals);
}
