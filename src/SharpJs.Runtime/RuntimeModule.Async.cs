using SharpJs.Bindings;
using SharpJs.Web;

namespace SharpJs.Runtime;

[Jazor(Op.Allowed, "System.Runtime.ExceptionServices.ExceptionDispatchInfo")]
[Jazor(Op.Allowed, "System.Threading.Tasks.Task")]
[Jazor(Op.Allowed, "System.Runtime.CompilerServices.AsyncTaskMethodBuilder")]
[Jazor(Op.Allowed, "System.Runtime.CompilerServices.AsyncValueTaskMethodBuilder")]
[Jazor(Op.Allowed, "System.Runtime.CompilerServices.TaskAwaiter")]
[Jazor(Op.Allowed, "System.Runtime.CompilerServices.ValueTaskAwaiter")]
[Jazor(Op.Allowed, "System.Runtime.CompilerServices.ConfiguredTaskAwaitable")]
[Jazor(Op.Allowed, "System.Runtime.CompilerServices.ConfiguredTaskAwaitable/ConfiguredTaskAwaiter")]
[Jazor(Op.Allowed, "System.Runtime.CompilerServices.ConfiguredTaskAwaitable`1/ConfiguredTaskAwaiter")]
[Jazor(Op.Allowed, "System.Runtime.CompilerServices.ConfiguredValueTaskAwaitable")]
[Jazor(Op.Allowed, "System.Runtime.CompilerServices.ConfiguredValueTaskAwaitable/ConfiguredValueTaskAwaiter")]
[Jazor(Op.Allowed, "System.Runtime.CompilerServices.ConfiguredValueTaskAwaitable`1/ConfiguredValueTaskAwaiter")]
[Jazor(Op.Allowed, "System.Runtime.CompilerServices.YieldAwaitable")]
[Jazor(Op.Allowed, "System.Runtime.CompilerServices.YieldAwaitable/YieldAwaiter")]
[Jazor(Op.Allowed, "System.Runtime.CompilerServices.IAsyncStateMachine")]
public static partial class RuntimeModule
{
    [Jazor(Op.Import, "System.Runtime.ExceptionServices.ExceptionDispatchInfo System.Runtime.ExceptionServices.ExceptionDispatchInfo::Capture(System.Exception)", DifferentialCase = "Exceptions.DispatchIdentity")]
    public static object ExceptionCapture(object? source)
    {
        if (JsRuntime.IsNullish(source)) throw new ArgumentNullException("source");
        var dispatch = JsRuntime.NewObject();
        JsRuntime.Set(dispatch, "$source", source);
        return dispatch;
    }

    [Jazor(Op.Import, "instance void System.Runtime.ExceptionServices.ExceptionDispatchInfo::Throw()", DifferentialCase = "Exceptions.DispatchIdentity")]
    public static void ExceptionDispatchThrow(object? dispatch) =>
        throw JsRuntime.AsException(JsRuntime.Get(EnsureNotNull(dispatch), "$source"));

    public static object CreateTask()
    {
        // The Promise constructor calls its executor synchronously in ES2022.
        var callbacks = JsRuntime.NewObject();
        var executor = new Action<object?, object?, object?>(SavePromiseCallbacks);
        var task = JsRuntime.PromiseNew(JsRuntime.BindReceiver(executor, callbacks));
        JsRuntime.Set(task, "$status", "pending");
        JsRuntime.Set(task, "$result", JsRuntime.Undefined());
        JsRuntime.Set(task, "$error", JsRuntime.Undefined());
        JsRuntime.SetBoolean(task, "$settled", false);
        JsRuntime.Set(task, "$resolve", JsRuntime.Get(callbacks, "$resolve"));
        JsRuntime.Set(task, "$reject", JsRuntime.Get(callbacks, "$reject"));
        return task;
    }

    private static void SavePromiseCallbacks(object? callbacks, object? resolve, object? reject)
    {
        JsRuntime.Set(callbacks, "$resolve", resolve);
        JsRuntime.Set(callbacks, "$reject", reject);
    }

