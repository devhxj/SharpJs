using SharpJs.BCL.Contracts;

namespace SharpJs.BCL;

internal static partial class TaskModule
{
    private const string ContinuationCase = "language:audit/async/Continuations.cs";
    private const string OverloadCase = "language:audit/async/ContinuationOverloads.cs";

    [Jazor(Op.Import, "instance System.Threading.Tasks.Task System.Threading.Tasks.Task::ContinueWith(System.Action<System.Threading.Tasks.Task>)",
        Context = ImportContext.TaskContinuation, DifferentialCase = OverloadCase)]
    [Jazor(Op.Import, "instance System.Threading.Tasks.Task System.Threading.Tasks.Task<TResult>::ContinueWith(System.Action<System.Threading.Tasks.Task<TResult>>)",
        Context = ImportContext.TaskContinuation, DifferentialCase = ContinuationCase)]
    public static object ContinueAction(object task, IInvocationCallback? callback) =>
        Schedule(task, callback, null, null, TaskContinuationOptions.None, DefaultScheduler(),
            false, null);

    [Jazor(Op.Import, "instance System.Threading.Tasks.Task System.Threading.Tasks.Task::ContinueWith(System.Action<System.Threading.Tasks.Task>, System.Threading.CancellationToken)",
        Context = ImportContext.TaskContinuation, DifferentialCase = OverloadCase)]
    [Jazor(Op.Import, "instance System.Threading.Tasks.Task System.Threading.Tasks.Task<TResult>::ContinueWith(System.Action<System.Threading.Tasks.Task<TResult>>, System.Threading.CancellationToken)",
        Context = ImportContext.TaskContinuation, DifferentialCase = OverloadCase)]
    public static object ContinueActionWithToken(object task, IInvocationCallback? callback, object? token) =>
        Schedule(task, callback, null, token, TaskContinuationOptions.None, DefaultScheduler(),
            false, null);

    [Jazor(Op.Import, "instance System.Threading.Tasks.Task System.Threading.Tasks.Task::ContinueWith(System.Action<System.Threading.Tasks.Task>, System.Threading.Tasks.TaskScheduler)",
        Context = ImportContext.TaskContinuation, DifferentialCase = OverloadCase)]
    [Jazor(Op.Import, "instance System.Threading.Tasks.Task System.Threading.Tasks.Task<TResult>::ContinueWith(System.Action<System.Threading.Tasks.Task<TResult>>, System.Threading.Tasks.TaskScheduler)",
        Context = ImportContext.TaskContinuation, DifferentialCase = OverloadCase)]
    public static object ContinueActionOnScheduler(object task, IInvocationCallback? callback, object? scheduler) =>
        Schedule(task, callback, null, null, TaskContinuationOptions.None, scheduler,
            false, null);

    [Jazor(Op.Import, "instance System.Threading.Tasks.Task System.Threading.Tasks.Task::ContinueWith(System.Action<System.Threading.Tasks.Task>, System.Threading.Tasks.TaskContinuationOptions)",
        Context = ImportContext.TaskContinuation, DifferentialCase = OverloadCase)]
    [Jazor(Op.Import, "instance System.Threading.Tasks.Task System.Threading.Tasks.Task<TResult>::ContinueWith(System.Action<System.Threading.Tasks.Task<TResult>>, System.Threading.Tasks.TaskContinuationOptions)",
        Context = ImportContext.TaskContinuation, DifferentialCase = ContinuationCase)]
    public static object ContinueActionWithOptions(object task, IInvocationCallback? callback, TaskContinuationOptions options) =>
        Schedule(task, callback, null, null, options, DefaultScheduler(),
            false, null);

