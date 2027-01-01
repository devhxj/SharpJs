using SharpJs.BCL.Contracts;
using SharpJs.Web;

namespace SharpJs.BCL;

internal static partial class TaskModule
{
    [Jazor(Op.Import, "System.Threading.Tasks.Task System.Threading.Tasks.Task::Delay(int32, System.Threading.CancellationToken)", DifferentialCase = "language:async-iterators/TokenCallbacks.cs")]
    public static unsafe object? DelayTaskWithCancellation(int milliseconds, object? token)
    {
        ValidateDelay(milliseconds);
        var value = RuntimeModule.Deref(token);
        var source = CancellationTokenModule.TokenSource(value);
        if (CancellationTokenModule.Requested(source)) return RejectedTask(CancellationTokenModule.CreateCancellationError(true, "A task was canceled.", value), true);
        if (JsRuntime.IsNullish(source) || JsRuntime.GetBoolean(source, "$disposed")) return StartDelay(milliseconds);
        if (milliseconds == 0) return CreateCompletedTask();
        var task = CreateTask();
        var registration = CancellationTokenModule.AddTokenCallback(source, JsRuntime.Function(&CancelDelay), task);
        JsRuntime.Set(task, "$registration", registration);
        if (milliseconds != -1)
            JsRuntime.Set(task, "$timerId", JsRuntime.SetTimeoutId(
                JsRuntime.BindReceiver(JsRuntime.Function(&CompleteDelay), task), milliseconds));
        return task;
    }

    // 延时与取消只有一方完成。到期后源不能继续持有任务，取消后宿主计时器也不能保活任务。
    private static void CompleteDelay(object? task)
    {
        CancellationTokenModule.Unregister(JsRuntime.Get(task, "$registration"));
        JsRuntime.Set(task, "$registration", null);
        JsRuntime.Set(task, "$timerId", null);
        ResolveTask(task, JsRuntime.Undefined());
    }

    private static void CancelDelay(object? task)
    {
        var token = CancellationTokenModule.RegisteredToken(JsRuntime.Get(task, "$registration"));
        JsRuntime.Set(task, "$registration", null);
        CancellationTokenModule.ClearTimer(task);
        FailTask(task, CancellationTokenModule.CreateCancellationError(true, "A task was canceled.", token), true);
    }

    [Jazor(Op.Import, "System.Threading.Tasks.Task System.Threading.Tasks.Task::WhenAll(System.ReadOnlySpan<System.Threading.Tasks.Task>)", DifferentialCase = "language:async-iterators/TaskWhenAll.cs")]
    public static object? WhenAllSpan(object? span) => WhenAllCore(SpanTasks(span), null, null);

    [Jazor(Op.Import, "generic<1> System.Threading.Tasks.Task<TResult[]> System.Threading.Tasks.Task::WhenAll(System.ReadOnlySpan<System.Threading.Tasks.Task<TResult>>)", Context = ImportContext.Sequence, DifferentialCase = "language:async-iterators/TaskWhenAll.cs")]
    public static object? WhenAllSpanResults(object? span, string type, object factory, BoundaryProjection? projection = null) =>
        WhenAllCore(SpanTasks(span), factory, projection);

    [Jazor(Op.Import, "System.Threading.Tasks.Task System.Threading.Tasks.Task::WhenAll(System.Collections.Generic.IEnumerable<System.Threading.Tasks.Task>)", DifferentialCase = "language:async-iterators/TaskWhenAll.cs")]
    public static object? WhenAllEnumerable(object? tasks) => WhenAllCore(MaterializeTasks(tasks), null, null);

    [Jazor(Op.Import, "generic<1> System.Threading.Tasks.Task<TResult[]> System.Threading.Tasks.Task::WhenAll(System.Collections.Generic.IEnumerable<System.Threading.Tasks.Task<TResult>>)", Context = ImportContext.Sequence, DifferentialCase = "language:async-iterators/TaskWhenAll.cs")]
    public static object? WhenAllEnumerableResults(object? tasks, string type, object factory, BoundaryProjection? projection = null) =>
        WhenAllCore(MaterializeTasks(tasks), factory, projection);