    private static void ForwardPromise(object? promise, object? task)
    {
        var resolve = new Func<object?, object?, object?>(ResolveTask);
        var reject = new Func<object?, object?, object?>(RejectTask);
        JsRuntime.PromiseThen(promise, JsRuntime.BindReceiver(resolve, task), JsRuntime.BindReceiver(reject, task));
    }

    public static object? ResolveTask(object? task, object? value)
    {
        var t = EnsureNotNull(task);
        if (JsRuntime.Truthy(JsRuntime.Get(t, "$settled"))) return JsRuntime.Undefined();
        JsRuntime.SetBoolean(t, "$settled", true);
        JsRuntime.Set(t, "$status", "fulfilled");
        JsRuntime.Set(t, "$result", value);
        JsRuntime.Invoke1(JsRuntime.Get(t, "$resolve"), value);
        return JsRuntime.Undefined();
    }

    public static object? RejectTask(object? task, object? error)
        => FailTask(task, error, false);

    // Promise 只有一种拒绝状态。CLR 的取消由完成路径决定，FromException 即使
    // 收到 OperationCanceledException 也必须保持 Faulted，不能只按异常类型推断。
    private static object? FailTask(object? task, object? error, bool canceled)
    {
        var t = EnsureNotNull(task);
        if (JsRuntime.Truthy(JsRuntime.Get(t, "$settled"))) return JsRuntime.Undefined();
        JsRuntime.SetBoolean(t, "$settled", true);
        JsRuntime.Set(t, "$status", canceled ? "canceled" : "rejected");
        JsRuntime.Set(t, "$error", error);
        // 已完成任务可能只被读取状态，或在稍后的 WhenAny 中落选。防止宿主
        // 将它当作未处理的 Promise 拒绝，原任务仍保存同一异常供 await 重抛。
        JsRuntime.ObserveRejection(t, new Action<object?>(ObservedRejection));
        JsRuntime.Invoke1(JsRuntime.Get(t, "$reject"), error);
        return JsRuntime.Undefined();
    }

    [Jazor(Op.Import, "instance bool System.Threading.Tasks.Task::get_IsCompleted()", DifferentialCase = "AsyncExt.TaskStates")]
    public static bool TaskIsCompleted(object? task) => JsRuntime.GetBoolean(EnsureNotNull(task), "$settled");

    [Jazor(Op.Import, "instance bool System.Threading.Tasks.Task::get_IsCanceled()", DifferentialCase = "AsyncExt.TaskStates")]
    public static bool TaskIsCanceled(object? task) => JsRuntime.Equal(JsRuntime.GetText(EnsureNotNull(task), "$status"), "canceled");

    [Jazor(Op.Import, "instance bool System.Threading.Tasks.Task::get_IsFaulted()", DifferentialCase = "AsyncExt.TaskStates")]
    public static bool TaskIsFaulted(object? task) => JsRuntime.Equal(JsRuntime.GetText(EnsureNotNull(task), "$status"), "rejected");

    [Jazor(Op.Import, "instance bool System.Threading.Tasks.Task::get_IsCompletedSuccessfully()", DifferentialCase = "AsyncExt.TaskStates")]
    public static bool TaskSucceeded(object? task) => JsRuntime.Equal(JsRuntime.GetText(EnsureNotNull(task), "$status"), "fulfilled");

    // ValueTask 和 Task 共享完成状态。结构体实例调用传入的可能是托管地址，
    // 只在这里读取一次，不能从 Promise 是否排入微任务队列推断完成状态。
    [Jazor(Op.Import, "instance bool System.Threading.Tasks.ValueTask::get_IsCompleted()", DifferentialCase = "language:async-iterators/ValueTaskStates.cs")]
    [Jazor(Op.Import, "instance bool System.Threading.Tasks.ValueTask<TResult>::get_IsCompleted()", DifferentialCase = "language:async-iterators/ValueTaskStates.cs")]
    public static bool ValueTaskIsCompleted(object? task) => TaskIsCompleted(Deref(task));