    [Jazor(Op.Import, "instance System.Threading.Tasks.Task System.Threading.Tasks.Task::ContinueWith(System.Action<System.Threading.Tasks.Task>, System.Threading.CancellationToken, System.Threading.Tasks.TaskContinuationOptions, System.Threading.Tasks.TaskScheduler)",
        Context = ImportContext.TaskContinuation, DifferentialCase = OverloadCase)]
    [Jazor(Op.Import, "instance System.Threading.Tasks.Task System.Threading.Tasks.Task<TResult>::ContinueWith(System.Action<System.Threading.Tasks.Task<TResult>>, System.Threading.CancellationToken, System.Threading.Tasks.TaskContinuationOptions, System.Threading.Tasks.TaskScheduler)",
        Context = ImportContext.TaskContinuation, DifferentialCase = OverloadCase)]
    public static object ContinueActionScheduled(object task, IInvocationCallback? callback, object? token, TaskContinuationOptions options, object? scheduler) =>
        Schedule(task, callback, null, token, options, scheduler,
            false, null);

    [Jazor(Op.Import, "instance System.Threading.Tasks.Task System.Threading.Tasks.Task::ContinueWith(System.Action<System.Threading.Tasks.Task, object>, object)",
        Context = ImportContext.TaskContinuation, DifferentialCase = OverloadCase)]
    [Jazor(Op.Import, "instance System.Threading.Tasks.Task System.Threading.Tasks.Task<TResult>::ContinueWith(System.Action<System.Threading.Tasks.Task<TResult>, object>, object)",
        Context = ImportContext.TaskContinuation, DifferentialCase = OverloadCase)]
    public static object ContinueActionState(object task, IInvocationCallback? callback, object? state) =>
        Schedule(task, callback, state, null, TaskContinuationOptions.None, DefaultScheduler(),
            false, null);

    [Jazor(Op.Import, "instance System.Threading.Tasks.Task System.Threading.Tasks.Task::ContinueWith(System.Action<System.Threading.Tasks.Task, object>, object, System.Threading.CancellationToken)",
        Context = ImportContext.TaskContinuation, DifferentialCase = OverloadCase)]
    [Jazor(Op.Import, "instance System.Threading.Tasks.Task System.Threading.Tasks.Task<TResult>::ContinueWith(System.Action<System.Threading.Tasks.Task<TResult>, object>, object, System.Threading.CancellationToken)",
        Context = ImportContext.TaskContinuation, DifferentialCase = OverloadCase)]
    public static object ContinueActionStateWithToken(object task, IInvocationCallback? callback, object? state, object? token) =>
        Schedule(task, callback, state, token, TaskContinuationOptions.None, DefaultScheduler(),
            false, null);

    [Jazor(Op.Import, "instance System.Threading.Tasks.Task System.Threading.Tasks.Task::ContinueWith(System.Action<System.Threading.Tasks.Task, object>, object, System.Threading.Tasks.TaskScheduler)",
        Context = ImportContext.TaskContinuation, DifferentialCase = OverloadCase)]
    [Jazor(Op.Import, "instance System.Threading.Tasks.Task System.Threading.Tasks.Task<TResult>::ContinueWith(System.Action<System.Threading.Tasks.Task<TResult>, object>, object, System.Threading.Tasks.TaskScheduler)",
        Context = ImportContext.TaskContinuation, DifferentialCase = OverloadCase)]
    public static object ContinueActionStateOnScheduler(object task, IInvocationCallback? callback, object? state, object? scheduler) =>
        Schedule(task, callback, state, null, TaskContinuationOptions.None, scheduler,
            false, null);

    [Jazor(Op.Import, "instance System.Threading.Tasks.Task System.Threading.Tasks.Task::ContinueWith(System.Action<System.Threading.Tasks.Task, object>, object, System.Threading.Tasks.TaskContinuationOptions)",
        Context = ImportContext.TaskContinuation, DifferentialCase = OverloadCase)]
    [Jazor(Op.Import, "instance System.Threading.Tasks.Task System.Threading.Tasks.Task<TResult>::ContinueWith(System.Action<System.Threading.Tasks.Task<TResult>, object>, object, System.Threading.Tasks.TaskContinuationOptions)",
        Context = ImportContext.TaskContinuation, DifferentialCase = OverloadCase)]
    public static object ContinueActionStateWithOptions(object task, IInvocationCallback? callback, object? state, TaskContinuationOptions options) =>
        Schedule(task, callback, state, null, options, DefaultScheduler(),
            false, null);

