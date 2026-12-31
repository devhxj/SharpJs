using SharpJs.BCL.Contracts;

namespace SharpJs.BCL;

[Jazor(Op.Allowed, "System.Threading.Tasks.TaskCompletionSource")]
[Jazor(Op.Allowed, "System.Threading.Tasks.TaskCompletionSource<T>")]
internal static partial class TaskModule
{
    private const string SourceCase = "language:async-iterators/CompletionSources.cs";
    private const string OptionsCase = "language:audit/async/CompletionOptions.cs";

    /// <summary>源与公开任务具有独立的对象身份。取 Task 始终返回同一对象，结果和拒绝仍由任务记录维护。</summary>
    [Jazor(Op.Import, "instance void System.Threading.Tasks.TaskCompletionSource::.ctor()",
        FactoryType = typeof(TaskCompletionSource), DifferentialCase = SourceCase)]
    public static object CreateCompletionSource(string types) => CreateSource(null, TaskCreationOptions.None, types);

    [Jazor(Op.Import, "instance void System.Threading.Tasks.TaskCompletionSource::.ctor(System.Threading.Tasks.TaskCreationOptions)",
        FactoryType = typeof(TaskCompletionSource), DifferentialCase = OptionsCase)]
    public static object CreateWithOptions(TaskCreationOptions options, string types) => CreateSource(null, options, types);

    [Jazor(Op.Import, "instance void System.Threading.Tasks.TaskCompletionSource::.ctor(object)",
        FactoryType = typeof(TaskCompletionSource), DifferentialCase = OptionsCase)]
    public static object CreateWithState(object? state, string types) => CreateSource(state, TaskCreationOptions.None, types);

    [Jazor(Op.Import, "instance void System.Threading.Tasks.TaskCompletionSource::.ctor(object, System.Threading.Tasks.TaskCreationOptions)",
        FactoryType = typeof(TaskCompletionSource), DifferentialCase = OptionsCase)]
    public static object CreateSource(object? state, TaskCreationOptions options, string types)
    {
        if ((options & ~(TaskCreationOptions.AttachedToParent | TaskCreationOptions.RunContinuationsAsynchronously)) != 0)
            throw new ArgumentOutOfRangeException("creationOptions");
        var source = JsRuntime.NewObject();
        var task = CreateTask();
        MetadataModule.TagResult(source, types).ProducedTask = task;
        var completion = Completion(task);
        completion.AsyncState = state;
        completion.RunAsynchronously = (options & TaskCreationOptions.RunContinuationsAsynchronously) != 0;
        return source;
    }

    [Jazor(Op.Import, "instance void System.Threading.Tasks.TaskCompletionSource<TResult>::.ctor()",
        FactoryType = typeof(TaskCompletionSource<>), DifferentialCase = SourceCase)]
    public static object CreateTypedCompletionSource(string types, string element) => CreateCompletionSource(types);

    [Jazor(Op.Import, "instance void System.Threading.Tasks.TaskCompletionSource<TResult>::.ctor(System.Threading.Tasks.TaskCreationOptions)",
        FactoryType = typeof(TaskCompletionSource<>), DifferentialCase = AwaiterCase)]
    public static object CreateTypedWithOptions(TaskCreationOptions options, string types, string element) => CreateWithOptions(options, types);

    [Jazor(Op.Import, "instance void System.Threading.Tasks.TaskCompletionSource<TResult>::.ctor(object)",
        FactoryType = typeof(TaskCompletionSource<>), DifferentialCase = OptionsCase)]
    public static object CreateTypedWithState(object? state, string types, string element) => CreateWithState(state, types);

    [Jazor(Op.Import, "instance void System.Threading.Tasks.TaskCompletionSource<TResult>::.ctor(object, System.Threading.Tasks.TaskCreationOptions)",
        FactoryType = typeof(TaskCompletionSource<>), DifferentialCase = OptionsCase)]
    public static object CreateTypedSource(object? state, TaskCreationOptions options, string types, string element) =>
        CreateSource(state, options, types);

    [Jazor(Op.Import, "instance System.Threading.Tasks.Task System.Threading.Tasks.TaskCompletionSource::get_Task()", DifferentialCase = SourceCase)]
    [Jazor(Op.Import, "instance System.Threading.Tasks.Task<TResult> System.Threading.Tasks.TaskCompletionSource<TResult>::get_Task()", DifferentialCase = SourceCase)]
    public static object? SourceTask(object? source) => MetadataModule.Read(RuntimeModule.EnsureNotNull(source)).ProducedTask;

    private static void RequireTransition(bool succeeded)
    {
        if (!succeeded) throw new InvalidOperationException("An attempt was made to transition a task to a final state when it had already completed.");
    }

    [Jazor(Op.Import, "instance void System.Threading.Tasks.TaskCompletionSource::SetResult()", DifferentialCase = SourceCase)]
    public static void SetCompleted(object? source) => RequireTransition(TrySetCompleted(source));

    [Jazor(Op.Import, "instance bool System.Threading.Tasks.TaskCompletionSource::TrySetResult()", DifferentialCase = SourceCase)]
    public static bool TrySetCompleted(object? source) => TrySetResult(source, JsRuntime.Undefined());

    [Jazor(Op.Import, "instance void System.Threading.Tasks.TaskCompletionSource<TResult>::SetResult(TResult)", DifferentialCase = SourceCase)]
    public static void SetResult(object? source, object? value, BoundaryProjection? projection = null) =>
        RequireTransition(TrySetResult(source, value, projection));

