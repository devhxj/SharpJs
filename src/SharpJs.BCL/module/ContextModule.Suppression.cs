using SharpJs.BCL.Contracts;
using SharpJs.Web;

namespace SharpJs.BCL;

[Jazor(Op.Allowed, "System.Threading.AsyncFlowControl", Carrier = ValueCarrier.Number)]
internal static partial class ContextModule
{
    private const string SuppressionCase = "ExecutionFlow.Suppression";

    // AsyncFlowControl 是值类型。非零值保存创建线程身份，副本在 Undo 后仍须单独检查上下文。
    [Jazor(Op.Import, "instance void System.Threading.AsyncFlowControl::.ctor()",
        DefaultValueFor = "System.Threading.AsyncFlowControl", DifferentialCase = SuppressionCase)]
    public static int EmptyControl() => 0;

    [Jazor(Op.Import, RuntimeOp.SuppressExecutionFlow, "System.Threading.AsyncFlowControl System.Threading.ExecutionContext::SuppressFlow()",
        DifferentialCase = SuppressionCase)]
    public static int SuppressFlow()
    {
        if (IsFlowSuppressed()) return EmptyControl();
        Execution = new LogicalContext(Execution?.Entries, true);
        return ThreadModule.Current().Id;
    }

    [Jazor(Op.Import, "bool System.Threading.ExecutionContext::IsFlowSuppressed()", DifferentialCase = SuppressionCase)]
    public static bool IsFlowSuppressed() => Execution != null && Execution.Suppressed;

    [Jazor(Op.Import, "void System.Threading.ExecutionContext::RestoreFlow()", DifferentialCase = SuppressionCase)]
    public static void RestoreFlow()
    {
        if (!IsFlowSuppressed()) throw new InvalidOperationException(FrameworkResources.InvalidOperation_CannotRestoreUnsuppressedFlow);
        Execution = Execution?.Entries is { } entries ? new LogicalContext(entries) : null;
    }

    [Jazor(Op.Import, "instance void System.Threading.AsyncFlowControl::Dispose()", DifferentialCase = SuppressionCase)]
    [Jazor(Op.Import, "instance void System.Threading.AsyncFlowControl::Undo()", DifferentialCase = SuppressionCase)]
    public static void UndoFlow(object? receiver)
    {
        int owner = JsRuntime.IntegerValue(RuntimeModule.Deref(receiver));
        if (owner == 0) return;
        if (owner != ThreadModule.Current().Id) throw new InvalidOperationException(FrameworkResources.InvalidOperation_CannotUseAFCOtherThread);
        if (!IsFlowSuppressed()) throw new InvalidOperationException(FrameworkResources.InvalidOperation_AsyncFlowCtrlCtxMismatch);
        if (RuntimeModule.IsReference(receiver)) JsRuntime.SetRef(receiver, EmptyControl());
        RestoreFlow();
    }

    [Jazor(Op.Import, "instance bool System.Threading.AsyncFlowControl::Equals(System.Threading.AsyncFlowControl)", DifferentialCase = SuppressionCase)]
    [Jazor(Op.Import, "bool System.Threading.AsyncFlowControl::op_Equality(System.Threading.AsyncFlowControl, System.Threading.AsyncFlowControl)", DifferentialCase = SuppressionCase)]
    public static bool SameControl(object? a, int b) => JsRuntime.IntegerValue(RuntimeModule.Deref(a)) == b;

    [Jazor(Op.Import, "bool System.Threading.AsyncFlowControl::op_Inequality(System.Threading.AsyncFlowControl, System.Threading.AsyncFlowControl)", DifferentialCase = SuppressionCase)]
    public static bool DifferentControl(object? a, int b) => !SameControl(a, b);

    [Jazor(Op.Import, "instance bool System.Threading.AsyncFlowControl::Equals(object)", DifferentialCase = SuppressionCase)]
    public static bool SameControlBox(object? receiver, object? other) =>
        RuntimeModule.ScalarEqualsObject(receiver, other, "System.Threading.AsyncFlowControl");

    [Jazor(Op.Import, "instance int32 System.Threading.AsyncFlowControl::GetHashCode()", DifferentialCase = SuppressionCase)]
    public static int ControlHash(object? receiver) => JsRuntime.IntegerValue(RuntimeModule.Deref(receiver));
}
