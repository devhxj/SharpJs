using SharpJs.BCL.Contracts;
using SharpJs.Web;

namespace SharpJs.BCL;

/// <summary>任务结果和 Promise 的通知值可以不同。同步状态和继续执行共用一份私有记录。</summary>
internal sealed class TaskCompletion : IShapeObject
{
    public string Status { get; set; } = null!;
    public object? Result { get; set; }
    public object? Error { get; set; }
    public object? Resolve { get; set; }
    public object? Reject { get; set; }
    public object? Values { get; set; }
    public object? Projection { get; set; }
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
        layout.Task = new TaskCompletion
        {
            Status = "pending",
            Resolve = JsRuntime.Get(callbacks, "resolve"),
            Reject = JsRuntime.Get(callbacks, "reject")
        };
        return task;
    }

    private static TaskCompletion Completion(object? task) =>
        MetadataModule.Read(RuntimeModule.EnsureNotNull(task)).Task ?? throw new InvalidOperationException();

    // 宿主 Promise 只能通过 then 获知完成。查询状态不能读取业务对象的同名属性。
    private static string? Status(object? task) =>
        MetadataModule.Read(RuntimeModule.EnsureNotNull(task)).Task?.Status;

    private static void SavePromiseCallbacks(object? callbacks, object? resolve, object? reject)
    {
        JsRuntime.Set(callbacks, "resolve", resolve);
        JsRuntime.Set(callbacks, "reject", reject);
    }

    private static unsafe void ForwardPromise(object? promise, object? task)
    {
        var resolve = JsRuntime.Function(&ResolveTask);
        var reject = JsRuntime.Function(&RejectTask);
        JsRuntime.PromiseThen(promise, JsRuntime.BindReceiver(resolve, task), JsRuntime.BindReceiver(reject, task));
    }

    internal static object? ResolveTask(object? task, object? value) => CompleteTask(task, value, null);

    /// <summary>保留 CLR 结果的身份，在同一 Promise 的完成点投影 JS 结果。</summary>
    /// <remarks>直接 resolve 另一个 Task 会采纳它的完成状态。嵌套任务只通知外层的继续执行，
    /// 等待器通过私有状态取得真正的内层任务。失败、取消和未完成都不应阻塞外层。</remarks>
    private static object? CompleteTask(object? task, object? value, object? projection)
    {
        var completion = Completion(task);
        if (!JsRuntime.Equal(completion.Status, "pending")) return JsRuntime.Undefined();
        completion.Status = "fulfilled";
        completion.Result = value;
        var result = JsRuntime.IsNullish(projection) ? value : JsRuntime.Invoke1(projection, value);
        JsRuntime.Invoke1(completion.Resolve, MetadataModule.Read(result).Task != null ? JsRuntime.Undefined() : result);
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
    private static unsafe object? FailTask(object? task, object? error, bool canceled)
    {
        var completion = Completion(task);
        if (!JsRuntime.Equal(completion.Status, "pending")) return JsRuntime.Undefined();
        completion.Status = canceled ? "canceled" : "rejected";
        if (_emptyReasons != null && JsRuntime.HasKey(_emptyReasons, error))
            error = JsRuntime.GetIdentity(_emptyReasons, error);
        completion.Error = error;
        // 已完成任务可能只被读取状态，或在稍后的 WhenAny 中落选。防止宿主
        // 将它当作未处理的 Promise 拒绝，原任务仍保存同一异常供 await 重抛。
        JsRuntime.ObserveRejection(task, JsRuntime.Function(&ObservedRejection));
        JsRuntime.Invoke1(completion.Reject, error);
        return JsRuntime.Undefined();
    }

    [Jazor(Op.Import, "instance bool System.Threading.Tasks.Task::get_IsCompleted()", DifferentialCase = "AsyncExt.TaskStates")]
    public static bool TaskIsCompleted(object? task) => Status(task) is { } status && !JsRuntime.Equal(status, "pending");

    [Jazor(Op.Import, "instance bool System.Threading.Tasks.Task::get_IsCanceled()", DifferentialCase = "AsyncExt.TaskStates")]
    public static bool TaskIsCanceled(object? task) => JsRuntime.Equal(Status(task), "canceled");

    [Jazor(Op.Import, "instance bool System.Threading.Tasks.Task::get_IsFaulted()", DifferentialCase = "AsyncExt.TaskStates")]
    public static bool TaskIsFaulted(object? task) => JsRuntime.Equal(Status(task), "rejected");

    [Jazor(Op.Import, "instance bool System.Threading.Tasks.Task::get_IsCompletedSuccessfully()", DifferentialCase = "AsyncExt.TaskStates")]
    public static bool TaskSucceeded(object? task) => JsRuntime.Equal(Status(task), "fulfilled");

    // ValueTask 和 Task 共享完成状态。结构体实例调用传入的可能是托管地址，
    // 只在这里读取一次，不能从 Promise 是否排入微任务队列推断完成状态。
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

    /// <summary>Result 和 await 共用取结果逻辑。失败和取消时重抛原异常，调用点负责值类型副本。</summary>
    [Jazor(Op.Import, "instance TResult System.Threading.Tasks.ValueTask<TResult>::get_Result()", DifferentialCase = "language:async-iterators/ValueTaskStates.cs")]
    public static object? ValueTaskResult(object? task) => CompletedResult(RuntimeModule.Deref(task));

    /// <summary>当前支持的直接结果和 Task 都有可重复读取的完成状态，包装已有任务时必须保留其身份。</summary>
    /// <remarks>如果接入 IValueTaskSource，需在此将一次性消费转换为可复用任务，不能直接返回源。</remarks>
    [Jazor(Op.Import, "instance System.Threading.Tasks.Task System.Threading.Tasks.ValueTask::AsTask()", DifferentialCase = "language:async-iterators/ValueTaskStates.cs")]
    [Jazor(Op.Import, "instance System.Threading.Tasks.Task<TResult> System.Threading.Tasks.ValueTask<TResult>::AsTask()", DifferentialCase = "language:async-iterators/ValueTaskStates.cs")]
    [Jazor(Op.Import, "instance System.Threading.Tasks.ValueTask System.Threading.Tasks.ValueTask::Preserve()", DifferentialCase = "language:async-iterators/ValueTaskStates.cs")]
    [Jazor(Op.Import, "instance System.Threading.Tasks.ValueTask<TResult> System.Threading.Tasks.ValueTask<TResult>::Preserve()", DifferentialCase = "language:async-iterators/ValueTaskStates.cs")]
    public static object? PreserveTask(object? task) => RuntimeModule.Deref(task);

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
    [Jazor(Op.Compile, RuntimeOp.AsyncBuilderStart, "generic<1> instance void System.Runtime.CompilerServices.AsyncTaskMethodBuilder::Start(TStateMachine&)", DifferentialCase = "AsyncCases.VoidCompleted")]
    [Jazor(Op.Compile, RuntimeOp.AsyncBuilderStart, "generic<1> instance void System.Runtime.CompilerServices.AsyncTaskMethodBuilder<TResult>::Start(TStateMachine&)", DifferentialCase = "AsyncCases.YieldAndResume")]
    [Jazor(Op.Compile, RuntimeOp.AsyncBuilderStart, "generic<1> instance void System.Runtime.CompilerServices.AsyncValueTaskMethodBuilder::Start(TStateMachine&)", DifferentialCase = "AsyncExt.ValueTaskVoid")]
    [Jazor(Op.Compile, RuntimeOp.AsyncBuilderStart, "generic<1> instance void System.Runtime.CompilerServices.AsyncValueTaskMethodBuilder<TResult>::Start(TStateMachine&)", DifferentialCase = "AsyncExt.ValueTaskYield")]
    public static object? StartAsyncBuilder(object? builder, object? stateMachine, Action<object?> moveNext)
    {
        var sm = RuntimeModule.EnsureNotNull(RuntimeModule.Deref(stateMachine));
        moveNext(sm);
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
    [Jazor(Op.Compile, RuntimeOp.AsyncBuilderAwait, "generic<2> instance void System.Runtime.CompilerServices.AsyncTaskMethodBuilder::AwaitOnCompleted(TAwaiter&, TStateMachine&)", DifferentialCase = "TaskProbes.ManualResume")]
    [Jazor(Op.Compile, RuntimeOp.AsyncBuilderAwait, "generic<2> instance void System.Runtime.CompilerServices.AsyncTaskMethodBuilder<TResult>::AwaitOnCompleted(TAwaiter&, TStateMachine&)", DifferentialCase = "TaskProbes.ManualResume")]
    [Jazor(Op.Compile, RuntimeOp.AsyncBuilderAwait, "generic<2> instance void System.Runtime.CompilerServices.AsyncValueTaskMethodBuilder::AwaitOnCompleted(TAwaiter&, TStateMachine&)", DifferentialCase = "TaskProbes.ManualResume")]
    [Jazor(Op.Compile, RuntimeOp.AsyncBuilderAwait, "generic<2> instance void System.Runtime.CompilerServices.AsyncValueTaskMethodBuilder<TResult>::AwaitOnCompleted(TAwaiter&, TStateMachine&)", DifferentialCase = "TaskProbes.ManualResume")]
    [Jazor(Op.Compile, RuntimeOp.AsyncBuilderAwait, "generic<2> instance void System.Runtime.CompilerServices.AsyncTaskMethodBuilder::AwaitUnsafeOnCompleted(TAwaiter&, TStateMachine&)", DifferentialCase = "AsyncCases.VoidCompleted")]
    [Jazor(Op.Compile, RuntimeOp.AsyncBuilderAwait, "generic<2> instance void System.Runtime.CompilerServices.AsyncTaskMethodBuilder<TResult>::AwaitUnsafeOnCompleted(TAwaiter&, TStateMachine&)", DifferentialCase = "AsyncCases.YieldAndResume")]
    [Jazor(Op.Compile, RuntimeOp.AsyncBuilderAwait, "generic<2> instance void System.Runtime.CompilerServices.AsyncValueTaskMethodBuilder::AwaitUnsafeOnCompleted(TAwaiter&, TStateMachine&)", DifferentialCase = "AsyncExt.ValueTaskVoid")]
    [Jazor(Op.Compile, RuntimeOp.AsyncBuilderAwait, "generic<2> instance void System.Runtime.CompilerServices.AsyncValueTaskMethodBuilder<TResult>::AwaitUnsafeOnCompleted(TAwaiter&, TStateMachine&)", DifferentialCase = "AsyncExt.ValueTaskYield")]
    public static object? AwaitAsync(object? builder, object? awaiter, object? stateMachine, Action<object?> moveNext)
    {
        var aw = RuntimeModule.EnsureNotNull(RuntimeModule.Deref(awaiter));
        var sm = RuntimeModule.EnsureNotNull(RuntimeModule.Deref(stateMachine));
        // 注册时固定实例，不能等微任务执行时再读可能已改写的 ref。编译器传入的回调只消费第一个参数，
        // 因而 Promise 传入的完成值或异常不会替代状态机，也不会变成 MoveNext 的参数。
        var resume = JsRuntime.BindReceiver(moveNext, sm);
        if (JsRuntime.StrictEquals(aw, _yield))
        {
            JsRuntime.QueueMicrotask(resume);
            return JsRuntime.Undefined();
        }

        JsRuntime.PromiseThen(JsRuntime.PromiseResolve(AwaiterPromise(aw)), resume, resume);
        return JsRuntime.Undefined();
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
        if (MetadataModule.Read(t).Task != null)
            return Awaiter(t);

        var wrapper = CreateTask();
        ForwardPromise(JsRuntime.PromiseResolve(t), wrapper);
        return Awaiter(wrapper);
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
    public static object? GetAwaiterResult(object? awaiter)
    {
        var a = RuntimeModule.EnsureNotNull(RuntimeModule.Deref(awaiter));
        if (JsRuntime.StrictEquals(a, _yield)) return JsRuntime.Undefined();
        return CompletedResult(AwaiterPromise(a));
    }

    private static object? CompletedResult(object? task)
    {
        var status = Status(task);
        if (JsRuntime.Equal(status, "rejected") || JsRuntime.Equal(status, "canceled"))
            throw Rejection(Completion(task).Error);
        if (JsRuntime.Equal(status, "fulfilled"))
            return Completion(task).Result;
        throw new InvalidOperationException("Task is not yet completed (blocking-over-async is not supported).");
    }

    private static void ObservedRejection(object? error) { }

    [Jazor(Op.Import, RuntimeOp.TaskWhenAll, "System.Threading.Tasks.Task System.Threading.Tasks.Task::WhenAll(System.Threading.Tasks.Task[])", DifferentialCase = "AsyncExt.WhenAllVoidTasks")]
    public static object? WhenAll(IPromise[] tasks) => WhenAllCore(tasks, null, null);

    [Jazor(Op.Import, "generic<1> System.Threading.Tasks.Task<TResult[]> System.Threading.Tasks.Task::WhenAll(System.Threading.Tasks.Task<TResult>[])", Context = ImportContext.Sequence, DifferentialCase = "AsyncExt.WhenAllSum")]
    public static object? WhenAllResults(IPromise[] tasks, string type, object factory, BoundaryProjection? projection = null) =>
        WhenAllCore(tasks, factory, projection);

    private static unsafe object? WhenAllCore(object? tasks, object? factory, BoundaryProjection? projection)
    {
        if (JsRuntime.IsNullish(tasks)) throw new ArgumentNullException("tasks");
        var count = JsRuntime.Length(tasks);
        bool completed = true;
        for (int i = 0; i < count; i++)
        {
            var item = JsRuntime.GetIndex(tasks, i);
            if (JsRuntime.IsNullish(item)) throw new ArgumentException("The tasks argument included a null value.", "tasks");
            if (!TaskIsCompleted(item)) completed = false;
        }

        var task = CreateTask();
        // 无结果重载不分配数组。带结果重载即使没有输入也要使用闭合 T[] 的真实布局。
        Completion(task).Values = factory == null ? JsRuntime.Undefined() : JsRuntime.AllocateVector(factory, count);
        Completion(task).Projection = projection;
        if (completed)
        {
            // 包括失败与取消，所有输入都已完成时不插入 Promise 微任务边界。
            SettleAll(task, tasks, null);
            return task;
        }

        // 保存调用时的任务身份。调用方可以立即覆写传入数组，不能在恢复时重读该数组。
        var state = JsRuntime.NewObject();
        JsRuntime.Set(state, "$task", task);
        var snapshot = JsRuntime.ArraySlice(tasks, 0, count);
        JsRuntime.Set(state, "$inputs", snapshot);
        var finish = JsRuntime.Function(&CompleteWhenAll);
        var reject = JsRuntime.Function(&RejectTask);
        JsRuntime.PromiseThen(JsRuntime.PromiseAllSettled(snapshot), JsRuntime.BindReceiver(finish, state), JsRuntime.BindReceiver(reject, task));
        return task;
    }

    private static object? CompleteWhenAll(object? state, object? outcomes) =>
        SettleAll(JsRuntime.Get(state, "$task"), JsRuntime.Get(state, "$inputs"), outcomes);

    private static object? SettleAll(object? task, object? inputs, object? outcomes)
    {
        object? cancellation = null;
        var values = Completion(task).Values;
        for (int i = 0; i < JsRuntime.Length(inputs); i++)
        {
            var input = JsRuntime.GetIndex(inputs, i);
            // 普通宿主 Promise 没有 CLR 状态，只有这时才从 allSettled 读取结果。
            // WhenAny 的 Promise 只负责恢复执行，实际获胜任务保存在私有完成记录中。
            if (!TaskIsCompleted(input))
            {
                var outcome = JsRuntime.GetIndex(outcomes, i);
                if (JsRuntime.Equal(JsRuntime.GetText(outcome, "status"), "rejected"))
                    return RejectTask(task, JsRuntime.Get(outcome, "reason"));
                if (JsRuntime.IsNotNullish(values)) JsRuntime.SetIndex(values, i, JsRuntime.Get(outcome, "value"));
            }
            else if (TaskIsFaulted(input))
                return RejectTask(task, Completion(input).Error);
            else if (TaskIsCanceled(input))
                cancellation ??= Completion(input).Error;
            else if (JsRuntime.IsNotNullish(values))
                JsRuntime.SetIndex(values, i, Completion(input).Result);
        }
        var projection = Completion(task).Projection;
        Completion(task).Projection = null;
        Completion(task).Values = null;
        return cancellation is null ? CompleteTask(task, values, projection) : FailTask(task, cancellation, true);
    }

    [Jazor(Op.Import, "instance System.Runtime.CompilerServices.ConfiguredTaskAwaitable System.Threading.Tasks.Task::ConfigureAwait(bool)", DifferentialCase = "AsyncExt.ConfigureAwaitFalse")]
    [Jazor(Op.Import, "instance System.Runtime.CompilerServices.ConfiguredTaskAwaitable<TResult> System.Threading.Tasks.Task<TResult>::ConfigureAwait(bool)", DifferentialCase = "AsyncExt.ConfigureAwaitFalse")]
    [Jazor(Op.Import, "instance System.Runtime.CompilerServices.ConfiguredValueTaskAwaitable System.Threading.Tasks.ValueTask::ConfigureAwait(bool)", DifferentialCase = "AsyncExt.ConfigureValueTask")]
    [Jazor(Op.Import, "instance System.Runtime.CompilerServices.ConfiguredValueTaskAwaitable<TResult> System.Threading.Tasks.ValueTask<TResult>::ConfigureAwait(bool)", DifferentialCase = "AsyncExt.ConfigureValueTask")]
    public static object? ConfigureAwait(object? task, bool continueOnCapturedContext) => RuntimeModule.EnsureNotNull(RuntimeModule.Deref(task));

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
