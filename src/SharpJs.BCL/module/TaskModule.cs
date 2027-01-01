using System.Threading.Tasks.Sources;
using SharpJs.BCL.Contracts;
using SharpJs.Web;

namespace SharpJs.BCL;

/// <summary>任务结果和 Promise 的通知值可以不同。同步状态和继续执行共用一份私有记录。</summary>
internal sealed class TaskCompletion(object? resolve, object? reject) : IShapeObject
{
    public ValueTaskSourceStatus Status { get; set; }
    public object? Result { get; set; }
    public object? Error { get; set; }
    public object? Resolve { get; } = resolve;
    public object? Reject { get; } = reject;
    public object? Errors { get; set; }
    public object? Observers { get; set; }
    public object? AsyncState { get; set; }
    public bool RunAsynchronously { get; set; }
}

/// <summary>用 Promise 传递任务完成通知，支持同步完成及延迟继续执行。</summary>
[Jazor(Op.Allowed, "System.Threading.Tasks.Task")]
[Jazor(Op.Allowed, "System.Threading.Tasks.Task<T>")]
[Jazor(Op.Allowed, "System.Runtime.CompilerServices.AsyncTaskMethodBuilder")]
[Jazor(Op.Allowed, "System.Runtime.CompilerServices.AsyncTaskMethodBuilder<T>")]
[Jazor(Op.Allowed, "System.Runtime.CompilerServices.AsyncValueTaskMethodBuilder")]
[Jazor(Op.Allowed, "System.Runtime.CompilerServices.AsyncValueTaskMethodBuilder<T>")]
[Jazor(Op.Allowed, "System.Runtime.CompilerServices.TaskAwaiter")]
[Jazor(Op.Allowed, "System.Runtime.CompilerServices.TaskAwaiter<T>")]
[Jazor(Op.Allowed, "System.Runtime.CompilerServices.ValueTaskAwaiter")]
[Jazor(Op.Allowed, "System.Runtime.CompilerServices.ValueTaskAwaiter<T>")]
[Jazor(Op.Allowed, "System.Runtime.CompilerServices.ConfiguredTaskAwaitable")]
[Jazor(Op.Allowed, "System.Runtime.CompilerServices.ConfiguredTaskAwaitable<T>")]
[Jazor(Op.Allowed, "System.Runtime.CompilerServices.ConfiguredTaskAwaitable/ConfiguredTaskAwaiter")]
[Jazor(Op.Allowed, "System.Runtime.CompilerServices.ConfiguredTaskAwaitable`1/ConfiguredTaskAwaiter")]
[Jazor(Op.Allowed, "System.Runtime.CompilerServices.ConfiguredValueTaskAwaitable")]
[Jazor(Op.Allowed, "System.Runtime.CompilerServices.ConfiguredValueTaskAwaitable<T>")]
[Jazor(Op.Allowed, "System.Runtime.CompilerServices.ConfiguredValueTaskAwaitable/ConfiguredValueTaskAwaiter")]
[Jazor(Op.Allowed, "System.Runtime.CompilerServices.ConfiguredValueTaskAwaitable`1/ConfiguredValueTaskAwaiter")]
[Jazor(Op.Allowed, "System.Runtime.CompilerServices.YieldAwaitable")]
[Jazor(Op.Allowed, "System.Runtime.CompilerServices.YieldAwaitable/YieldAwaiter")]
[Jazor(Op.Allowed, "System.Runtime.CompilerServices.IAsyncStateMachine")]
[SharpJs.Web.Chunk("bcl/TaskModule.js")]
internal static partial class TaskModule
{
    internal static unsafe object CreateTask()
    {
        // The Promise constructor calls its executor synchronously in ES2022.
        var callbacks = JsRuntime.NewObject();
        var executor = JsRuntime.Function(&SavePromiseCallbacks);
        var task = JsRuntime.PromiseNew(JsRuntime.BindReceiver(executor, callbacks));
        var layout = MetadataModule.Define(task);
        layout.TypeName = "System.Threading.Tasks.Task";
        layout.Task = new TaskCompletion(JsRuntime.Get(callbacks, "resolve"), JsRuntime.Get(callbacks, "reject"));
        return task;
    }

    private static TaskCompletion Completion(object? task) =>
        MetadataModule.Read(RuntimeModule.EnsureNotNull(task)).Task ?? throw new InvalidOperationException();

    // 宿主 Promise 只能通过 then 获知完成。查询状态不能读取业务对象的同名属性。
    private static ValueTaskSourceStatus Status(object? task)
    {
        var layout = MetadataModule.Read(RuntimeModule.EnsureNotNull(task));
        if (layout.Task is { } completion) return completion.Status;
        // 用户源可以复用令牌。每次查询调用原接口一次，不能缓存上次的状态。
        return layout.TaskSource is { } source ? SourceStatus(source) : ValueTaskSourceStatus.Pending;
    }

    private static void SavePromiseCallbacks(object? callbacks, object? resolve, object? reject)
    {
        JsRuntime.Set(callbacks, "resolve", resolve);
        JsRuntime.Set(callbacks, "reject", reject);
    }

    /// <summary>给外部 Promise 关联完成记录，同时保留传入对象的引用身份。
    /// 后续 await、状态查询及 ContinueWith 必须看到同一次通知。</summary>
    private static object TrackTask(object task)
    {
        var layout = MetadataModule.Define(task);
        if (layout.Task != null) return task;
        var wrapper = CreateTask();
        layout.Task = Completion(wrapper);
        ForwardPromise(JsRuntime.PromiseResolve(task), wrapper);
        return wrapper;
    }

    private static unsafe void ForwardPromise(object? promise, object? task)
    {
        var resolve = JsRuntime.Function(&ResolveTask);
        var reject = JsRuntime.Function(&RejectTask);
        JsRuntime.PromiseThen(promise, JsRuntime.BindReceiver(resolve, task), JsRuntime.BindReceiver(reject, task));
    }

    internal static object? ResolveTask(object? task, object? value) => CompleteTask(task, value, null);

    // 读完成记录方能区分取消和异常，并保留嵌套 Task 的 CLR 返回值及 WhenAll 的完整异常集。
    private static void ForwardCompletion(object? input, object output, BoundaryProjection? projection)
    {
        var completion = Completion(input);
        if (completion.Status == ValueTaskSourceStatus.Succeeded)
            CompleteTask(output, completion.Result, projection);
        else
            FailTask(output, completion.Error, completion.Status == ValueTaskSourceStatus.Canceled, completion.Errors);
    }