    [Jazor(Op.Import, "instance System.Threading.Tasks.Task System.Threading.Tasks.Task::ContinueWith(System.Action<System.Threading.Tasks.Task, object>, object, System.Threading.CancellationToken, System.Threading.Tasks.TaskContinuationOptions, System.Threading.Tasks.TaskScheduler)",
        Context = ImportContext.TaskContinuation, DifferentialCase = OverloadCase)]
    [Jazor(Op.Import, "instance System.Threading.Tasks.Task System.Threading.Tasks.Task<TResult>::ContinueWith(System.Action<System.Threading.Tasks.Task<TResult>, object>, object, System.Threading.CancellationToken, System.Threading.Tasks.TaskContinuationOptions, System.Threading.Tasks.TaskScheduler)",
        Context = ImportContext.TaskContinuation, DifferentialCase = OverloadCase)]
    public static object ContinueActionStateScheduled(object task, IInvocationCallback? callback, object? state, object? token, TaskContinuationOptions options, object? scheduler) =>
        Schedule(task, callback, state, token, options, scheduler,
            false, null);

    [Jazor(Op.Import, "generic<1> instance System.Threading.Tasks.Task<TNewResult> System.Threading.Tasks.Task::ContinueWith(System.Func<System.Threading.Tasks.Task, TNewResult>)",
        Context = ImportContext.TaskContinuation, DifferentialCase = OverloadCase)]
    [Jazor(Op.Import, "generic<1> instance System.Threading.Tasks.Task<TNewResult> System.Threading.Tasks.Task<TResult>::ContinueWith(System.Func<System.Threading.Tasks.Task<TResult>, TNewResult>)",
        Context = ImportContext.TaskContinuation, DifferentialCase = ContinuationCase)]
    public static object ContinueResult(object task, IInvocationCallback? callback, BoundaryProjection? projection = null) =>
        Schedule(task, callback, null, null, TaskContinuationOptions.None, DefaultScheduler(),
            true, projection);

    [Jazor(Op.Import, "generic<1> instance System.Threading.Tasks.Task<TNewResult> System.Threading.Tasks.Task::ContinueWith(System.Func<System.Threading.Tasks.Task, TNewResult>, System.Threading.CancellationToken)",
        Context = ImportContext.TaskContinuation, DifferentialCase = OverloadCase)]
    [Jazor(Op.Import, "generic<1> instance System.Threading.Tasks.Task<TNewResult> System.Threading.Tasks.Task<TResult>::ContinueWith(System.Func<System.Threading.Tasks.Task<TResult>, TNewResult>, System.Threading.CancellationToken)",
        Context = ImportContext.TaskContinuation, DifferentialCase = OverloadCase)]
    public static object ContinueResultWithToken(object task, IInvocationCallback? callback, object? token, BoundaryProjection? projection = null) =>
        Schedule(task, callback, null, token, TaskContinuationOptions.None, DefaultScheduler(),
            true, projection);

    [Jazor(Op.Import, "generic<1> instance System.Threading.Tasks.Task<TNewResult> System.Threading.Tasks.Task::ContinueWith(System.Func<System.Threading.Tasks.Task, TNewResult>, System.Threading.Tasks.TaskScheduler)",
        Context = ImportContext.TaskContinuation, DifferentialCase = OverloadCase)]
    [Jazor(Op.Import, "generic<1> instance System.Threading.Tasks.Task<TNewResult> System.Threading.Tasks.Task<TResult>::ContinueWith(System.Func<System.Threading.Tasks.Task<TResult>, TNewResult>, System.Threading.Tasks.TaskScheduler)",
        Context = ImportContext.TaskContinuation, DifferentialCase = OverloadCase)]
    public static object ContinueResultOnScheduler(object task, IInvocationCallback? callback, object? scheduler, BoundaryProjection? projection = null) =>
        Schedule(task, callback, null, null, TaskContinuationOptions.None, scheduler,
            true, projection);

