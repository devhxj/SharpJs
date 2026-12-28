using SharpJs.Bindings;
using SharpJs.Runtime;

namespace SharpJs.Bindings.Core;

/// <summary>System.MemoryExtensions 扩展绑定。</summary>
[SharpJs.Web.ESModule("clr/MemoryExtensionsModule.js")]
internal static class MemoryExtensionsModule
{
    [Jazor(Op.Import, "generic<1> bool System.MemoryExtensions::Contains(System.Span<T>, T)",
        DifferentialCase = "language:arrays/ArraySpan.cs")]
    [Jazor(Op.Import, "generic<1> bool System.MemoryExtensions::Contains(System.ReadOnlySpan<T>, T)",
        DifferentialCase = "language:arrays/ArraySpan.cs")]
    public static bool Contains(object? span, object? value)
        => RuntimeModule.ContainsSpanValue(span, value);
}