    /// <summary>保留 CLR 结果的身份，在同一 Promise 的完成点投影 JS 结果。</summary>
    /// <remarks>直接 resolve 另一个 Task 会采纳它的完成状态。嵌套任务只通知外层的继续执行，
    /// 等待器通过私有状态取得真正的内层任务。失败、取消和未完成都不应阻塞外层。</remarks>
    private static object? CompleteTask(object? task, object? value, object? projection)
    {
        var completion = Completion(task);
        if (completion.Status != ValueTaskSourceStatus.Pending) return JsRuntime.Undefined();
        completion.Status = ValueTaskSourceStatus.Succeeded;
        completion.Result = value;
        var result = JsRuntime.IsNullish(projection) ? value : JsRuntime.Invoke1(projection, value);
        JsRuntime.Invoke1(completion.Resolve, MetadataModule.Read(result).Task != null ? JsRuntime.Undefined() : result);
        NotifyObservers(task, completion);
        return JsRuntime.Undefined();
    }

    // JS 的拒绝原因可以为 null 或 undefined。CIL 不能 throw null，因此仅在进入托管
    // 异常路径时创建可抛出的载体。再次越过任务边界时按身份取回原值，不读取宿主属性。
    private static WeakMap<object, object?>? _emptyReasons;

    private static System.Exception Rejection(object? reason)
    {
        if (JsRuntime.IsNotNullish(reason)) return JsRuntime.AsException(reason);
        var wrapper = new System.Exception("Promise rejected without an exception.");
        JsRuntime.SetIdentity(_emptyReasons ??= new WeakMap<object, object?>(), wrapper, reason);
        return wrapper;
    }

    internal static object? RejectTask(object? task, object? error)
        => FailTask(task, error, false);

    // Promise 只有一种拒绝状态。CLR 的取消由完成路径决定，FromException 即使
    // 收到 OperationCanceledException 也必须保持 Faulted，不能只按异常类型推断。
    private static unsafe object? FailTask(object? task, object? error, bool canceled, object? errors = null)
    {
        var completion = Completion(task);
        if (completion.Status != ValueTaskSourceStatus.Pending) return JsRuntime.Undefined();
        completion.Status = canceled ? ValueTaskSourceStatus.Canceled : ValueTaskSourceStatus.Faulted;
        if (_emptyReasons != null && JsRuntime.HasKey(_emptyReasons, error))
            error = JsRuntime.GetIdentity(_emptyReasons, error);
        completion.Error = error;
        completion.Errors = errors;
        // 已完成任务可能只被读取状态，或在稍后的 WhenAny 中落选。防止宿主
        // 将它当作未处理的 Promise 拒绝，原任务仍保存同一异常供 await 重抛。
        JsRuntime.ObserveRejection(task, JsRuntime.Function(&ObservedRejection));
        JsRuntime.Invoke1(completion.Reject, error);
        NotifyObservers(task, completion);
        return JsRuntime.Undefined();
    }

    // Promise.then 总要推迟到微任务。仅当调用方必须在 SetResult 返回前观察到终态时，
    // 才登记同步通知。先摘下整张表再回调，防止重入时二次执行或保活已完成的组合任务。
    private static void ObserveCompletion(object? task, object callback)
    {
        var completion = Completion(task);
        if (completion.Status == ValueTaskSourceStatus.Pending)
            JsRuntime.Push(completion.Observers ??= JsRuntime.NewArray(), callback);
        else
            JsRuntime.Invoke1(callback, task);
    }

    private static void NotifyObservers(object? task, TaskCompletion completion)
    {
        var observers = completion.Observers;
        if (observers is null) return;
        completion.Observers = null;
        for (int i = 0; i < JsRuntime.Length(observers); i++)
            JsRuntime.Invoke1(JsRuntime.GetIndex(observers, i), task);
    }

    [Jazor(Op.Import, "instance System.Threading.Tasks.TaskStatus System.Threading.Tasks.Task::get_Status()", DifferentialCase = FailureCase)]
    public static TaskStatus GetTaskStatus(object? task) => Status(task) switch
    {
        ValueTaskSourceStatus.Succeeded => TaskStatus.RanToCompletion,
        ValueTaskSourceStatus.Canceled => TaskStatus.Canceled,
        ValueTaskSourceStatus.Faulted => TaskStatus.Faulted,
        _ => TaskStatus.WaitingForActivation
    };

    [Jazor(Op.Import, "instance System.AggregateException System.Threading.Tasks.Task::get_Exception()", DifferentialCase = FailureCase)]
    public static object? GetTaskException(object? task) => TaskIsFaulted(task) ? Aggregate(Completion(task)) : null;

    private static System.Exception Aggregate(TaskCompletion completion)
    {
        if (completion.Errors is { } errors) return ExceptionModule.Aggregate(errors);
        var single = JsRuntime.NewArray();
        JsRuntime.Push(single, Rejection(completion.Error));
        return ExceptionModule.Aggregate(single);
    }

    [Jazor(Op.Import, RuntimeOp.TaskIsCompleted, "instance bool System.Threading.Tasks.Task::get_IsCompleted()", DifferentialCase = "AsyncExt.TaskStates")]
    public static bool TaskIsCompleted(object? task) => Status(task) != ValueTaskSourceStatus.Pending;

    [Jazor(Op.Import, RuntimeOp.TaskIsCanceled, "instance bool System.Threading.Tasks.Task::get_IsCanceled()", DifferentialCase = "AsyncExt.TaskStates")]
    public static bool TaskIsCanceled(object? task) => Status(task) == ValueTaskSourceStatus.Canceled;

    [Jazor(Op.Import, RuntimeOp.TaskIsFaulted, "instance bool System.Threading.Tasks.Task::get_IsFaulted()", DifferentialCase = "AsyncExt.TaskStates")]
    public static bool TaskIsFaulted(object? task) => Status(task) == ValueTaskSourceStatus.Faulted;

    [Jazor(Op.Import, RuntimeOp.TaskIsCompletedSuccessfully, "instance bool System.Threading.Tasks.Task::get_IsCompletedSuccessfully()", DifferentialCase = "AsyncExt.TaskStates")]
    public static bool TaskSucceeded(object? task) => Status(task) == ValueTaskSourceStatus.Succeeded;