    // 单个 JS 执行线程中检查和写入状态之间没有挂起点。CompleteTask 在通知任何观察者前
    // 就已提交终态，因此重复完成和回调重入都不能改写先前的结果。
    [Jazor(Op.Import, "instance bool System.Threading.Tasks.TaskCompletionSource<TResult>::TrySetResult(TResult)", DifferentialCase = SourceCase)]
    public static bool TrySetResult(object? source, object? value, BoundaryProjection? projection = null)
    {
        var task = SourceTask(source);
        if (TaskIsCompleted(task)) return false;
        CompleteTask(task, value, projection);
        return true;
    }

    [Jazor(Op.Import, "instance void System.Threading.Tasks.TaskCompletionSource::SetException(System.Exception)", DifferentialCase = SourceCase)]
    [Jazor(Op.Import, "instance void System.Threading.Tasks.TaskCompletionSource<TResult>::SetException(System.Exception)", DifferentialCase = SourceCase)]
    public static void SetException(object? source, object? exception) => RequireTransition(TrySetException(source, exception));

    [Jazor(Op.Import, "instance bool System.Threading.Tasks.TaskCompletionSource::TrySetException(System.Exception)", DifferentialCase = SourceCase)]
    [Jazor(Op.Import, "instance bool System.Threading.Tasks.TaskCompletionSource<TResult>::TrySetException(System.Exception)", DifferentialCase = SourceCase)]
    public static bool TrySetException(object? source, object? exception)
    {
        var task = SourceTask(source);
        if (JsRuntime.IsNullish(exception)) throw new ArgumentNullException("exception");
        if (TaskIsCompleted(task)) return false;
        RejectTask(task, exception);
        return true;
    }

    [Jazor(Op.Import, "instance void System.Threading.Tasks.TaskCompletionSource::SetException(System.Collections.Generic.IEnumerable<System.Exception>)", DifferentialCase = FailureCase)]
    [Jazor(Op.Import, "instance void System.Threading.Tasks.TaskCompletionSource<TResult>::SetException(System.Collections.Generic.IEnumerable<System.Exception>)", DifferentialCase = FailureCase)]
    public static void SetExceptions(object? source, object? exceptions) => RequireTransition(TrySetExceptions(source, exceptions));

    [Jazor(Op.Import, "instance bool System.Threading.Tasks.TaskCompletionSource::TrySetException(System.Collections.Generic.IEnumerable<System.Exception>)", DifferentialCase = FailureCase)]
    [Jazor(Op.Import, "instance bool System.Threading.Tasks.TaskCompletionSource<TResult>::TrySetException(System.Collections.Generic.IEnumerable<System.Exception>)", DifferentialCase = FailureCase)]
    public static bool TrySetExceptions(object? source, object? exceptions)
    {
        var task = SourceTask(source);
        // 枚举及参数校验先于终态检查。迭代器可以重入并完成该源，且只允许被枚举一次。
        if (JsRuntime.IsNullish(exceptions)) throw new ArgumentNullException("exceptions");
        var errors = JsRuntime.NewArray();
        var iterator = CollectionModule.GetIterator(exceptions);
        try
        {
            while (true)
            {
                var step = JsRuntime.Next(iterator);
                if (JsRuntime.GetBoolean(step, "done")) break;
                var error = JsRuntime.Get(step, "value");
                if (JsRuntime.IsNullish(error)) throw new ArgumentException("The exceptions collection included a null value.", "exceptions");
                JsRuntime.Push(errors, error);
            }
        }
        finally { JsRuntime.CloseIterator(iterator); }
        if (JsRuntime.Length(errors) == 0) throw new ArgumentException("The exceptions collection was empty.", "exceptions");
        if (TaskIsCompleted(task)) return false;
        FailTask(task, JsRuntime.GetIndex(errors, 0), false, errors);
        return true;
    }

    [Jazor(Op.Import, "instance void System.Threading.Tasks.TaskCompletionSource::SetCanceled()", DifferentialCase = SourceCase)]
    [Jazor(Op.Import, "instance void System.Threading.Tasks.TaskCompletionSource<TResult>::SetCanceled()", DifferentialCase = SourceCase)]
    public static void SetCanceled(object? source) => RequireTransition(TrySetCanceled(source));

    [Jazor(Op.Import, "instance bool System.Threading.Tasks.TaskCompletionSource::TrySetCanceled()", DifferentialCase = SourceCase)]
    [Jazor(Op.Import, "instance bool System.Threading.Tasks.TaskCompletionSource<TResult>::TrySetCanceled()", DifferentialCase = SourceCase)]
    public static bool TrySetCanceled(object? source) => TryCancelWithToken(source, CancellationTokenModule.GetNone());

    [Jazor(Op.Import, "instance void System.Threading.Tasks.TaskCompletionSource::SetCanceled(System.Threading.CancellationToken)", DifferentialCase = SourceCase)]
    [Jazor(Op.Import, "instance void System.Threading.Tasks.TaskCompletionSource<TResult>::SetCanceled(System.Threading.CancellationToken)", DifferentialCase = SourceCase)]
    public static void CancelWithToken(object? source, object? token) => RequireTransition(TryCancelWithToken(source, token));

    /// <summary>SetCanceled 接受未触发的令牌。保留令牌身份，不套用 FromCanceled 的前置条件。</summary>
    [Jazor(Op.Import, "instance bool System.Threading.Tasks.TaskCompletionSource::TrySetCanceled(System.Threading.CancellationToken)", DifferentialCase = SourceCase)]
    [Jazor(Op.Import, "instance bool System.Threading.Tasks.TaskCompletionSource<TResult>::TrySetCanceled(System.Threading.CancellationToken)", DifferentialCase = SourceCase)]
    public static bool TryCancelWithToken(object? source, object? token)
    {
        var task = SourceTask(source);
        if (TaskIsCompleted(task)) return false;
        FailTask(task, CancellationTokenModule.CreateCancellationError(true, "A task was canceled.", token), true);
        return true;
    }
}