    [Jazor(Op.Import, "instance bool System.Threading.Tasks.ValueTask::get_IsCanceled()", DifferentialCase = "language:async-iterators/ValueTaskStates.cs")]
    [Jazor(Op.Import, "instance bool System.Threading.Tasks.ValueTask<TResult>::get_IsCanceled()", DifferentialCase = "language:async-iterators/ValueTaskStates.cs")]
    public static bool ValueTaskIsCanceled(object? task) => TaskIsCanceled(Deref(task));

    [Jazor(Op.Import, "instance bool System.Threading.Tasks.ValueTask::get_IsFaulted()", DifferentialCase = "language:async-iterators/ValueTaskStates.cs")]
    [Jazor(Op.Import, "instance bool System.Threading.Tasks.ValueTask<TResult>::get_IsFaulted()", DifferentialCase = "language:async-iterators/ValueTaskStates.cs")]
    public static bool ValueTaskIsFaulted(object? task) => TaskIsFaulted(Deref(task));

    [Jazor(Op.Import, "instance bool System.Threading.Tasks.ValueTask::get_IsCompletedSuccessfully()", DifferentialCase = "language:async-iterators/ValueTaskStates.cs")]
    [Jazor(Op.Import, "instance bool System.Threading.Tasks.ValueTask<TResult>::get_IsCompletedSuccessfully()", DifferentialCase = "language:async-iterators/ValueTaskStates.cs")]
    public static bool ValueTaskSucceeded(object? task) => TaskSucceeded(Deref(task));

    /// <summary>Result 和 await 共用取结果逻辑。失败和取消时重抛原异常，调用点负责值类型副本。</summary>
    [Jazor(Op.Import, "instance TResult System.Threading.Tasks.ValueTask<TResult>::get_Result()", DifferentialCase = "language:async-iterators/ValueTaskStates.cs")]
    public static object? ValueTaskResult(object? task) => CompletedResult(Deref(task));

    /// <summary>当前支持的直接结果和 Task 都有可重复读取的完成状态，包装已有任务时必须保留其身份。</summary>
    /// <remarks>如果接入 IValueTaskSource，需在此将一次性消费转换为可复用任务，不能直接返回源。</remarks>
    [Jazor(Op.Import, "instance System.Threading.Tasks.Task System.Threading.Tasks.ValueTask::AsTask()", DifferentialCase = "language:async-iterators/ValueTaskStates.cs")]
    [Jazor(Op.Import, "instance System.Threading.Tasks.Task<TResult> System.Threading.Tasks.ValueTask<TResult>::AsTask()", DifferentialCase = "language:async-iterators/ValueTaskStates.cs")]
    [Jazor(Op.Import, "instance System.Threading.Tasks.ValueTask System.Threading.Tasks.ValueTask::Preserve()", DifferentialCase = "language:async-iterators/ValueTaskStates.cs")]
    [Jazor(Op.Import, "instance System.Threading.Tasks.ValueTask<TResult> System.Threading.Tasks.ValueTask<TResult>::Preserve()", DifferentialCase = "language:async-iterators/ValueTaskStates.cs")]
    public static object? PreserveTask(object? task) => Deref(task);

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
    public static object? TaskFromResult(object? value)
    {
        var task = CreateTask();
        ResolveTask(task, value);
        return task;
    }

    // -1 是无限等待。即使令牌已取消或源已释放，非法延时也要在观察这些状态前抛出。
    private static void ValidateDelay(int milliseconds)
    {
        if (milliseconds < -1) throw new ArgumentOutOfRangeException("millisecondsDelay");
    }

    [Jazor(Op.Import, RuntimeOp.TaskDelay, "System.Threading.Tasks.Task System.Threading.Tasks.Task::Delay(int32)", DifferentialCase = "AsyncCases.DelayAndResume")]
    public static object? DelayTask(int milliseconds)
    {
        ValidateDelay(milliseconds);
        return StartDelay(milliseconds);
    }