    [Jazor(Op.Import, "instance bool System.Threading.Tasks.ValueTask::get_IsCompleted()", DifferentialCase = "language:async-iterators/ValueTaskStates.cs")]
    [Jazor(Op.Import, "instance bool System.Threading.Tasks.ValueTask<TResult>::get_IsCompleted()", DifferentialCase = "language:async-iterators/ValueTaskStates.cs")]
    public static bool ValueTaskIsCompleted(object? task) => TaskIsCompleted(RuntimeModule.Deref(task));

    [Jazor(Op.Import, "instance bool System.Threading.Tasks.ValueTask::get_IsCanceled()", DifferentialCase = "language:async-iterators/ValueTaskStates.cs")]
    [Jazor(Op.Import, "instance bool System.Threading.Tasks.ValueTask<TResult>::get_IsCanceled()", DifferentialCase = "language:async-iterators/ValueTaskStates.cs")]
    public static bool ValueTaskIsCanceled(object? task) => TaskIsCanceled(RuntimeModule.Deref(task));

    [Jazor(Op.Import, "instance bool System.Threading.Tasks.ValueTask::get_IsFaulted()", DifferentialCase = "language:async-iterators/ValueTaskStates.cs")]
    [Jazor(Op.Import, "instance bool System.Threading.Tasks.ValueTask<TResult>::get_IsFaulted()", DifferentialCase = "language:async-iterators/ValueTaskStates.cs")]
    public static bool ValueTaskIsFaulted(object? task) => TaskIsFaulted(RuntimeModule.Deref(task));

    [Jazor(Op.Import, "instance bool System.Threading.Tasks.ValueTask::get_IsCompletedSuccessfully()", DifferentialCase = "language:async-iterators/ValueTaskStates.cs")]
    [Jazor(Op.Import, "instance bool System.Threading.Tasks.ValueTask<TResult>::get_IsCompletedSuccessfully()", DifferentialCase = "language:async-iterators/ValueTaskStates.cs")]
    public static bool ValueTaskSucceeded(object? task) => TaskSucceeded(RuntimeModule.Deref(task));

    /// <summary>只有可证明已完成的调用才进入这里。未完成时绝不阻塞事件循环。
    /// Task.Result 在失败和取消时抛出聚合异常，await 和 ValueTask.Result 则重抛原异常。</summary>
    [Jazor(Op.Import, RuntimeOp.TaskResult, "instance TResult System.Threading.Tasks.Task<TResult>::get_Result()",
        DifferentialCase = "language:audit/async/CompletedResult.cs")]
    public static object? TaskResult(object? task)
    {
        var completion = MetadataModule.Read(RuntimeModule.EnsureNotNull(task)).Task;
        if (completion is { Status: ValueTaskSourceStatus.Faulted or ValueTaskSourceStatus.Canceled })
            throw Aggregate(completion);
        return CompletedResult(task);
    }

    /// <summary>ValueTask.Result 和 await 共用取结果逻辑，调用点负责值类型副本。</summary>
    [Jazor(Op.Import, "instance TResult System.Threading.Tasks.ValueTask<TResult>::get_Result()", DifferentialCase = "language:async-iterators/ValueTaskStates.cs")]
    public static object? ValueTaskResult(object? task) => CompletedResult(RuntimeModule.Deref(task));

    /// <summary>普通任务保留原身份。任务源在这里转换为可重复读取的完成记录。</summary>
    [Jazor(Op.Import, RuntimeOp.ValueTaskPromise)]
    [Jazor(Op.Import, "instance System.Threading.Tasks.Task System.Threading.Tasks.ValueTask::AsTask()", DifferentialCase = "language:async-iterators/ValueTaskStates.cs")]
    [Jazor(Op.Import, "instance System.Threading.Tasks.Task<TResult> System.Threading.Tasks.ValueTask<TResult>::AsTask()", DifferentialCase = "language:async-iterators/ValueTaskStates.cs")]
    [Jazor(Op.Import, "instance System.Threading.Tasks.ValueTask System.Threading.Tasks.ValueTask::Preserve()", DifferentialCase = "language:async-iterators/ValueTaskStates.cs")]
    [Jazor(Op.Import, "instance System.Threading.Tasks.ValueTask<TResult> System.Threading.Tasks.ValueTask<TResult>::Preserve()", DifferentialCase = "language:async-iterators/ValueTaskStates.cs")]
    public static object? PreserveTask(object? task)
    {
        var value = RuntimeModule.Deref(task);
        return MetadataModule.Read(value).TaskSource is { } source ? PreserveSource(source) : value;
    }

    [Jazor(Op.Import, RuntimeOp.TaskCompleted, "System.Threading.Tasks.Task System.Threading.Tasks.Task::get_CompletedTask()", DifferentialCase = "AsyncCases.VoidCompleted")]
    [Jazor(Op.Import, RuntimeOp.TaskCompleted, "System.Threading.Tasks.ValueTask System.Threading.Tasks.ValueTask::get_CompletedTask()", DifferentialCase = "AsyncCases.ValueTaskCompleted")]
    [Jazor(Op.Import, RuntimeOp.TaskCompleted, "System.Threading.Tasks.ValueTask", DefaultValueFor = "System.Threading.Tasks.ValueTask")]
    public static object? CreateCompletedTask()
    {
        var task = CreateTask();
        ResolveTask(task, JsRuntime.Undefined());
        return task;
    }

    [Jazor(Op.Import, RuntimeOp.TaskFromResult, "generic<1> System.Threading.Tasks.Task<TResult> System.Threading.Tasks.Task::FromResult(TResult)", DifferentialCase = "AsyncCases.SyncCompleted")]
    [Jazor(Op.Import, RuntimeOp.TaskFromResult, "generic<1> System.Threading.Tasks.ValueTask<TResult> System.Threading.Tasks.ValueTask::FromResult(TResult)", DifferentialCase = "AsyncExt.ConfigureValueTask")]
    [Jazor(Op.Import, RuntimeOp.TaskFromResult, "instance void System.Threading.Tasks.ValueTask<TResult>::.ctor(TResult)", DefaultValueFor = "System.Threading.Tasks.ValueTask`1",
        DifferentialCase = "AsyncExt.ValueTaskSync")]
    public static object? TaskFromResult(object? value, BoundaryProjection? projection = null)
    {
        var task = CreateTask();
        CompleteTask(task, value, projection);
        return task;
    }