    [Jazor(Op.Import, "generic<1> instance System.Threading.Tasks.Task<TNewResult> System.Threading.Tasks.Task::ContinueWith(System.Func<System.Threading.Tasks.Task, TNewResult>, System.Threading.Tasks.TaskContinuationOptions)",
        Context = ImportContext.TaskContinuation, DifferentialCase = OverloadCase)]
    [Jazor(Op.Import, "generic<1> instance System.Threading.Tasks.Task<TNewResult> System.Threading.Tasks.Task<TResult>::ContinueWith(System.Func<System.Threading.Tasks.Task<TResult>, TNewResult>, System.Threading.Tasks.TaskContinuationOptions)",
        Context = ImportContext.TaskContinuation, DifferentialCase = ContinuationCase)]
    public static object ContinueResultWithOptions(object task, IInvocationCallback? callback, TaskContinuationOptions options, BoundaryProjection? projection = null) =>
        Schedule(task, callback, null, null, options, DefaultScheduler(),
            true, projection);

    [Jazor(Op.Import, "generic<1> instance System.Threading.Tasks.Task<TNewResult> System.Threading.Tasks.Task::ContinueWith(System.Func<System.Threading.Tasks.Task, TNewResult>, System.Threading.CancellationToken, System.Threading.Tasks.TaskContinuationOptions, System.Threading.Tasks.TaskScheduler)",
        Context = ImportContext.TaskContinuation, DifferentialCase = OverloadCase)]
    [Jazor(Op.Import, "generic<1> instance System.Threading.Tasks.Task<TNewResult> System.Threading.Tasks.Task<TResult>::ContinueWith(System.Func<System.Threading.Tasks.Task<TResult>, TNewResult>, System.Threading.CancellationToken, System.Threading.Tasks.TaskContinuationOptions, System.Threading.Tasks.TaskScheduler)",
        Context = ImportContext.TaskContinuation, DifferentialCase = OverloadCase)]
    public static object ContinueResultScheduled(object task, IInvocationCallback? callback, object? token, TaskContinuationOptions options, object? scheduler, BoundaryProjection? projection = null) =>
        Schedule(task, callback, null, token, options, scheduler,
            true, projection);

    [Jazor(Op.Import, "generic<1> instance System.Threading.Tasks.Task<TNewResult> System.Threading.Tasks.Task::ContinueWith(System.Func<System.Threading.Tasks.Task, object, TNewResult>, object)",
        Context = ImportContext.TaskContinuation, DifferentialCase = OverloadCase)]
    [Jazor(Op.Import, "generic<1> instance System.Threading.Tasks.Task<TNewResult> System.Threading.Tasks.Task<TResult>::ContinueWith(System.Func<System.Threading.Tasks.Task<TResult>, object, TNewResult>, object)",
        Context = ImportContext.TaskContinuation, DifferentialCase = OverloadCase)]
    public static object ContinueResultState(object task, IInvocationCallback? callback, object? state, BoundaryProjection? projection = null) =>
        Schedule(task, callback, state, null, TaskContinuationOptions.None, DefaultScheduler(),
            true, projection);