    private static object? SpanTasks(object? span)
    {
        var s = RuntimeModule.Deref(span);
        if (JsRuntime.IsNullish(s)) return JsRuntime.NewArray();
        if (JsRuntime.IsNotNullish(JsRuntime.Get(s, "$ref")))
        {
            var single = JsRuntime.NewArray();
            JsRuntime.SetIndex(single, 0, RuntimeModule.Deref(JsRuntime.Get(s, "$ref")));
            return single;
        }
        var source = JsRuntime.Get(s, "$arr");
        var length = JsRuntime.GetInt32(s, "$len");
        if (JsRuntime.IsNullish(source) || length <= 0) return JsRuntime.NewArray();
        var start = JsRuntime.GetInt32(s, "$start");
        var result = JsRuntime.NewArray();
        for (var i = 0; i < length; i++)
            JsRuntime.SetIndex(result, i, JsRuntime.GetIndex(source, start + i));
        return result;
    }

    private static object? MaterializeTasks(object? source)
    {
        if (JsRuntime.IsNullish(source)) throw new ArgumentNullException("tasks");
        if (JsRuntime.IsArray(source)) return source;
        var iterator = JsRuntime.Iterator(source);
        var result = JsRuntime.NewArray();
        var count = 0;
        try
        {
            while (true)
            {
                var step = JsRuntime.Next(iterator);
                if (JsRuntime.GetBoolean(step, "done")) break;
                JsRuntime.SetIndex(result, count, JsRuntime.Get(step, "value"));
                count = count + 1;
            }
        }
        finally
        {
            JsRuntime.CloseIterator(iterator);
        }
        return result;
    }

    /// <summary>四个 FromCanceled 工厂都要求令牌已经取消。异常保留原令牌，完成状态区别于 FromException。</summary>
    [Jazor(Op.Import, RuntimeOp.TaskFromCanceled, "System.Threading.Tasks.Task System.Threading.Tasks.Task::FromCanceled(System.Threading.CancellationToken)", DifferentialCase = "language:async-iterators/ValueTaskStates.cs")]
    [Jazor(Op.Import, RuntimeOp.TaskFromCanceled, "generic<1> System.Threading.Tasks.Task<TResult> System.Threading.Tasks.Task::FromCanceled(System.Threading.CancellationToken)", DifferentialCase = "language:async-iterators/ValueTaskStates.cs")]
    [Jazor(Op.Import, "System.Threading.Tasks.ValueTask System.Threading.Tasks.ValueTask::FromCanceled(System.Threading.CancellationToken)", DifferentialCase = "language:async-iterators/ValueTaskStates.cs")]
    [Jazor(Op.Import, "generic<1> System.Threading.Tasks.ValueTask<TResult> System.Threading.Tasks.ValueTask::FromCanceled(System.Threading.CancellationToken)", DifferentialCase = "language:async-iterators/ValueTaskStates.cs")]
    public static object? TaskFromCanceled(object? token)
    {
        var value = RuntimeModule.Deref(token);
        if (!CancellationTokenModule.Requested(CancellationTokenModule.TokenSource(value))) throw new ArgumentOutOfRangeException("cancellationToken");
        return RejectedTask(CancellationTokenModule.CreateCancellationError(true, "A task was canceled.", value), true);
    }

    // MemoryStream 将同步写入抛出的取消异常直接交给内部工厂。此处必须保留异常身份，
    // 即便异常携带的令牌并未触发，也不能改走公开的 FromCanceled(CancellationToken)。
    [Jazor(Op.Import, "System.Threading.Tasks.Task System.Threading.Tasks.Task::FromCanceled(System.OperationCanceledException)",
        TargetAssembly = "System.Private.CoreLib", DifferentialCase = "StreamOperations.CanceledWriter")]
    public static object? FromCancellationError(object error) => RejectedTask(error, true);

    internal static object? RejectedTask(object? error, bool canceled)
    {
        var task = CreateTask();
        FailTask(task, error, canceled);
        return task;
    }
}