    // -1 是无限等待。即使令牌已取消或源已释放，非法延时也要在观察这些状态前抛出。
    internal static void ValidateDelay(int milliseconds)
    {
        if (milliseconds < -1) throw new ArgumentOutOfRangeException("millisecondsDelay");
    }

    [Jazor(Op.Import, RuntimeOp.TaskDelay, "System.Threading.Tasks.Task System.Threading.Tasks.Task::Delay(int32)", DifferentialCase = "AsyncCases.DelayAndResume")]
    public static object? DelayTask(int milliseconds)
    {
        ValidateDelay(milliseconds);
        return StartDelay(milliseconds);
    }

    private static unsafe object? StartDelay(int milliseconds)
    {
        if (milliseconds == 0) return CreateCompletedTask();
        var task = CreateTask();
        if (milliseconds == -1) return task;
        var resolve = JsRuntime.Function(&ResolveTask);
        JsRuntime.SetTimeout(JsRuntime.BindReceiver(resolve, task), milliseconds);
        return task;
    }

    private static object? _yield;

    [Jazor(Op.Import, RuntimeOp.TaskYield, "System.Runtime.CompilerServices.YieldAwaitable System.Threading.Tasks.Task::Yield()", DifferentialCase = "AsyncCases.YieldAndResume")]
    public static object? Yield()
    {
        return _yield ??= JsRuntime.NewObject();
    }

    [Jazor(Op.Import, "System.Runtime.CompilerServices.AsyncTaskMethodBuilder System.Runtime.CompilerServices.AsyncTaskMethodBuilder::Create()", DifferentialCase = "AsyncCases.VoidCompleted")]
    [Jazor(Op.Import, "System.Runtime.CompilerServices.AsyncTaskMethodBuilder<TResult> System.Runtime.CompilerServices.AsyncTaskMethodBuilder<TResult>::Create()", DifferentialCase = "AsyncCases.YieldAndResume")]
    [Jazor(Op.Import, "System.Runtime.CompilerServices.AsyncValueTaskMethodBuilder System.Runtime.CompilerServices.AsyncValueTaskMethodBuilder::Create()", DifferentialCase = "AsyncExt.ValueTaskVoid")]
    [Jazor(Op.Import, "System.Runtime.CompilerServices.AsyncValueTaskMethodBuilder<TResult> System.Runtime.CompilerServices.AsyncValueTaskMethodBuilder<TResult>::Create()", DifferentialCase = "AsyncExt.ValueTaskYield")]
    public static object? CreateAsyncBuilder()
    {
        var builder = JsRuntime.NewObject();
        JsRuntime.Set(builder, "$task", CreateTask());
        return builder;
    }

    /// <summary>在原状态机上同步执行编译器提供的接口回调，使首次挂起前的写入对调用方可见。</summary>
    [Jazor(Op.Compile, RuntimeOp.AsyncBuilderStart, "generic<1> instance void System.Runtime.CompilerServices.AsyncVoidMethodBuilder::Start(TStateMachine&)", DifferentialCase = VoidCase)]
    [Jazor(Op.Compile, RuntimeOp.AsyncBuilderStart, "generic<1> instance void System.Runtime.CompilerServices.AsyncTaskMethodBuilder::Start(TStateMachine&)", DifferentialCase = "AsyncCases.VoidCompleted")]
    [Jazor(Op.Compile, RuntimeOp.AsyncBuilderStart, "generic<1> instance void System.Runtime.CompilerServices.AsyncTaskMethodBuilder<TResult>::Start(TStateMachine&)", DifferentialCase = "AsyncCases.YieldAndResume")]
    [Jazor(Op.Compile, RuntimeOp.AsyncBuilderStart, "generic<1> instance void System.Runtime.CompilerServices.AsyncValueTaskMethodBuilder::Start(TStateMachine&)", DifferentialCase = "AsyncExt.ValueTaskVoid")]
    [Jazor(Op.Compile, RuntimeOp.AsyncBuilderStart, "generic<1> instance void System.Runtime.CompilerServices.AsyncValueTaskMethodBuilder<TResult>::Start(TStateMachine&)", DifferentialCase = "AsyncExt.ValueTaskYield")]
    public static object? StartAsyncBuilder(object? builder, object? stateMachine, Action<object?> moveNext)
    {
        var sm = RuntimeModule.EnsureNotNull(RuntimeModule.Deref(stateMachine));
        JsRuntime.Invoke1(ContextModule.CaptureCallback(moveNext, CallbackDispatch.Start), sm);
        return JsRuntime.Undefined();
    }

    [Jazor(Op.Import, "instance System.Threading.Tasks.Task System.Runtime.CompilerServices.AsyncTaskMethodBuilder::get_Task()", DifferentialCase = "AsyncCases.VoidCompleted")]
    [Jazor(Op.Import, "instance System.Threading.Tasks.Task<TResult> System.Runtime.CompilerServices.AsyncTaskMethodBuilder<TResult>::get_Task()", DifferentialCase = "AsyncCases.YieldAndResume")]
    [Jazor(Op.Import, "instance System.Threading.Tasks.ValueTask System.Runtime.CompilerServices.AsyncValueTaskMethodBuilder::get_Task()", DifferentialCase = "AsyncExt.ValueTaskVoid")]
    [Jazor(Op.Import, "instance System.Threading.Tasks.ValueTask<TResult> System.Runtime.CompilerServices.AsyncValueTaskMethodBuilder<TResult>::get_Task()", DifferentialCase = "AsyncExt.ValueTaskYield")]
    public static object? GetAsyncTask(object? builder)
    {
        var b = RuntimeModule.EnsureNotNull(RuntimeModule.Deref(builder));
        return JsRuntime.Get(b, "$task");
    }

    [Jazor(Op.Import, RuntimeOp.AsyncBuilderComplete, "instance void System.Runtime.CompilerServices.AsyncTaskMethodBuilder::SetResult()", DifferentialCase = "AsyncCases.VoidCompleted")]
    [Jazor(Op.Import, RuntimeOp.AsyncBuilderComplete, "instance void System.Runtime.CompilerServices.AsyncValueTaskMethodBuilder::SetResult()", DifferentialCase = "AsyncExt.ValueTaskVoid")]
    public static void CompleteAsyncBuilder(object? builder) => SetAsyncResult(builder, JsRuntime.Undefined());

