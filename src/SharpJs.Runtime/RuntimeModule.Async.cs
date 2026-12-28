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
    [RuntimeIntrinsic(RuntimeOp.ExceptionCapture)]
    [Jazor(Op.Compile, "System.Runtime.ExceptionServices.ExceptionDispatchInfo System.Runtime.ExceptionServices.ExceptionDispatchInfo::Capture(System.Exception)",
        nameof(RuntimeOp.ExceptionCapture), DifferentialCase = "Exceptions.DispatchIdentity")]
    public static object ExceptionCapture(object? source)
    {
        if (JsRuntime.IsNullish(source)) throw new ArgumentNullException("source");
        var dispatch = JsRuntime.NewObject();
        JsRuntime.Set(dispatch, "$source", source);
        return dispatch;
    }

    [RuntimeIntrinsic(RuntimeOp.ExceptionDispatchThrow)]
    [Jazor(Op.Compile, "instance void System.Runtime.ExceptionServices.ExceptionDispatchInfo::Throw()",
        nameof(RuntimeOp.ExceptionDispatchThrow), DifferentialCase = "Exceptions.DispatchIdentity")]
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

    [RuntimeIntrinsic(RuntimeOp.TaskIsCompleted)]
    [Jazor(Op.Compile, "instance bool System.Threading.Tasks.Task::get_IsCompleted()",
        nameof(RuntimeOp.TaskIsCompleted), DifferentialCase = "AsyncExt.TaskStates")]
    public static bool TaskIsCompleted(object? task) => JsRuntime.GetBoolean(EnsureNotNull(task), "$settled");

    [RuntimeIntrinsic(RuntimeOp.TaskIsCanceled)]
    [Jazor(Op.Compile, "instance bool System.Threading.Tasks.Task::get_IsCanceled()",
        nameof(RuntimeOp.TaskIsCanceled), DifferentialCase = "AsyncExt.TaskStates")]
    public static bool TaskIsCanceled(object? task) => SharpJs.Web.String.Equal(JsRuntime.GetText(EnsureNotNull(task), "$status"), "canceled");

    [RuntimeIntrinsic(RuntimeOp.TaskIsFaulted)]
    [Jazor(Op.Compile, "instance bool System.Threading.Tasks.Task::get_IsFaulted()",
        nameof(RuntimeOp.TaskIsFaulted), DifferentialCase = "AsyncExt.TaskStates")]
    public static bool TaskIsFaulted(object? task) => SharpJs.Web.String.Equal(JsRuntime.GetText(EnsureNotNull(task), "$status"), "rejected");

    [RuntimeIntrinsic(RuntimeOp.TaskIsCompletedSuccessfully)]
    [Jazor(Op.Compile, "instance bool System.Threading.Tasks.Task::get_IsCompletedSuccessfully()",
        nameof(RuntimeOp.TaskIsCompletedSuccessfully), DifferentialCase = "AsyncExt.TaskStates")]
    public static bool TaskSucceeded(object? task) => SharpJs.Web.String.Equal(JsRuntime.GetText(EnsureNotNull(task), "$status"), "fulfilled");

    [RuntimeIntrinsic(RuntimeOp.TaskCompleted)]
    [Jazor(Op.Compile, "System.Threading.Tasks.Task System.Threading.Tasks.Task::get_CompletedTask()",
        nameof(RuntimeOp.TaskCompleted), DifferentialCase = "AsyncCases.VoidCompleted")]
    [Jazor(Op.Compile, "System.Threading.Tasks.ValueTask System.Threading.Tasks.ValueTask::get_CompletedTask()",
        nameof(RuntimeOp.TaskCompleted), DifferentialCase = "AsyncCases.ValueTaskCompleted")]
    [Jazor(Op.Compile, "System.Threading.Tasks.ValueTask",
        nameof(RuntimeOp.TaskCompleted), DefaultValueFor = "System.Threading.Tasks.ValueTask")]
    public static object? CreateCompletedTask()
    {
        var task = CreateTask();
        ResolveTask(task, JsRuntime.Undefined());
        return task;
    }

    [RuntimeIntrinsic(RuntimeOp.TaskFromResult)]
    [Jazor(Op.Compile, "generic<1> System.Threading.Tasks.Task<TResult> System.Threading.Tasks.Task::FromResult(TResult)",
        nameof(RuntimeOp.TaskFromResult), DifferentialCase = "AsyncCases.SyncCompleted")]
    [Jazor(Op.Compile, "generic<1> System.Threading.Tasks.ValueTask<TResult> System.Threading.Tasks.ValueTask::FromResult(TResult)",
        nameof(RuntimeOp.TaskFromResult), DifferentialCase = "AsyncExt.ConfigureValueTask")]
    [Jazor(Op.Compile, "instance void System.Threading.Tasks.ValueTask<TResult>::.ctor(TResult)",
        nameof(RuntimeOp.TaskFromResult), DefaultValueFor = "System.Threading.Tasks.ValueTask`1",
        DifferentialCase = "AsyncExt.ValueTaskSync")]
    public static object? TaskFromResult(object? value)
    {
        var task = CreateTask();
        ResolveTask(task, value);
        return task;
    }

    [RuntimeIntrinsic(RuntimeOp.TaskDelay)]
    [Jazor(Op.Compile, "System.Threading.Tasks.Task System.Threading.Tasks.Task::Delay(int32)",
        nameof(RuntimeOp.TaskDelay), DifferentialCase = "AsyncCases.DelayAndResume")]
    public static object? DelayTask(int milliseconds)
    {
        if (milliseconds < -1) throw new ArgumentOutOfRangeException("millisecondsDelay");
        if (milliseconds == 0) return CreateCompletedTask();
        var task = CreateTask();
        if (milliseconds == -1) return task;
        var resolve = new Func<object?, object?, object?>(ResolveTask);
        JsRuntime.SetTimeout(JsRuntime.BindReceiver(resolve, task), milliseconds);
        return task;
    }

    [RuntimeIntrinsic(RuntimeOp.TaskYield)]
    [Jazor(Op.Compile, "System.Runtime.CompilerServices.YieldAwaitable System.Threading.Tasks.Task::Yield()",
        nameof(RuntimeOp.TaskYield), DifferentialCase = "AsyncCases.YieldAndResume")]
    public static object? Yield()
    {
        var value = JsRuntime.NewObject();
        JsRuntime.SetBoolean(value, "$isYield", true);
        return value;
    }

    [RuntimeIntrinsic(RuntimeOp.AsyncBuilderCreate)]
    [Jazor(Op.Compile, "System.Runtime.CompilerServices.AsyncTaskMethodBuilder System.Runtime.CompilerServices.AsyncTaskMethodBuilder::Create()",
        nameof(RuntimeOp.AsyncBuilderCreate), DifferentialCase = "AsyncCases.VoidCompleted")]
    [Jazor(Op.Compile, "System.Runtime.CompilerServices.AsyncTaskMethodBuilder<TResult> System.Runtime.CompilerServices.AsyncTaskMethodBuilder<TResult>::Create()",
        nameof(RuntimeOp.AsyncBuilderCreate), DifferentialCase = "AsyncCases.YieldAndResume")]
    [Jazor(Op.Compile, "System.Runtime.CompilerServices.AsyncValueTaskMethodBuilder System.Runtime.CompilerServices.AsyncValueTaskMethodBuilder::Create()",
        nameof(RuntimeOp.AsyncBuilderCreate), DifferentialCase = "AsyncExt.ValueTaskVoid")]
    [Jazor(Op.Compile, "System.Runtime.CompilerServices.AsyncValueTaskMethodBuilder<TResult> System.Runtime.CompilerServices.AsyncValueTaskMethodBuilder<TResult>::Create()",
        nameof(RuntimeOp.AsyncBuilderCreate), DifferentialCase = "AsyncExt.ValueTaskYield")]
    public static object? CreateAsyncBuilder()
    {
        var builder = JsRuntime.NewObject();
        JsRuntime.Set(builder, "$task", CreateTask());
        return builder;
    }

    /// <summary>在原状态机上同步执行编译器提供的接口回调，使首次挂起前的写入对调用方可见。</summary>
    [RuntimeIntrinsic(RuntimeOp.AsyncBuilderStart)]
    [Jazor(Op.Compile, "generic<1> instance void System.Runtime.CompilerServices.AsyncTaskMethodBuilder::Start(TStateMachine&)",
        nameof(RuntimeOp.AsyncBuilderStart), DifferentialCase = "AsyncCases.VoidCompleted")]
    [Jazor(Op.Compile, "generic<1> instance void System.Runtime.CompilerServices.AsyncTaskMethodBuilder<TResult>::Start(TStateMachine&)",
        nameof(RuntimeOp.AsyncBuilderStart), DifferentialCase = "AsyncCases.YieldAndResume")]
    [Jazor(Op.Compile, "generic<1> instance void System.Runtime.CompilerServices.AsyncValueTaskMethodBuilder::Start(TStateMachine&)",
        nameof(RuntimeOp.AsyncBuilderStart), DifferentialCase = "AsyncExt.ValueTaskVoid")]
    [Jazor(Op.Compile, "generic<1> instance void System.Runtime.CompilerServices.AsyncValueTaskMethodBuilder<TResult>::Start(TStateMachine&)",
        nameof(RuntimeOp.AsyncBuilderStart), DifferentialCase = "AsyncExt.ValueTaskYield")]
    public static object? StartAsyncBuilder(object? builder, object? stateMachine, Action<object?> moveNext)
    {
        var sm = EnsureNotNull(Deref(stateMachine));
        moveNext(sm);
        return JsRuntime.Undefined();
    }

    [RuntimeIntrinsic(RuntimeOp.AsyncBuilderTask)]
    [Jazor(Op.Compile, "instance System.Threading.Tasks.Task System.Runtime.CompilerServices.AsyncTaskMethodBuilder::get_Task()",
        nameof(RuntimeOp.AsyncBuilderTask), DifferentialCase = "AsyncCases.VoidCompleted")]
    [Jazor(Op.Compile, "instance System.Threading.Tasks.Task<TResult> System.Runtime.CompilerServices.AsyncTaskMethodBuilder<TResult>::get_Task()",
        nameof(RuntimeOp.AsyncBuilderTask), DifferentialCase = "AsyncCases.YieldAndResume")]
    [Jazor(Op.Compile, "instance System.Threading.Tasks.ValueTask System.Runtime.CompilerServices.AsyncValueTaskMethodBuilder::get_Task()",
        nameof(RuntimeOp.AsyncBuilderTask), DifferentialCase = "AsyncExt.ValueTaskVoid")]
    [Jazor(Op.Compile, "instance System.Threading.Tasks.ValueTask<TResult> System.Runtime.CompilerServices.AsyncValueTaskMethodBuilder<TResult>::get_Task()",
        nameof(RuntimeOp.AsyncBuilderTask), DifferentialCase = "AsyncExt.ValueTaskYield")]
    public static object? GetAsyncTask(object? builder)
    {
        var b = EnsureNotNull(Deref(builder));
        return JsRuntime.Get(b, "$task");
    }

    [RuntimeIntrinsic(RuntimeOp.AsyncBuilderSetResult)]
    [Jazor(Op.Compile, "instance void System.Runtime.CompilerServices.AsyncTaskMethodBuilder::SetResult()",
        nameof(RuntimeOp.AsyncBuilderSetResult), DifferentialCase = "AsyncCases.VoidCompleted")]
    [Jazor(Op.Compile, "instance void System.Runtime.CompilerServices.AsyncTaskMethodBuilder<TResult>::SetResult(TResult)",
        nameof(RuntimeOp.AsyncBuilderSetResult), DifferentialCase = "AsyncCases.YieldAndResume")]
    [Jazor(Op.Compile, "instance void System.Runtime.CompilerServices.AsyncValueTaskMethodBuilder::SetResult()",
        nameof(RuntimeOp.AsyncBuilderSetResult), DifferentialCase = "AsyncExt.ValueTaskVoid")]
    [Jazor(Op.Compile, "instance void System.Runtime.CompilerServices.AsyncValueTaskMethodBuilder<TResult>::SetResult(TResult)",
        nameof(RuntimeOp.AsyncBuilderSetResult), DifferentialCase = "AsyncExt.ValueTaskYield")]
    public static object? SetAsyncResult(object? builder, object? value)
    {
        var b = EnsureNotNull(Deref(builder));
        ResolveTask(JsRuntime.Get(b, "$task"), value);
        return JsRuntime.Undefined();
    }

    [RuntimeIntrinsic(RuntimeOp.AsyncBuilderSetException)]
    [Jazor(Op.Compile, "instance void System.Runtime.CompilerServices.AsyncTaskMethodBuilder::SetException(System.Exception)",
        nameof(RuntimeOp.AsyncBuilderSetException), DifferentialCase = "AsyncCases.TryCatchAcrossAwait")]
    [Jazor(Op.Compile, "instance void System.Runtime.CompilerServices.AsyncTaskMethodBuilder<TResult>::SetException(System.Exception)",
        nameof(RuntimeOp.AsyncBuilderSetException), DifferentialCase = "AsyncCases.UnhandledAsyncThrows")]
    [Jazor(Op.Compile, "instance void System.Runtime.CompilerServices.AsyncValueTaskMethodBuilder::SetException(System.Exception)",
        nameof(RuntimeOp.AsyncBuilderSetException), DifferentialCase = "AsyncExt.FailVoidValueTask")]
    [Jazor(Op.Compile, "instance void System.Runtime.CompilerServices.AsyncValueTaskMethodBuilder<TResult>::SetException(System.Exception)",
        nameof(RuntimeOp.AsyncBuilderSetException), DifferentialCase = "AsyncExt.FailValueTask")]
    public static object? SetAsyncException(object? builder, object? error)
    {
        var b = EnsureNotNull(Deref(builder));
        FailTask(JsRuntime.Get(b, "$task"), error, IsInstance(error, "System.OperationCanceledException") is not null);
        return JsRuntime.Undefined();
    }

    [RuntimeIntrinsic(RuntimeOp.AsyncBuilderSetStateMachine)]
    [Jazor(Op.Compile, "instance void System.Runtime.CompilerServices.AsyncTaskMethodBuilder::SetStateMachine(System.Runtime.CompilerServices.IAsyncStateMachine)",
        nameof(RuntimeOp.AsyncBuilderSetStateMachine), DifferentialCase = "TaskProbes.ManualResume")]
    [Jazor(Op.Compile, "instance void System.Runtime.CompilerServices.AsyncTaskMethodBuilder<TResult>::SetStateMachine(System.Runtime.CompilerServices.IAsyncStateMachine)",
        nameof(RuntimeOp.AsyncBuilderSetStateMachine), DifferentialCase = "TaskProbes.ManualResume")]
    [Jazor(Op.Compile, "instance void System.Runtime.CompilerServices.AsyncValueTaskMethodBuilder::SetStateMachine(System.Runtime.CompilerServices.IAsyncStateMachine)",
        nameof(RuntimeOp.AsyncBuilderSetStateMachine), DifferentialCase = "TaskProbes.ManualResume")]
    [Jazor(Op.Compile, "instance void System.Runtime.CompilerServices.AsyncValueTaskMethodBuilder<TResult>::SetStateMachine(System.Runtime.CompilerServices.IAsyncStateMachine)",
        nameof(RuntimeOp.AsyncBuilderSetStateMachine), DifferentialCase = "TaskProbes.ManualResume")]
    public static void SetAsyncStateMachine(object? builder, object? stateMachine)
    {
        // JS continuations capture the state machine directly and need no boxed copy.
        if (JsRuntime.IsNullish(stateMachine)) throw new ArgumentNullException("stateMachine");
    }

    /// <summary>用注册时的状态机实例和编译器提供的接口回调恢复执行。任务成功和失败都由同一入口处理。</summary>
    [RuntimeIntrinsic(RuntimeOp.AsyncBuilderAwait)]
    [Jazor(Op.Compile, "generic<2> instance void System.Runtime.CompilerServices.AsyncTaskMethodBuilder::AwaitOnCompleted(TAwaiter&, TStateMachine&)",
        nameof(RuntimeOp.AsyncBuilderAwait), DifferentialCase = "TaskProbes.ManualResume")]
    [Jazor(Op.Compile, "generic<2> instance void System.Runtime.CompilerServices.AsyncTaskMethodBuilder<TResult>::AwaitOnCompleted(TAwaiter&, TStateMachine&)",
        nameof(RuntimeOp.AsyncBuilderAwait), DifferentialCase = "TaskProbes.ManualResume")]
    [Jazor(Op.Compile, "generic<2> instance void System.Runtime.CompilerServices.AsyncValueTaskMethodBuilder::AwaitOnCompleted(TAwaiter&, TStateMachine&)",
        nameof(RuntimeOp.AsyncBuilderAwait), DifferentialCase = "TaskProbes.ManualResume")]
    [Jazor(Op.Compile, "generic<2> instance void System.Runtime.CompilerServices.AsyncValueTaskMethodBuilder<TResult>::AwaitOnCompleted(TAwaiter&, TStateMachine&)",
        nameof(RuntimeOp.AsyncBuilderAwait), DifferentialCase = "TaskProbes.ManualResume")]
    [Jazor(Op.Compile, "generic<2> instance void System.Runtime.CompilerServices.AsyncTaskMethodBuilder::AwaitUnsafeOnCompleted(TAwaiter&, TStateMachine&)",
        nameof(RuntimeOp.AsyncBuilderAwait), DifferentialCase = "AsyncCases.VoidCompleted")]
    [Jazor(Op.Compile, "generic<2> instance void System.Runtime.CompilerServices.AsyncTaskMethodBuilder<TResult>::AwaitUnsafeOnCompleted(TAwaiter&, TStateMachine&)",
        nameof(RuntimeOp.AsyncBuilderAwait), DifferentialCase = "AsyncCases.YieldAndResume")]
    [Jazor(Op.Compile, "generic<2> instance void System.Runtime.CompilerServices.AsyncValueTaskMethodBuilder::AwaitUnsafeOnCompleted(TAwaiter&, TStateMachine&)",
        nameof(RuntimeOp.AsyncBuilderAwait), DifferentialCase = "AsyncExt.ValueTaskVoid")]
    [Jazor(Op.Compile, "generic<2> instance void System.Runtime.CompilerServices.AsyncValueTaskMethodBuilder<TResult>::AwaitUnsafeOnCompleted(TAwaiter&, TStateMachine&)",
        nameof(RuntimeOp.AsyncBuilderAwait), DifferentialCase = "AsyncExt.ValueTaskYield")]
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

    [RuntimeIntrinsic(RuntimeOp.TaskGetAwaiter)]
    [Jazor(Op.Compile, "instance System.Runtime.CompilerServices.TaskAwaiter System.Threading.Tasks.Task::GetAwaiter()",
        nameof(RuntimeOp.TaskGetAwaiter), DifferentialCase = "AsyncCases.DelayAndResume")]
    [Jazor(Op.Compile, "instance System.Runtime.CompilerServices.ConfiguredTaskAwaitable/ConfiguredTaskAwaiter System.Runtime.CompilerServices.ConfiguredTaskAwaitable::GetAwaiter()",
        nameof(RuntimeOp.TaskGetAwaiter), DifferentialCase = "AsyncExt.ConfigureAwaitFalse")]
    [Jazor(Op.Compile, "instance System.Runtime.CompilerServices.TaskAwaiter<TResult> System.Threading.Tasks.Task<TResult>::GetAwaiter()",
        nameof(RuntimeOp.TaskGetAwaiter), DifferentialCase = "AsyncCases.SyncCompleted")]
    [Jazor(Op.Compile, "instance System.Runtime.CompilerServices.ConfiguredTaskAwaitable`1/ConfiguredTaskAwaiter<TResult> System.Runtime.CompilerServices.ConfiguredTaskAwaitable<TResult>::GetAwaiter()",
        nameof(RuntimeOp.TaskGetAwaiter), DifferentialCase = "AsyncExt.ConfigureAwaitFalse")]
    [Jazor(Op.Compile, "instance System.Runtime.CompilerServices.ValueTaskAwaiter System.Threading.Tasks.ValueTask::GetAwaiter()",
        nameof(RuntimeOp.TaskGetAwaiter), DifferentialCase = "AsyncCases.ValueTaskCompleted")]
    [Jazor(Op.Compile, "instance System.Runtime.CompilerServices.ConfiguredValueTaskAwaitable/ConfiguredValueTaskAwaiter System.Runtime.CompilerServices.ConfiguredValueTaskAwaitable::GetAwaiter()",
        nameof(RuntimeOp.TaskGetAwaiter), DifferentialCase = "AsyncExt.ConfigureValueTask")]
    [Jazor(Op.Compile, "instance System.Runtime.CompilerServices.ValueTaskAwaiter<TResult> System.Threading.Tasks.ValueTask<TResult>::GetAwaiter()",
        nameof(RuntimeOp.TaskGetAwaiter), DifferentialCase = "AsyncExt.ValueTaskSync")]
    [Jazor(Op.Compile, "instance System.Runtime.CompilerServices.ConfiguredValueTaskAwaitable`1/ConfiguredValueTaskAwaiter<TResult> System.Runtime.CompilerServices.ConfiguredValueTaskAwaitable<TResult>::GetAwaiter()",
        nameof(RuntimeOp.TaskGetAwaiter), DifferentialCase = "AsyncExt.ConfigureValueTask")]
    [Jazor(Op.Compile, "instance System.Runtime.CompilerServices.YieldAwaitable/YieldAwaiter System.Runtime.CompilerServices.YieldAwaitable::GetAwaiter()",
        nameof(RuntimeOp.TaskGetAwaiter), DifferentialCase = "AsyncCases.YieldAndResume")]
    public static object? GetAwaiter(object? task)
    {
        var t = EnsureNotNull(Deref(task));
        if (JsRuntime.Truthy(JsRuntime.Get(t, "$isYield"))) return t;
        var status = JsRuntime.Get(t, "$status");
        if (SharpJs.Web.String.Equal(JsRuntime.TypeOf(status), "string"))
            return Awaiter(t);

        var wrapper = CreateTask();
        ForwardPromise(JsRuntime.PromiseResolve(t), wrapper);
        return Awaiter(wrapper);
    }

    [RuntimeIntrinsic(RuntimeOp.AwaiterIsCompleted)]
    [Jazor(Op.Compile, "instance bool System.Runtime.CompilerServices.TaskAwaiter::get_IsCompleted()",
        nameof(RuntimeOp.AwaiterIsCompleted), DifferentialCase = "AsyncCases.DelayAndResume")]
    [Jazor(Op.Compile, "instance bool System.Runtime.CompilerServices.ConfiguredTaskAwaitable/ConfiguredTaskAwaiter::get_IsCompleted()",
        nameof(RuntimeOp.AwaiterIsCompleted), DifferentialCase = "AsyncExt.ConfigureAwaitFalse")]
    [Jazor(Op.Compile, "instance bool System.Runtime.CompilerServices.TaskAwaiter<TResult>::get_IsCompleted()",
        nameof(RuntimeOp.AwaiterIsCompleted), DifferentialCase = "AsyncCases.SyncCompleted")]
    [Jazor(Op.Compile, "instance bool System.Runtime.CompilerServices.ConfiguredTaskAwaitable`1/ConfiguredTaskAwaiter<TResult>::get_IsCompleted()",
        nameof(RuntimeOp.AwaiterIsCompleted), DifferentialCase = "AsyncExt.ConfigureAwaitFalse")]
    [Jazor(Op.Compile, "instance bool System.Runtime.CompilerServices.ValueTaskAwaiter::get_IsCompleted()",
        nameof(RuntimeOp.AwaiterIsCompleted), DifferentialCase = "AsyncCases.ValueTaskCompleted")]
    [Jazor(Op.Compile, "instance bool System.Runtime.CompilerServices.ConfiguredValueTaskAwaitable/ConfiguredValueTaskAwaiter::get_IsCompleted()",
        nameof(RuntimeOp.AwaiterIsCompleted), DifferentialCase = "AsyncExt.ConfigureValueTask")]
    [Jazor(Op.Compile, "instance bool System.Runtime.CompilerServices.ValueTaskAwaiter<TResult>::get_IsCompleted()",
        nameof(RuntimeOp.AwaiterIsCompleted), DifferentialCase = "AsyncExt.ValueTaskSync")]
    [Jazor(Op.Compile, "instance bool System.Runtime.CompilerServices.ConfiguredValueTaskAwaitable`1/ConfiguredValueTaskAwaiter<TResult>::get_IsCompleted()",
        nameof(RuntimeOp.AwaiterIsCompleted), DifferentialCase = "AsyncExt.ConfigureValueTask")]
    [Jazor(Op.Compile, "instance bool System.Runtime.CompilerServices.YieldAwaitable/YieldAwaiter::get_IsCompleted()",
        nameof(RuntimeOp.AwaiterIsCompleted), DifferentialCase = "AsyncCases.YieldAndResume")]
    public static bool IsAwaiterCompleted(object? awaiter)
    {
        var a = EnsureNotNull(Deref(awaiter));
        if (JsRuntime.Truthy(JsRuntime.Get(a, "$isYield"))) return false;
        var task = EnsureNotNull(JsRuntime.Get(a, "$task"));
        return !SharpJs.Web.String.Equal(JsRuntime.GetText(task, "$status"), "pending");
    }

    [RuntimeIntrinsic(RuntimeOp.AwaiterGetResult)]
    [Jazor(Op.Compile, "instance void System.Runtime.CompilerServices.TaskAwaiter::GetResult()",
        nameof(RuntimeOp.AwaiterGetResult), DifferentialCase = "AsyncCases.DelayAndResume")]
    [Jazor(Op.Compile, "instance void System.Runtime.CompilerServices.ConfiguredTaskAwaitable/ConfiguredTaskAwaiter::GetResult()",
        nameof(RuntimeOp.AwaiterGetResult), DifferentialCase = "AsyncExt.ConfigureAwaitFalse")]
    [Jazor(Op.Compile, "instance TResult System.Runtime.CompilerServices.TaskAwaiter<TResult>::GetResult()",
        nameof(RuntimeOp.AwaiterGetResult), DifferentialCase = "AsyncCases.SyncCompleted")]
    [Jazor(Op.Compile, "instance TResult System.Runtime.CompilerServices.ConfiguredTaskAwaitable`1/ConfiguredTaskAwaiter<TResult>::GetResult()",
        nameof(RuntimeOp.AwaiterGetResult), DifferentialCase = "AsyncExt.ConfigureAwaitFalse")]
    [Jazor(Op.Compile, "instance void System.Runtime.CompilerServices.ValueTaskAwaiter::GetResult()",
        nameof(RuntimeOp.AwaiterGetResult), DifferentialCase = "AsyncCases.ValueTaskCompleted")]
    [Jazor(Op.Compile, "instance void System.Runtime.CompilerServices.ConfiguredValueTaskAwaitable/ConfiguredValueTaskAwaiter::GetResult()",
        nameof(RuntimeOp.AwaiterGetResult), DifferentialCase = "AsyncExt.ConfigureValueTask")]
    [Jazor(Op.Compile, "instance TResult System.Runtime.CompilerServices.ValueTaskAwaiter<TResult>::GetResult()",
        nameof(RuntimeOp.AwaiterGetResult), DifferentialCase = "AsyncExt.ValueTaskSync")]
    [Jazor(Op.Compile, "instance TResult System.Runtime.CompilerServices.ConfiguredValueTaskAwaitable`1/ConfiguredValueTaskAwaiter<TResult>::GetResult()",
        nameof(RuntimeOp.AwaiterGetResult), DifferentialCase = "AsyncExt.ConfigureValueTask")]
    [Jazor(Op.Compile, "instance void System.Runtime.CompilerServices.YieldAwaitable/YieldAwaiter::GetResult()",
        nameof(RuntimeOp.AwaiterGetResult), DifferentialCase = "AsyncCases.YieldAndResume")]
    public static object? GetAwaiterResult(object? awaiter)
    {
        var a = EnsureNotNull(Deref(awaiter));
        if (JsRuntime.Truthy(JsRuntime.Get(a, "$isYield"))) return JsRuntime.Undefined();
        var task = EnsureNotNull(JsRuntime.Get(a, "$task"));
        var status = JsRuntime.GetText(task, "$status");
        if (SharpJs.Web.String.Equal(status, "rejected") || SharpJs.Web.String.Equal(status, "canceled"))
            throw JsRuntime.AsException(JsRuntime.Get(task, "$error"));
        if (SharpJs.Web.String.Equal(status, "fulfilled"))
            return JsRuntime.Get(task, "$result");
        throw new InvalidOperationException("Task is not yet completed (blocking-over-async is not supported).");
    }

    private static void ObservedRejection(object? error) { }

    [RuntimeIntrinsic(RuntimeOp.TaskWhenAll)]
    [Jazor(Op.Compile, "System.Threading.Tasks.Task System.Threading.Tasks.Task::WhenAll(System.Threading.Tasks.Task[])",
        nameof(RuntimeOp.TaskWhenAll), DifferentialCase = "AsyncExt.WhenAllVoidTasks")]
    [Jazor(Op.Compile, "generic<1> System.Threading.Tasks.Task<TResult[]> System.Threading.Tasks.Task::WhenAll(System.Threading.Tasks.Task<TResult>[])",
        nameof(RuntimeOp.TaskWhenAll), DifferentialCase = "AsyncExt.WhenAllSum")]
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
                if (SharpJs.Web.String.Equal(JsRuntime.GetText(outcome, "status"), "rejected"))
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

    [RuntimeIntrinsic(RuntimeOp.TaskConfigureAwait)]
    [Jazor(Op.Compile, "instance System.Runtime.CompilerServices.ConfiguredTaskAwaitable System.Threading.Tasks.Task::ConfigureAwait(bool)",
        nameof(RuntimeOp.TaskConfigureAwait), DifferentialCase = "AsyncExt.ConfigureAwaitFalse")]
    [Jazor(Op.Compile, "instance System.Runtime.CompilerServices.ConfiguredTaskAwaitable<TResult> System.Threading.Tasks.Task<TResult>::ConfigureAwait(bool)",
        nameof(RuntimeOp.TaskConfigureAwait), DifferentialCase = "AsyncExt.ConfigureAwaitFalse")]
    [Jazor(Op.Compile, "instance System.Runtime.CompilerServices.ConfiguredValueTaskAwaitable System.Threading.Tasks.ValueTask::ConfigureAwait(bool)",
        nameof(RuntimeOp.TaskConfigureAwait), DifferentialCase = "AsyncExt.ConfigureValueTask")]
    [Jazor(Op.Compile, "instance System.Runtime.CompilerServices.ConfiguredValueTaskAwaitable<TResult> System.Threading.Tasks.ValueTask<TResult>::ConfigureAwait(bool)",
        nameof(RuntimeOp.TaskConfigureAwait), DifferentialCase = "AsyncExt.ConfigureValueTask")]
    public static object? ConfigureAwait(object? task, bool continueOnCapturedContext) => EnsureNotNull(Deref(task));

    [RuntimeIntrinsic(RuntimeOp.ValueTaskWrap)]
    [Jazor(Op.Compile, "instance void System.Threading.Tasks.ValueTask<TResult>::.ctor(System.Threading.Tasks.Task<TResult>)",
        nameof(RuntimeOp.ValueTaskWrap), DifferentialCase = "AsyncExt.ValueTaskFromTask")]
    [Jazor(Op.Compile, "instance void System.Threading.Tasks.ValueTask::.ctor(System.Threading.Tasks.Task)",
        nameof(RuntimeOp.ValueTaskWrap), DifferentialCase = "AsyncExt.ConfigureValueTask")]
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