    [Jazor(Op.Import, "generic<1> instance System.Threading.Tasks.Task<TNewResult> System.Threading.Tasks.Task::ContinueWith(System.Func<System.Threading.Tasks.Task, object, TNewResult>, object, System.Threading.CancellationToken)",
        Context = ImportContext.TaskContinuation, DifferentialCase = OverloadCase)]
    [Jazor(Op.Import, "generic<1> instance System.Threading.Tasks.Task<TNewResult> System.Threading.Tasks.Task<TResult>::ContinueWith(System.Func<System.Threading.Tasks.Task<TResult>, object, TNewResult>, object, System.Threading.CancellationToken)",
        Context = ImportContext.TaskContinuation, DifferentialCase = OverloadCase)]
    public static object ContinueResultStateWithToken(object task, IInvocationCallback? callback, object? state, object? token, BoundaryProjection? projection = null) =>
        Schedule(task, callback, state, token, TaskContinuationOptions.None, DefaultScheduler(),
            true, projection);

    [Jazor(Op.Import, "generic<1> instance System.Threading.Tasks.Task<TNewResult> System.Threading.Tasks.Task::ContinueWith(System.Func<System.Threading.Tasks.Task, object, TNewResult>, object, System.Threading.Tasks.TaskScheduler)",
        Context = ImportContext.TaskContinuation, DifferentialCase = OverloadCase)]
    [Jazor(Op.Import, "generic<1> instance System.Threading.Tasks.Task<TNewResult> System.Threading.Tasks.Task<TResult>::ContinueWith(System.Func<System.Threading.Tasks.Task<TResult>, object, TNewResult>, object, System.Threading.Tasks.TaskScheduler)",
        Context = ImportContext.TaskContinuation, DifferentialCase = OverloadCase)]
    public static object ContinueResultStateOnScheduler(object task, IInvocationCallback? callback, object? state, object? scheduler, BoundaryProjection? projection = null) =>
        Schedule(task, callback, state, null, TaskContinuationOptions.None, scheduler,
            true, projection);

    [Jazor(Op.Import, "generic<1> instance System.Threading.Tasks.Task<TNewResult> System.Threading.Tasks.Task::ContinueWith(System.Func<System.Threading.Tasks.Task, object, TNewResult>, object, System.Threading.Tasks.TaskContinuationOptions)",
        Context = ImportContext.TaskContinuation, DifferentialCase = OverloadCase)]
    [Jazor(Op.Import, "generic<1> instance System.Threading.Tasks.Task<TNewResult> System.Threading.Tasks.Task<TResult>::ContinueWith(System.Func<System.Threading.Tasks.Task<TResult>, object, TNewResult>, object, System.Threading.Tasks.TaskContinuationOptions)",
        Context = ImportContext.TaskContinuation, DifferentialCase = OverloadCase)]
    public static object ContinueResultStateWithOptions(object task, IInvocationCallback? callback, object? state, TaskContinuationOptions options, BoundaryProjection? projection = null) =>
        Schedule(task, callback, state, null, options, DefaultScheduler(),
            true, projection);

    [Jazor(Op.Import, "generic<1> instance System.Threading.Tasks.Task<TNewResult> System.Threading.Tasks.Task::ContinueWith(System.Func<System.Threading.Tasks.Task, object, TNewResult>, object, System.Threading.CancellationToken, System.Threading.Tasks.TaskContinuationOptions, System.Threading.Tasks.TaskScheduler)",
        Context = ImportContext.TaskContinuation, DifferentialCase = OverloadCase)]
    [Jazor(Op.Import, "generic<1> instance System.Threading.Tasks.Task<TNewResult> System.Threading.Tasks.Task<TResult>::ContinueWith(System.Func<System.Threading.Tasks.Task<TResult>, object, TNewResult>, object, System.Threading.CancellationToken, System.Threading.Tasks.TaskContinuationOptions, System.Threading.Tasks.TaskScheduler)",
        Context = ImportContext.TaskContinuation, DifferentialCase = OverloadCase)]
    public static object ContinueResultStateScheduled(object task, IInvocationCallback? callback, object? state, object? token, TaskContinuationOptions options, object? scheduler, BoundaryProjection? projection = null) =>
        Schedule(task, callback, state, token, options, scheduler,
            true, projection);
}