    [Jazor(Op.Import, RuntimeOp.AsyncBuilderSetResult, "instance void System.Runtime.CompilerServices.AsyncTaskMethodBuilder<TResult>::SetResult(TResult)", DifferentialCase = "AsyncCases.YieldAndResume")]
    [Jazor(Op.Import, RuntimeOp.AsyncBuilderSetResult, "instance void System.Runtime.CompilerServices.AsyncValueTaskMethodBuilder<TResult>::SetResult(TResult)", DifferentialCase = "AsyncExt.ValueTaskYield")]
    public static void SetAsyncResult(object? builder, object? value, BoundaryProjection? projection = null)
    {
        var b = RuntimeModule.EnsureNotNull(RuntimeModule.Deref(builder));
        CompleteTask(JsRuntime.Get(b, "$task"), value, projection);
    }

    [Jazor(Op.Import, RuntimeOp.AsyncBuilderSetException, "instance void System.Runtime.CompilerServices.AsyncTaskMethodBuilder::SetException(System.Exception)", DifferentialCase = "AsyncCases.TryCatchAcrossAwait")]
    [Jazor(Op.Import, RuntimeOp.AsyncBuilderSetException, "instance void System.Runtime.CompilerServices.AsyncTaskMethodBuilder<TResult>::SetException(System.Exception)", DifferentialCase = "AsyncCases.UnhandledAsyncThrows")]
    [Jazor(Op.Import, RuntimeOp.AsyncBuilderSetException, "instance void System.Runtime.CompilerServices.AsyncValueTaskMethodBuilder::SetException(System.Exception)", DifferentialCase = "AsyncExt.FailVoidValueTask")]
    [Jazor(Op.Import, RuntimeOp.AsyncBuilderSetException, "instance void System.Runtime.CompilerServices.AsyncValueTaskMethodBuilder<TResult>::SetException(System.Exception)", DifferentialCase = "AsyncExt.FailValueTask")]
    public static void SetAsyncException(object? builder, object? error)
    {
        var b = RuntimeModule.EnsureNotNull(RuntimeModule.Deref(builder));
        FailTask(JsRuntime.Get(b, "$task"), error, RuntimeModule.IsInstance(error, "System.OperationCanceledException") is not null);
    }

    [Jazor(Op.Import, "instance void System.Runtime.CompilerServices.AsyncVoidMethodBuilder::SetStateMachine(System.Runtime.CompilerServices.IAsyncStateMachine)", DifferentialCase = VoidCase)]
    [Jazor(Op.Import, "instance void System.Runtime.CompilerServices.AsyncTaskMethodBuilder::SetStateMachine(System.Runtime.CompilerServices.IAsyncStateMachine)", DifferentialCase = "TaskProbes.ManualResume")]
    [Jazor(Op.Import, "instance void System.Runtime.CompilerServices.AsyncTaskMethodBuilder<TResult>::SetStateMachine(System.Runtime.CompilerServices.IAsyncStateMachine)", DifferentialCase = "TaskProbes.ManualResume")]
    [Jazor(Op.Import, "instance void System.Runtime.CompilerServices.AsyncValueTaskMethodBuilder::SetStateMachine(System.Runtime.CompilerServices.IAsyncStateMachine)", DifferentialCase = "TaskProbes.ManualResume")]
    [Jazor(Op.Import, "instance void System.Runtime.CompilerServices.AsyncValueTaskMethodBuilder<TResult>::SetStateMachine(System.Runtime.CompilerServices.IAsyncStateMachine)", DifferentialCase = "TaskProbes.ManualResume")]
    public static void SetAsyncStateMachine(object? builder, object? stateMachine)
    {
        // JS continuations capture the state machine directly and need no boxed copy.
        if (JsRuntime.IsNullish(stateMachine)) throw new ArgumentNullException("stateMachine");
    }

    /// <summary>用注册时的状态机实例和编译器提供的接口回调恢复执行。任务成功和失败都由同一入口处理。</summary>
    [Jazor(Op.Compile, RuntimeOp.AsyncBuilderAwaitSafe, "generic<2> instance void System.Runtime.CompilerServices.AsyncVoidMethodBuilder::AwaitOnCompleted(TAwaiter&, TStateMachine&)", DifferentialCase = VoidCase)]
    [Jazor(Op.Compile, RuntimeOp.AsyncBuilderAwait, "generic<2> instance void System.Runtime.CompilerServices.AsyncVoidMethodBuilder::AwaitUnsafeOnCompleted(TAwaiter&, TStateMachine&)", DifferentialCase = VoidCase)]
    [Jazor(Op.Compile, RuntimeOp.AsyncBuilderAwaitSafe, "generic<2> instance void System.Runtime.CompilerServices.AsyncTaskMethodBuilder::AwaitOnCompleted(TAwaiter&, TStateMachine&)", DifferentialCase = "TaskProbes.ManualResume")]
    [Jazor(Op.Compile, RuntimeOp.AsyncBuilderAwaitSafe, "generic<2> instance void System.Runtime.CompilerServices.AsyncTaskMethodBuilder<TResult>::AwaitOnCompleted(TAwaiter&, TStateMachine&)", DifferentialCase = "TaskProbes.ManualResume")]
    [Jazor(Op.Compile, RuntimeOp.AsyncBuilderAwaitSafe, "generic<2> instance void System.Runtime.CompilerServices.AsyncValueTaskMethodBuilder::AwaitOnCompleted(TAwaiter&, TStateMachine&)", DifferentialCase = "TaskProbes.ManualResume")]
    [Jazor(Op.Compile, RuntimeOp.AsyncBuilderAwaitSafe, "generic<2> instance void System.Runtime.CompilerServices.AsyncValueTaskMethodBuilder<TResult>::AwaitOnCompleted(TAwaiter&, TStateMachine&)", DifferentialCase = "TaskProbes.ManualResume")]
    [Jazor(Op.Compile, RuntimeOp.AsyncBuilderAwait, "generic<2> instance void System.Runtime.CompilerServices.AsyncTaskMethodBuilder::AwaitUnsafeOnCompleted(TAwaiter&, TStateMachine&)", DifferentialCase = "AsyncCases.VoidCompleted")]
    [Jazor(Op.Compile, RuntimeOp.AsyncBuilderAwait, "generic<2> instance void System.Runtime.CompilerServices.AsyncTaskMethodBuilder<TResult>::AwaitUnsafeOnCompleted(TAwaiter&, TStateMachine&)", DifferentialCase = "AsyncCases.YieldAndResume")]
    [Jazor(Op.Compile, RuntimeOp.AsyncBuilderAwait, "generic<2> instance void System.Runtime.CompilerServices.AsyncValueTaskMethodBuilder::AwaitUnsafeOnCompleted(TAwaiter&, TStateMachine&)", DifferentialCase = "AsyncExt.ValueTaskVoid")]
    [Jazor(Op.Compile, RuntimeOp.AsyncBuilderAwait, "generic<2> instance void System.Runtime.CompilerServices.AsyncValueTaskMethodBuilder<TResult>::AwaitUnsafeOnCompleted(TAwaiter&, TStateMachine&)", DifferentialCase = "AsyncExt.ValueTaskYield")]
    public static object? AwaitAsync(object? builder, object? awaiter, object? stateMachine, Action<object?> moveNext,
        string? notify = null)
    {
        var aw = RuntimeModule.EnsureNotNull(RuntimeModule.Deref(awaiter));
        var sm = RuntimeModule.EnsureNotNull(RuntimeModule.Deref(stateMachine));
        // 注册时固定实例，不能等微任务执行时再读可能已改写的 ref。编译器传入的回调只消费第一个参数，
        // 因而 Promise 传入的完成值或异常不会替代状态机，也不会变成 MoveNext 的参数。
        var resume = JsRuntime.BindReceiver(moveNext, sm);
        if (notify == null) RegisterAwaiter(aw, resume);
        else JsRuntime.InvokeMethod1(aw, notify, ContextModule.CaptureCallback(resume, CallbackDispatch.Caller));
        return JsRuntime.Undefined();
    }