    private static object? StartDelay(int milliseconds)
    {
        if (milliseconds == 0) return CreateCompletedTask();
        var task = CreateTask();
        if (milliseconds == -1) return task;
        var resolve = new Func<object?, object?, object?>(ResolveTask);
        JsRuntime.SetTimeout(JsRuntime.BindReceiver(resolve, task), milliseconds);
        return task;
    }

    [Jazor(Op.Import, RuntimeOp.TaskYield, "System.Runtime.CompilerServices.YieldAwaitable System.Threading.Tasks.Task::Yield()", DifferentialCase = "AsyncCases.YieldAndResume")]
    public static object? Yield()
    {
        var value = JsRuntime.NewObject();
        JsRuntime.SetBoolean(value, "$isYield", true);
        return value;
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
        var sm = EnsureNotNull(Deref(stateMachine));
        moveNext(sm);
        return JsRuntime.Undefined();
    }

    [Jazor(Op.Import, "instance System.Threading.Tasks.Task System.Runtime.CompilerServices.AsyncTaskMethodBuilder::get_Task()", DifferentialCase = "AsyncCases.VoidCompleted")]
    [Jazor(Op.Import, "instance System.Threading.Tasks.Task<TResult> System.Runtime.CompilerServices.AsyncTaskMethodBuilder<TResult>::get_Task()", DifferentialCase = "AsyncCases.YieldAndResume")]
    [Jazor(Op.Import, "instance System.Threading.Tasks.ValueTask System.Runtime.CompilerServices.AsyncValueTaskMethodBuilder::get_Task()", DifferentialCase = "AsyncExt.ValueTaskVoid")]
    [Jazor(Op.Import, "instance System.Threading.Tasks.ValueTask<TResult> System.Runtime.CompilerServices.AsyncValueTaskMethodBuilder<TResult>::get_Task()", DifferentialCase = "AsyncExt.ValueTaskYield")]
    public static object? GetAsyncTask(object? builder)
    {
        var b = EnsureNotNull(Deref(builder));
        return JsRuntime.Get(b, "$task");
    }

    [Jazor(Op.Import, RuntimeOp.AsyncBuilderComplete, "instance void System.Runtime.CompilerServices.AsyncTaskMethodBuilder::SetResult()", DifferentialCase = "AsyncCases.VoidCompleted")]
    [Jazor(Op.Import, RuntimeOp.AsyncBuilderComplete, "instance void System.Runtime.CompilerServices.AsyncValueTaskMethodBuilder::SetResult()", DifferentialCase = "AsyncExt.ValueTaskVoid")]
    public static void CompleteAsyncBuilder(object? builder) => SetAsyncResult(builder, JsRuntime.Undefined());

    [Jazor(Op.Import, RuntimeOp.AsyncBuilderSetResult, "instance void System.Runtime.CompilerServices.AsyncTaskMethodBuilder<TResult>::SetResult(TResult)", DifferentialCase = "AsyncCases.YieldAndResume")]
    [Jazor(Op.Import, RuntimeOp.AsyncBuilderSetResult, "instance void System.Runtime.CompilerServices.AsyncValueTaskMethodBuilder<TResult>::SetResult(TResult)", DifferentialCase = "AsyncExt.ValueTaskYield")]
    public static void SetAsyncResult(object? builder, object? value)
    {
        var b = EnsureNotNull(Deref(builder));
        ResolveTask(JsRuntime.Get(b, "$task"), value);
    }

