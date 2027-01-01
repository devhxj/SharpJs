using System.Threading.Tasks.Sources;
using SharpJs.BCL.Contracts;
using SharpJs.Web;

namespace SharpJs.BCL;

internal static partial class TaskModule
{
    private const string RunCase = "Scheduling.Run";

    private sealed class Scheduled(object task, object callback, object? token, bool unwrap, bool action,
        BoundaryProjection? projection) : IShapeObject
    {
        public object Task { get; } = task;
        public object Callback { get; } = callback;
        public object? Token { get; } = token;
        public bool Unwrap { get; } = unwrap;
        public bool Action { get; } = action;
        public BoundaryProjection? Projection { get; } = projection;
        public object? Registration { get; set; }
    }

    [Jazor(Op.Import, "System.Threading.Tasks.Task System.Threading.Tasks.Task::Run(System.Action)", DifferentialCase = RunCase)]
    public static object RunAction(object? action) => Submit(action, null, false, true, null);

    [Jazor(Op.Import, "System.Threading.Tasks.Task System.Threading.Tasks.Task::Run(System.Action, System.Threading.CancellationToken)", DifferentialCase = RunCase)]
    public static object RunActionToken(object? action, object? token) => Submit(action, token, false, true, null);

    [Jazor(Op.Import, "generic<1> System.Threading.Tasks.Task<TResult> System.Threading.Tasks.Task::Run(System.Func<TResult>)",
        Context = ImportContext.TaskResult, DifferentialCase = RunCase)]
    public static object RunFunction(object? function, BoundaryProjection? projection = null) =>
        Submit(function, null, false, false, projection);

    [Jazor(Op.Import, "generic<1> System.Threading.Tasks.Task<TResult> System.Threading.Tasks.Task::Run(System.Func<TResult>, System.Threading.CancellationToken)",
        Context = ImportContext.TaskResult, DifferentialCase = RunCase)]
    public static object RunFunctionToken(object? function, object? token, BoundaryProjection? projection = null) =>
        Submit(function, token, false, false, projection);

    [Jazor(Op.Import, "System.Threading.Tasks.Task System.Threading.Tasks.Task::Run(System.Func<System.Threading.Tasks.Task>)", DifferentialCase = RunCase)]
    public static object RunAsync(object? function) => Submit(function, null, true, false, null);

    [Jazor(Op.Import, "System.Threading.Tasks.Task System.Threading.Tasks.Task::Run(System.Func<System.Threading.Tasks.Task>, System.Threading.CancellationToken)", DifferentialCase = RunCase)]
    public static object RunAsyncToken(object? function, object? token) => Submit(function, token, true, false, null);

    [Jazor(Op.Import, "generic<1> System.Threading.Tasks.Task<TResult> System.Threading.Tasks.Task::Run(System.Func<System.Threading.Tasks.Task<TResult>>)",
        Context = ImportContext.TaskResult, DifferentialCase = RunCase)]
    public static object RunAsyncFunction(object? function, BoundaryProjection? projection = null) =>
        Submit(function, null, true, false, projection);

    [Jazor(Op.Import, "generic<1> System.Threading.Tasks.Task<TResult> System.Threading.Tasks.Task::Run(System.Func<System.Threading.Tasks.Task<TResult>>, System.Threading.CancellationToken)",
        Context = ImportContext.TaskResult, DifferentialCase = RunCase)]
    public static object RunAsyncFunctionToken(object? function, object? token, BoundaryProjection? projection = null) =>
        Submit(function, token, true, false, projection);

    /// <summary>默认调度器在当前事件循环投递工作。提交时捕获逻辑环境，执行时不带调用方的同步上下文。</summary>
    private static unsafe object Submit(object? callback, object? token, bool unwrap, bool action, BoundaryProjection? projection)
    {
        if (callback == null) throw new ArgumentNullException(action ? "action" : "function");
        var task = CreateTask();
        var work = new Scheduled(task, callback, token, unwrap, action, projection);
        if (token != null)
        {
            work.Registration = CancellationTokenModule.RegisterState(token, JsRuntime.Function<Scheduled>(&CancelScheduled), work);
            if (TaskIsCanceled(task)) return task;
        }
        ContextModule.Queue(JsRuntime.Function<Scheduled>(&ExecuteScheduled), work, null);
        return task;
    }

    private static object? CancelScheduled(Scheduled work) =>
        FailTask(work.Task, CancellationTokenModule.CreateCancellationError(true, "A task was canceled.",
            work.Token ?? CancellationTokenModule.GetNone()), true);

    private static unsafe void ExecuteScheduled(Scheduled work, object? ignored)
    {
        // 执行开始后令牌只通过回调自己的检查生效。即便回调同步取消了令牌，它仍能正常返回。
        CancellationTokenModule.Unregister(work.Registration);
        if (TaskIsCanceled(work.Task)) return;
        try
        {
            var result = JsRuntime.Apply0(work.Callback, null);
            if (!work.Unwrap)
                CompleteTask(work.Task, work.Action ? JsRuntime.Undefined() : result, work.Projection);
            else if (result == null)
                CancelScheduled(work);
            else
                ObserveCompletion(TrackTask(result), JsRuntime.BindReceiver(JsRuntime.Function<Scheduled>(&FinishScheduled), work));
        }
        catch (System.Exception error)
        {
            bool canceled = RuntimeModule.IsInstance(error, "System.OperationCanceledException") != null &&
                (work.Unwrap || CancellationTokenModule.IsCancellationRequested(work.Token) &&
                    CancellationTokenModule.TokenEquals(CancellationTokenModule.ExceptionToken(error), work.Token));
            FailTask(work.Task, error, canceled);
        }
    }

    // 读完成记录方能区分取消和异常，并保留嵌套 Task 的 CLR 返回值及 WhenAll 的完整异常集。
    private static void FinishScheduled(Scheduled work, object? inner)
    {
        var completion = Completion(inner);
        if (completion.Status == ValueTaskSourceStatus.Succeeded)
            CompleteTask(work.Task, completion.Result, work.Projection);
        else
            FailTask(work.Task, completion.Error, completion.Status == ValueTaskSourceStatus.Canceled, completion.Errors);
    }
}
