using System.Threading.Tasks.Sources;
using SharpJs.BCL.Contracts;
using SharpJs.Web;

namespace SharpJs.BCL;

/// <summary>ContinueWith 的注册状态。回调始终接收原始前置任务，绝不把 Promise 的通知值当作任务。</summary>
internal sealed class TaskContinuation(object task, object next, object callback, object? token, TaskContinuationOptions options,
    bool returns, BoundaryProjection? projection) : IShapeObject
{
    public object? Task { get; set; } = task;
    public object? Next { get; set; } = next;
    public object? Callback { get; set; } = callback;
    public object? Token { get; set; } = token;
    public TaskContinuationOptions Options { get; } = options;
    public bool Returns { get; } = returns;
    public BoundaryProjection? Projection { get; set; } = projection;
    public object? Registration { get; set; }
}

[Jazor(Op.Allowed, "System.Threading.Tasks.TaskScheduler")]
internal static partial class TaskModule
{
    private static object? _defaultScheduler;

    /// <summary>单线程默认调度器只提供稳定身份。普通回调交给 Promise 微任务队列。</summary>
    [Jazor(Op.Import, "System.Threading.Tasks.TaskScheduler System.Threading.Tasks.TaskScheduler::get_Default()", DifferentialCase = OverloadCase)]
    [Jazor(Op.Import, "System.Threading.Tasks.TaskScheduler System.Threading.Tasks.TaskScheduler::get_Current()", DifferentialCase = OverloadCase)]
    public static object DefaultScheduler() => _defaultScheduler ??= JsRuntime.NewObject();

    [Jazor(Op.Import, "instance object System.Threading.Tasks.Task::get_AsyncState()", DifferentialCase = OverloadCase)]
    public static object? AsyncState(object? task) => Completion(task).AsyncState;

    private const TaskContinuationOptions Exclusions = TaskContinuationOptions.NotOnRanToCompletion |
        TaskContinuationOptions.NotOnCanceled | TaskContinuationOptions.NotOnFaulted;

    private const TaskContinuationOptions KnownOptions = Exclusions | TaskContinuationOptions.ExecuteSynchronously |
        TaskContinuationOptions.LazyCancellation | TaskContinuationOptions.PreferFairness | TaskContinuationOptions.LongRunning |
        TaskContinuationOptions.AttachedToParent | TaskContinuationOptions.DenyChildAttach | TaskContinuationOptions.HideScheduler |
        TaskContinuationOptions.RunContinuationsAsynchronously;

    /// <summary>先校验再注册。普通完成与拒绝使用同一回调，前置任务的终态只决定过滤条件。
    /// ExecuteSynchronously 在允许内联时使用同步通知，不能提前展开回调返回的 Task。</summary>
    private static unsafe object Schedule(object task, IInvocationCallback? callback, object? state, object? token,
        TaskContinuationOptions options, object? scheduler, bool returns, BoundaryProjection? projection)
    {
        RuntimeModule.EnsureNotNull(task);
        if (callback == null) throw new ArgumentNullException(returns ? "continuationFunction" : "continuationAction");
        if (scheduler == null) throw new ArgumentNullException("scheduler");
        var synchronous = (options & TaskContinuationOptions.ExecuteSynchronously) != 0;
        if ((options & ~KnownOptions) != 0 || (options & Exclusions) == Exclusions ||
            synchronous && (options & TaskContinuationOptions.LongRunning) != 0)
            throw new ArgumentOutOfRangeException("continuationOptions");
        if (!JsRuntime.StrictEquals(scheduler, DefaultScheduler()))
            throw new NotSupportedException("A custom TaskScheduler cannot run on the JS event loop.");
        var next = CreateTask();
        var output = Completion(next);
        output.AsyncState = state;
        output.RunAsynchronously = (options & TaskContinuationOptions.RunContinuationsAsynchronously) != 0;
        var handler = ContextModule.CaptureCallback(callback, CallbackDispatch.Default);
        var continuation = new TaskContinuation(task, next, handler, token, options, returns, projection);
        if (token != null && (options & TaskContinuationOptions.LazyCancellation) == 0)
        {
            var registration = CancellationTokenModule.RegisterState(token,
                JsRuntime.Function<TaskContinuation>(&CancelContinuation), continuation);
            // 已取消的令牌会在 RegisterState 内同步完成 next，不能把空注册写回已释放的状态。
            if (TaskIsCanceled(next)) return next;
            continuation.Registration = registration;
        }

        var promise = TrackTask(task);
        var resume = JsRuntime.BindReceiver(JsRuntime.Function<TaskContinuation>(&RunContinuation), continuation);
        if (synchronous && (TaskIsCompleted(task) || !Completion(task).RunAsynchronously))
            ObserveCompletion(promise, resume);
        else
            JsRuntime.PromiseThen(promise, resume, resume);
        return next;
    }

    private static object? CancelContinuation(TaskContinuation continuation)
    {
        // Promise.then 不能撤销订阅。前置任务可能永不完成，取消时只留下一个空回调壳。
        // 在 FailTask 通知同步观察者之前切断对后续任务、用户状态和令牌源的引用。
        var next = continuation.Next;
        var token = continuation.Token ?? CancellationTokenModule.GetNone();
        continuation.Callback = null;
        continuation.Task = null;
        continuation.Next = null;
        continuation.Registration = null;
        continuation.Projection = null;
        continuation.Token = null;
        return FailTask(next, CancellationTokenModule.CreateCancellationError(true, "A task was canceled.", token), true);
    }

    private static void RunContinuation(TaskContinuation continuation, object? ignored)
    {
        var callback = continuation.Callback;
        if (callback == null) return;
        continuation.Callback = null;
        CancellationTokenModule.Unregister(continuation.Registration);
        var task = continuation.Task;
        var skip = Status(task) switch
        {
            ValueTaskSourceStatus.Succeeded => TaskContinuationOptions.NotOnRanToCompletion,
            ValueTaskSourceStatus.Faulted => TaskContinuationOptions.NotOnFaulted,
            _ => TaskContinuationOptions.NotOnCanceled
        };
        if ((continuation.Options & skip) != 0 || CancellationTokenModule.IsCancellationRequested(continuation.Token))
        {
            CancelContinuation(continuation);
            return;
        }

        var next = continuation.Next;
        try
        {
            var result = JsRuntime.Invoke2(callback, task, Completion(next).AsyncState);
            CompleteTask(next, continuation.Returns ? result : JsRuntime.Undefined(), continuation.Projection);
        }
        catch (System.Exception error)
        {
            // 只有回调以自身已取消的令牌确认取消，才把异常解释为 Canceled。
            var canceled = CancellationTokenModule.IsCancellationRequested(continuation.Token) &&
                RuntimeModule.IsInstance(error, "System.OperationCanceledException") != null &&
                CancellationTokenModule.TokenEquals(CancellationTokenModule.ExceptionToken(error), continuation.Token);
            FailTask(next, error, canceled);
        }
    }
}