    [Jazor(Op.Import, RuntimeOp.AsyncBuilderSetException, "instance void System.Runtime.CompilerServices.AsyncTaskMethodBuilder::SetException(System.Exception)", DifferentialCase = "AsyncCases.TryCatchAcrossAwait")]
    [Jazor(Op.Import, RuntimeOp.AsyncBuilderSetException, "instance void System.Runtime.CompilerServices.AsyncTaskMethodBuilder<TResult>::SetException(System.Exception)", DifferentialCase = "AsyncCases.UnhandledAsyncThrows")]
    [Jazor(Op.Import, RuntimeOp.AsyncBuilderSetException, "instance void System.Runtime.CompilerServices.AsyncValueTaskMethodBuilder::SetException(System.Exception)", DifferentialCase = "AsyncExt.FailVoidValueTask")]
    [Jazor(Op.Import, RuntimeOp.AsyncBuilderSetException, "instance void System.Runtime.CompilerServices.AsyncValueTaskMethodBuilder<TResult>::SetException(System.Exception)", DifferentialCase = "AsyncExt.FailValueTask")]
    public static void SetAsyncException(object? builder, object? error)
    {
        var b = EnsureNotNull(Deref(builder));
        FailTask(JsRuntime.Get(b, "$task"), error, IsInstance(error, "System.OperationCanceledException") is not null);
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
        var aw = EnsureNotNull(Deref(awaiter));
        var sm = EnsureNotNull(Deref(stateMachine));
        // 注册时固定实例，不能等微任务执行时再读可能已改写的 ref。编译器传入的回调只消费第一个参数，
        // 因而 Promise 传入的完成值或异常不会替代状态机，也不会变成 MoveNext 的参数。
        var resume = JsRuntime.BindReceiver(moveNext, sm);
        if (JsRuntime.Truthy(JsRuntime.Get(aw, "$isYield")))
        {
            JsRuntime.QueueMicrotask(resume);
            return JsRuntime.Undefined();
        }

        JsRuntime.PromiseThen(JsRuntime.PromiseResolve(JsRuntime.Get(aw, "$task")), resume, resume);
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
        var t = EnsureNotNull(Deref(task));
        if (JsRuntime.Truthy(JsRuntime.Get(t, "$isYield"))) return t;
        var status = JsRuntime.Get(t, "$status");
        if (JsRuntime.Equal(JsRuntime.TypeOf(status), "string"))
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
        var a = EnsureNotNull(Deref(awaiter));
        if (JsRuntime.Truthy(JsRuntime.Get(a, "$isYield"))) return false;
        var task = EnsureNotNull(JsRuntime.Get(a, "$task"));
        return !JsRuntime.Equal(JsRuntime.GetText(task, "$status"), "pending");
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
        var a = EnsureNotNull(Deref(awaiter));
        if (JsRuntime.Truthy(JsRuntime.Get(a, "$isYield"))) return JsRuntime.Undefined();
        return CompletedResult(JsRuntime.Get(a, "$task"));
    }

    private static object? CompletedResult(object? task)
    {
        var status = JsRuntime.GetText(EnsureNotNull(task), "$status");
        if (JsRuntime.Equal(status, "rejected") || JsRuntime.Equal(status, "canceled"))
            throw JsRuntime.AsException(JsRuntime.Get(task, "$error"));
        if (JsRuntime.Equal(status, "fulfilled"))
            return JsRuntime.Get(task, "$result");
        throw new InvalidOperationException("Task is not yet completed (blocking-over-async is not supported).");
    }

    private static void ObservedRejection(object? error) { }

    [Jazor(Op.Import, RuntimeOp.TaskWhenAll, "System.Threading.Tasks.Task System.Threading.Tasks.Task::WhenAll(System.Threading.Tasks.Task[])", DifferentialCase = "AsyncExt.WhenAllVoidTasks")]
    [Jazor(Op.Import, RuntimeOp.TaskWhenAll, "generic<1> System.Threading.Tasks.Task<TResult[]> System.Threading.Tasks.Task::WhenAll(System.Threading.Tasks.Task<TResult>[])", DifferentialCase = "AsyncExt.WhenAllSum")]
    public static object? WhenAll(IPromise[] tasks) => WhenAllCore(tasks);