    /// <summary>两种 CIL 异步协议只在恢复入口上有差异。等待器决定通知来源和上下文捕获。</summary>
    private static void RegisterAwaiter(object? aw, object resumeCallback)
    {
        var layout = MetadataModule.Read(aw);
        var resume = ContextModule.CaptureCallback(resumeCallback, CallbackDispatch.Awaiter, layout);
        if (JsRuntime.StrictEquals(aw, _yield))
            ScheduleYield(resume);
        else if (layout.TaskSource is { } source)
            RegisterSource(source, resume, null, source.Flags);
        else
            JsRuntime.PromiseThen(JsRuntime.PromiseResolve(AwaiterPromise(aw)), resume, resume);
    }

    // 有同步上下文时 CaptureCallback 返回的是调用 Post 的包装。Yield 在注册期间就应把
    // 续体交给调度器，延后投递会让同步泵观察到空队列。默认调度器仍须异步恢复。
    private static void ScheduleYield(object resume)
    {
        if (MetadataModule.Read(resume).PostsToContext) JsRuntime.Invoke1(resume, null);
        else JsRuntime.QueueMicrotask(resume);
    }

    [Jazor(Op.Import, RuntimeOp.TaskGetAwaiter, "instance System.Runtime.CompilerServices.TaskAwaiter System.Threading.Tasks.Task::GetAwaiter()", DifferentialCase = "AsyncCases.DelayAndResume")]
    [Jazor(Op.Import, RuntimeOp.TaskGetAwaiter, "instance System.Runtime.CompilerServices.ConfiguredTaskAwaitable/ConfiguredTaskAwaiter System.Runtime.CompilerServices.ConfiguredTaskAwaitable::GetAwaiter()", DifferentialCase = "AsyncExt.ConfigureAwaitFalse")]
    [Jazor(Op.Import, RuntimeOp.TaskGetAwaiter, "instance System.Runtime.CompilerServices.TaskAwaiter<TResult> System.Threading.Tasks.Task<TResult>::GetAwaiter()", DifferentialCase = "AsyncCases.SyncCompleted")]
    [Jazor(Op.Import, RuntimeOp.TaskGetAwaiter, "instance System.Runtime.CompilerServices.ConfiguredTaskAwaitable`1/ConfiguredTaskAwaiter<TResult> System.Runtime.CompilerServices.ConfiguredTaskAwaitable<TResult>::GetAwaiter()", DifferentialCase = "AsyncExt.ConfigureAwaitFalse")]
    [Jazor(Op.Import, RuntimeOp.TaskGetAwaiter, "instance System.Runtime.CompilerServices.ValueTaskAwaiter System.Threading.Tasks.ValueTask::GetAwaiter()", DifferentialCase = "AsyncCases.ValueTaskCompleted")]
    [Jazor(Op.Import, RuntimeOp.TaskGetAwaiter, "instance System.Runtime.CompilerServices.ConfiguredValueTaskAwaitable/ConfiguredValueTaskAwaiter System.Runtime.CompilerServices.ConfiguredValueTaskAwaitable::GetAwaiter()", DifferentialCase = "AsyncExt.ConfigureValueTask")]
    [Jazor(Op.Import, RuntimeOp.TaskGetAwaiter, "instance System.Runtime.CompilerServices.ValueTaskAwaiter<TResult> System.Threading.Tasks.ValueTask<TResult>::GetAwaiter()", DifferentialCase = "AsyncExt.ValueTaskSync")]
    [Jazor(Op.Import, RuntimeOp.TaskGetAwaiter, "instance System.Runtime.CompilerServices.ConfiguredValueTaskAwaitable`1/ConfiguredValueTaskAwaiter<TResult> System.Runtime.CompilerServices.ConfiguredValueTaskAwaitable<TResult>::GetAwaiter()", DifferentialCase = "AsyncExt.ConfigureValueTask")]
    [Jazor(Op.Import, RuntimeOp.TaskGetAwaiter, "instance System.Runtime.CompilerServices.YieldAwaitable/YieldAwaiter System.Runtime.CompilerServices.YieldAwaitable::GetAwaiter()", DifferentialCase = "AsyncCases.YieldAndResume")]
    public static object? GetAwaiter(object? task)
    {
        var t = RuntimeModule.EnsureNotNull(RuntimeModule.Deref(task));
        if (JsRuntime.StrictEquals(t, _yield)) return t;
        var layout = MetadataModule.Read(t);
        if (layout.Task != null) return Awaiter(t);
        if (layout.TaskSource != null || layout.SkipContext) return t;

        return Awaiter(TrackTask(t!));
    }

