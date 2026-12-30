using SharpJs.BCL.Contracts;
using SharpJs.Web;

namespace SharpJs.BCL;

internal static partial class ExceptionModule
{
    // Synchronous protected scopes only. Async MoveNext pops before suspension.
    // The head is private to this compilation's runtime ES module.
    private static object? _activeHandler;

    [Jazor(Op.Import, RuntimeOp.HandlerEnter)]
    public static object? EnterHandler(object? select)
    {
        var frame = JsRuntime.NewObject();
        JsRuntime.Set(frame, "outer", _activeHandler);
        JsRuntime.Set(frame, "select", select);
        _activeHandler = frame;
        return frame;
    }

    [Jazor(Op.Import, RuntimeOp.HandlerLeave)]
    public static void LeaveHandler(object? frame)
        => _activeHandler = JsRuntime.Get(frame, "outer");

    /// <summary>挂起时 LeaveHandler 退出本次调用的所有处理器。恢复时保留内部嵌套，
    /// 将最外帧接到此刻的调用方，避免后续退出时重新激活已结束的调用。</summary>
    [Jazor(Op.Import, RuntimeOp.HandlerResume)]
    public static void ResumeHandlers(object? first, object? last)
    {
        JsRuntime.Set(first, "outer", _activeHandler);
        _activeHandler = last;
    }

    private static int SelectClause(object? frame, object? error)
    {
        // Filters run outside the original search. A nested throw in the predicate
        // must not recursively search the same handler or any of its callers.
        var saved = _activeHandler;
        _activeHandler = null;
        try
        {
            var result = JsRuntime.Invoke1(JsRuntime.Get(frame, "select"), error);
            return JsRuntime.ToInt32(JsRuntime.ToNumber(result));
        }
        finally
        {
            _activeHandler = saved;
        }
    }

    private static object? TakeSelection(object? frame, object? error)
    {
        var pending = JsRuntime.Get(frame, "pending");
        if (JsRuntime.IsNullish(pending)) return null;
        JsRuntime.Set(frame, "pending", null);
        return JsRuntime.StrictEquals(JsRuntime.Get(pending, "error"), error) ? pending : null;
    }

    // Search before the first finally. The selection travels separately from the
    // exception so even frozen host errors keep their original identity.
    [Jazor(Op.Import, RuntimeOp.UnwindSearch)]
    public static object? BeforeUnwind(object? error)
    {
        var frame = _activeHandler;
        if (frame is null) return null;
        var pending = TakeSelection(frame, error);
        if (pending is not null) return pending;
        var selected = -1;
        while (frame is not null)
        {
            selected = SelectClause(frame, error);
            if (selected >= 0) break;
            frame = JsRuntime.Get(frame, "outer");
        }
        var result = JsRuntime.NewObject();
        JsRuntime.Set(result, "error", error);
        JsRuntime.Set(result, "target", frame);
        JsRuntime.SetInt32(result, "clause", selected);
        return result;
    }

    // Called only on normal completion of cleanup. If cleanup throws, its new
    // exception starts an independent search and the old selection is discarded.
    [Jazor(Op.Import, RuntimeOp.UnwindResume)]
    public static void ResumeUnwind(object? result)
    {
        if (result is not null && _activeHandler is not null)
            JsRuntime.Set(_activeHandler, "pending", result);
    }

    [Jazor(Op.Import, RuntimeOp.HandlerMatch)]
    public static int MatchHandler(object? frame, object? error)
    {
        var pending = TakeSelection(frame, error);
        if (pending is null) return SelectClause(frame, error);
        if (JsRuntime.StrictEquals(JsRuntime.Get(pending, "target"), frame))
            return JsRuntime.GetInt32(pending, "clause");
        ResumeUnwind(pending);
        return -1;
    }
}
