using SharpJs.Web;

namespace SharpJs.Bindings.Core;

internal static class SpanT1Module<T>
{
    // Read-only access changes the CIL contract but preserves the backing view.
    [ESBinding(BindingOp.Inline, "System.ReadOnlySpan<T> System.Span<T>::op_Implicit(System.Span<T>)",
        "__arg1", DifferentialCase = "Ranges.SharedView")]
    public static extern object _1778c3717da86e70(object span);
}