    [Jazor(Op.Import, RuntimeOp.AwaiterIsCompleted, "instance bool System.Runtime.CompilerServices.TaskAwaiter::get_IsCompleted()", DifferentialCase = "AsyncCases.DelayAndResume")]
    [Jazor(Op.Import, RuntimeOp.AwaiterIsCompleted, "instance bool System.Runtime.CompilerServices.ConfiguredTaskAwaitable/ConfiguredTaskAwaiter::get_IsCompleted()", DifferentialCase = "AsyncExt.ConfigureAwaitFalse")]
    [Jazor(Op.Import, RuntimeOp.AwaiterIsCompleted, "instance bool System.Runtime.CompilerServices.TaskAwaiter<TResult>::get_IsCompleted()", DifferentialCase = "AsyncCases.SyncCompleted")]
    [Jazor(Op.Import, RuntimeOp.AwaiterIsCompleted, "instance bool System.Runtime.CompilerServices.ConfiguredTaskAwaitable`1/ConfiguredTaskAwaiter<TResult>::get_IsCompleted()", DifferentialCase = "AsyncExt.ConfigureAwaitFalse")]
    [Jazor(Op.Import, RuntimeOp.AwaiterIsCompleted, "instance bool System.Runtime.CompilerServices.ValueTaskAwaiter::get_IsCompleted()", DifferentialCase = "AsyncCases.ValueTaskCompleted")]
    [Jazor(Op.Import, RuntimeOp.AwaiterIsCompleted, "instance bool System.Runtime.CompilerServices.ConfiguredValueTaskAwaitable/ConfiguredValueTaskAwaiter::get_IsCompleted()", DifferentialCase = "AsyncExt.ConfigureValueTask")]
    [Jazor(Op.Import, RuntimeOp.AwaiterIsCompleted, "instance bool System.Runtime.CompilerServices.ValueTaskAwaiter<TResult>::get_IsCompleted()", DifferentialCase = "AsyncExt.ValueTaskSync")]
    [Jazor(Op.Import, RuntimeOp.AwaiterIsCompleted, "instance bool System.Runtime.CompilerServices.ConfiguredValueTaskAwaitable`1/ConfiguredValueTaskAwaiter<TResult>::get_IsCompleted()", DifferentialCase = "AsyncExt.ConfigureValueTask")]
    [Jazor(Op.Import, RuntimeOp.AwaiterIsCompleted, "instance bool System.Runtime.CompilerServices.YieldAwaitable/YieldAwaiter::get_IsCompleted()", DifferentialCase = "AsyncCases.YieldAndResume")]
    public static bool IsAwaiterCompleted(object? awaiter)
    {
        var a = RuntimeModule.EnsureNotNull(RuntimeModule.Deref(awaiter));
        if (JsRuntime.StrictEquals(a, _yield)) return false;
        if (MetadataModule.Read(a).TaskSource is { } source)
            return SourceStatus(source) != ValueTaskSourceStatus.Pending;
        var task = RuntimeModule.EnsureNotNull(AwaiterPromise(a));
        return TaskIsCompleted(task);
    }

    [Jazor(Op.Import, RuntimeOp.AwaiterGetResult, "instance void System.Runtime.CompilerServices.TaskAwaiter::GetResult()", DifferentialCase = "AsyncCases.DelayAndResume")]
    [Jazor(Op.Import, RuntimeOp.AwaiterGetResult, "instance void System.Runtime.CompilerServices.ConfiguredTaskAwaitable/ConfiguredTaskAwaiter::GetResult()", DifferentialCase = "AsyncExt.ConfigureAwaitFalse")]
    [Jazor(Op.Import, RuntimeOp.AwaiterGetResult, "instance TResult System.Runtime.CompilerServices.TaskAwaiter<TResult>::GetResult()", DifferentialCase = "AsyncCases.SyncCompleted")]
    [Jazor(Op.Import, RuntimeOp.AwaiterGetResult, "instance TResult System.Runtime.CompilerServices.ConfiguredTaskAwaitable`1/ConfiguredTaskAwaiter<TResult>::GetResult()", DifferentialCase = "AsyncExt.ConfigureAwaitFalse")]
    [Jazor(Op.Import, RuntimeOp.AwaiterGetResult, "instance void System.Runtime.CompilerServices.ValueTaskAwaiter::GetResult()", DifferentialCase = "AsyncCases.ValueTaskCompleted")]
    [Jazor(Op.Import, RuntimeOp.AwaiterGetResult, "instance void System.Runtime.CompilerServices.ConfiguredValueTaskAwaitable/ConfiguredValueTaskAwaiter::GetResult()", DifferentialCase = "AsyncExt.ConfigureValueTask")]
    [Jazor(Op.Import, RuntimeOp.AwaiterGetResult, "instance TResult System.Runtime.CompilerServices.ValueTaskAwaiter<TResult>::GetResult()", DifferentialCase = "AsyncExt.ValueTaskSync")]
    [Jazor(Op.Import, RuntimeOp.AwaiterGetResult, "instance TResult System.Runtime.CompilerServices.ConfiguredValueTaskAwaitable`1/ConfiguredValueTaskAwaiter<TResult>::GetResult()", DifferentialCase = "AsyncExt.ConfigureValueTask")]
    [Jazor(Op.Import, RuntimeOp.AwaiterGetResult, "instance void System.Runtime.CompilerServices.YieldAwaitable/YieldAwaiter::GetResult()", DifferentialCase = "AsyncCases.YieldAndResume")]
    // runtime-async 将创建等待器、条件挂起和取值合为一条调用。编译器在原站点展开前两步，
    // 取值仍使用此方法，以便保留原异常、值复制以及嵌套任务身份。
    [Jazor(Op.Compile, RuntimeOp.AwaitTask, "void System.Runtime.CompilerServices.AsyncHelpers::Await(System.Threading.Tasks.Task)", DifferentialCase = "RuntimeAsync.Wait")]
    [Jazor(Op.Compile, RuntimeOp.AwaitTask, "void System.Runtime.CompilerServices.AsyncHelpers::Await(System.Threading.Tasks.ValueTask)", DifferentialCase = "RuntimeAsync.Wait")]
    [Jazor(Op.Compile, RuntimeOp.AwaitTask, "void System.Runtime.CompilerServices.AsyncHelpers::Await(System.Runtime.CompilerServices.ConfiguredTaskAwaitable)", DifferentialCase = "RuntimeAsync.Wait")]
    [Jazor(Op.Compile, RuntimeOp.AwaitTask, "void System.Runtime.CompilerServices.AsyncHelpers::Await(System.Runtime.CompilerServices.ConfiguredValueTaskAwaitable)", DifferentialCase = "RuntimeAsync.Wait")]
    [Jazor(Op.Compile, RuntimeOp.AwaitTask, "generic<1> T System.Runtime.CompilerServices.AsyncHelpers::Await(System.Threading.Tasks.Task<T>)", DifferentialCase = "RuntimeAsync.Results")]
    [Jazor(Op.Compile, RuntimeOp.AwaitTask, "generic<1> T System.Runtime.CompilerServices.AsyncHelpers::Await(System.Threading.Tasks.ValueTask<T>)", DifferentialCase = "RuntimeAsync.Results")]
    [Jazor(Op.Compile, RuntimeOp.AwaitTask, "generic<1> T System.Runtime.CompilerServices.AsyncHelpers::Await(System.Runtime.CompilerServices.ConfiguredTaskAwaitable<T>)", DifferentialCase = "RuntimeAsync.Results")]
    [Jazor(Op.Compile, RuntimeOp.AwaitTask, "generic<1> T System.Runtime.CompilerServices.AsyncHelpers::Await(System.Runtime.CompilerServices.ConfiguredValueTaskAwaitable<T>)", DifferentialCase = "RuntimeAsync.Results")]
    public static object? GetAwaiterResult(object? awaiter)
    {
        var a = RuntimeModule.EnsureNotNull(RuntimeModule.Deref(awaiter));
        if (JsRuntime.StrictEquals(a, _yield)) return JsRuntime.Undefined();
        if (MetadataModule.Read(a).TaskSource is { } source) return SourceResult(source);
        return CompletedResult(AwaiterPromise(a));
    }