    private static object? WhenAllCore(object? tasks)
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
        var finish = new Func<object?, object?, object?>(CompleteWhenAll);
        var reject = new Func<object?, object?, object?>(RejectTask);
        JsRuntime.PromiseThen(JsRuntime.PromiseAllSettled(snapshot), JsRuntime.BindReceiver(finish, state), JsRuntime.BindReceiver(reject, task));
        return task;
    }

    private static object? CompleteWhenAll(object? state, object? outcomes) =>
        SettleAll(JsRuntime.Get(state, "$task"), JsRuntime.Get(state, "$inputs"), outcomes);

    private static object? SettleAll(object? task, object? inputs, object? outcomes)
    {
        object? cancellation = null;
        var values = JsRuntime.NewArray();
        for (int i = 0; i < JsRuntime.Length(inputs); i++)
        {
            var input = JsRuntime.GetIndex(inputs, i);
            // 普通宿主 Promise 没有 CLR 状态，只有这时才从 allSettled 读取结果。
            // WhenAny 的 Promise 只负责恢复执行，实际获胜任务保存在 $result。
            if (!TaskIsCompleted(input))
            {
                var outcome = JsRuntime.GetIndex(outcomes, i);
                if (JsRuntime.Equal(JsRuntime.GetText(outcome, "status"), "rejected"))
                    return RejectTask(task, JsRuntime.Get(outcome, "reason"));
                JsRuntime.SetIndex(values, i, JsRuntime.Get(outcome, "value"));
            }
            else if (TaskIsFaulted(input))
                return RejectTask(task, JsRuntime.Get(input, "$error"));
            else if (TaskIsCanceled(input))
                cancellation ??= JsRuntime.Get(input, "$error");
            else
                JsRuntime.SetIndex(values, i, JsRuntime.Get(input, "$result"));
        }
        return cancellation is null ? ResolveTask(task, values) : FailTask(task, cancellation, true);
    }

    [Jazor(Op.Import, "instance System.Runtime.CompilerServices.ConfiguredTaskAwaitable System.Threading.Tasks.Task::ConfigureAwait(bool)", DifferentialCase = "AsyncExt.ConfigureAwaitFalse")]
    [Jazor(Op.Import, "instance System.Runtime.CompilerServices.ConfiguredTaskAwaitable<TResult> System.Threading.Tasks.Task<TResult>::ConfigureAwait(bool)", DifferentialCase = "AsyncExt.ConfigureAwaitFalse")]
    [Jazor(Op.Import, "instance System.Runtime.CompilerServices.ConfiguredValueTaskAwaitable System.Threading.Tasks.ValueTask::ConfigureAwait(bool)", DifferentialCase = "AsyncExt.ConfigureValueTask")]
    [Jazor(Op.Import, "instance System.Runtime.CompilerServices.ConfiguredValueTaskAwaitable<TResult> System.Threading.Tasks.ValueTask<TResult>::ConfigureAwait(bool)", DifferentialCase = "AsyncExt.ConfigureValueTask")]
    public static object? ConfigureAwait(object? task, bool continueOnCapturedContext) => EnsureNotNull(Deref(task));

    [Jazor(Op.Import, RuntimeOp.ValueTaskWrap, "instance void System.Threading.Tasks.ValueTask<TResult>::.ctor(System.Threading.Tasks.Task<TResult>)", DifferentialCase = "AsyncExt.ValueTaskFromTask")]
    [Jazor(Op.Import, RuntimeOp.ValueTaskWrap, "instance void System.Threading.Tasks.ValueTask::.ctor(System.Threading.Tasks.Task)", DifferentialCase = "AsyncExt.ConfigureValueTask")]
    public static object? WrapValueTask(object? value)
    {
        if (JsRuntime.IsNullish(value)) throw new ArgumentNullException("task");
        return value;
    }

    private static object? Awaiter(object? task)
    {
        var awaiter = JsRuntime.NewObject();
        JsRuntime.Set(awaiter, "$task", task);
        return awaiter;
    }
}