    private static object? CompletedResult(object? task)
    {
        var layout = MetadataModule.Read(RuntimeModule.EnsureNotNull(task));
        if (layout.TaskSource is { } source) return SourceResult(source);
        if (layout.Task is { } completion)
        {
            if (completion.Status == ValueTaskSourceStatus.Succeeded) return completion.Result;
            if (completion.Status != ValueTaskSourceStatus.Pending) throw Rejection(completion.Error);
        }
        throw new InvalidOperationException("Task is not yet completed (blocking-over-async is not supported).");
    }

    private static void ObservedRejection(object? error) { }

    [Jazor(Op.Import, RuntimeOp.TaskWhenAll, "System.Threading.Tasks.Task System.Threading.Tasks.Task::WhenAll(System.Threading.Tasks.Task[])", DifferentialCase = "AsyncExt.WhenAllVoidTasks")]
    public static object? WhenAll(IPromise[] tasks) => WhenAllCore(tasks, null, null);

    [Jazor(Op.Import, "generic<1> System.Threading.Tasks.Task<TResult[]> System.Threading.Tasks.Task::WhenAll(System.Threading.Tasks.Task<TResult>[])", Context = ImportContext.Sequence, DifferentialCase = "AsyncExt.WhenAllSum")]
    public static object? WhenAllResults(IPromise[] tasks, string type, object factory, BoundaryProjection? projection = null) =>
        WhenAllCore(tasks, factory, projection);

    [Jazor(Op.Import, RuntimeOp.TaskConfigureAwait, "instance System.Runtime.CompilerServices.ConfiguredTaskAwaitable System.Threading.Tasks.Task::ConfigureAwait(bool)", DifferentialCase = "AsyncExt.ConfigureAwaitFalse")]
    [Jazor(Op.Import, RuntimeOp.TaskConfigureAwait, "instance System.Runtime.CompilerServices.ConfiguredTaskAwaitable<TResult> System.Threading.Tasks.Task<TResult>::ConfigureAwait(bool)", DifferentialCase = "AsyncExt.ConfigureAwaitFalse")]
    public static object? ConfigureAwait(object? task, bool continueOnCapturedContext)
    {
        var value = RuntimeModule.EnsureNotNull(task);
        if (continueOnCapturedContext) return value;
        // 同一个 Task 可由多个等待者同时使用，不允许在原任务上记录某一个等待者的选择。
        var configured = Awaiter(TrackTask(value!));
        MetadataModule.Define(configured).SkipContext = true;
        return configured;
    }

    [Jazor(Op.Import, RuntimeOp.ValueTaskConfigureAwait, "instance System.Runtime.CompilerServices.ConfiguredValueTaskAwaitable System.Threading.Tasks.ValueTask::ConfigureAwait(bool)", DifferentialCase = "AsyncExt.ConfigureValueTask")]
    [Jazor(Op.Import, RuntimeOp.ValueTaskConfigureAwait, "instance System.Runtime.CompilerServices.ConfiguredValueTaskAwaitable<TResult> System.Threading.Tasks.ValueTask<TResult>::ConfigureAwait(bool)", DifferentialCase = "AsyncExt.ConfigureValueTask")]
    public static object? ConfigureValueAwait(object? task, bool continueOnCapturedContext)
    {
        var value = RuntimeModule.EnsureNotNull(RuntimeModule.Deref(task));
        if (continueOnCapturedContext) return value;
        if (MetadataModule.Read(value).TaskSource is not { } source) return ConfigureAwait(value, false);
        return BindSource(source.Instance, source.Token, source.Status, source.Register, source.Result,
            (int)ValueTaskSourceOnCompletedFlags.None, source.Projection);
    }

    [Jazor(Op.Import, RuntimeOp.ValueTaskWrap, "instance void System.Threading.Tasks.ValueTask<TResult>::.ctor(System.Threading.Tasks.Task<TResult>)", DifferentialCase = "AsyncExt.ValueTaskFromTask")]
    [Jazor(Op.Import, RuntimeOp.ValueTaskWrap, "instance void System.Threading.Tasks.ValueTask::.ctor(System.Threading.Tasks.Task)", DifferentialCase = "AsyncExt.ConfigureValueTask")]
    public static object? WrapValueTask(object? value)
    {
        if (JsRuntime.IsNullish(value)) throw new ArgumentNullException("task");
        return value;
    }

    // 仅限 GetAwaiter 已包装的任务。原生 await 只消费完成通知，结果仍由 GetResult 读取。
    [Jazor(Op.Inline, RuntimeOp.AwaiterPromise)]
    [Snippet("__arg1.$task")]
    internal static extern object? AwaiterPromise(object? awaiter);

    private static object? Awaiter(object? task)
    {
        var awaiter = JsRuntime.NewObject();
        JsRuntime.Set(awaiter, "$task", task);
        return awaiter;
    }

    [Jazor(Op.Import, RuntimeOp.TagTask)]
    public static object? TagTask(object? task, string closedType)
    {
        MetadataModule.Define(task).TypeName = closedType;
        return task;
    }
}
