using SharpJs.Web;

namespace SharpJs.Runtime;

[ESBindingType("System.Runtime.ExceptionServices.ExceptionDispatchInfo")]
[ESBindingType("System.Threading.CancellationToken")]
[ESBindingType("System.Threading.Tasks.Task")]
[ESBindingType("System.Runtime.CompilerServices.AsyncTaskMethodBuilder")]
[ESBindingType("System.Runtime.CompilerServices.AsyncValueTaskMethodBuilder")]
[ESBindingType("System.Runtime.CompilerServices.TaskAwaiter")]
[ESBindingType("System.Runtime.CompilerServices.ValueTaskAwaiter")]
[ESBindingType("System.Runtime.CompilerServices.ConfiguredTaskAwaitable")]
[ESBindingType("System.Runtime.CompilerServices.ConfiguredTaskAwaitable/ConfiguredTaskAwaiter")]
[ESBindingType("System.Runtime.CompilerServices.ConfiguredTaskAwaitable`1/ConfiguredTaskAwaiter")]
[ESBindingType("System.Runtime.CompilerServices.ConfiguredValueTaskAwaitable")]
[ESBindingType("System.Runtime.CompilerServices.ConfiguredValueTaskAwaitable/ConfiguredValueTaskAwaiter")]
[ESBindingType("System.Runtime.CompilerServices.ConfiguredValueTaskAwaitable`1/ConfiguredValueTaskAwaiter")]
[ESBindingType("System.Runtime.CompilerServices.YieldAwaitable")]
[ESBindingType("System.Runtime.CompilerServices.YieldAwaitable/YieldAwaiter")]
[ESBindingType("System.Runtime.CompilerServices.IAsyncStateMachine")]
public static partial class RuntimeModule
{
    [RuntimeIntrinsic(RuntimeOp.ExceptionCapture,
        Binds = "System.Runtime.ExceptionServices.ExceptionDispatchInfo System.Runtime.ExceptionServices.ExceptionDispatchInfo::Capture(System.Exception)",
        DifferentialCase = "Exceptions.DispatchIdentity")]
    public static object ExceptionCapture(object? source)
    {
        if (JsRuntime.IsNullish(source)) throw new ArgumentNullException("source");
        var dispatch = JsRuntime.NewObject();
        JsRuntime.Set(dispatch, "$source", source);
        return dispatch;
    }

    [RuntimeIntrinsic(RuntimeOp.ExceptionDispatchThrow,
        Binds = "instance void System.Runtime.ExceptionServices.ExceptionDispatchInfo::Throw()",
        DifferentialCase = "Exceptions.DispatchIdentity")]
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

    [RuntimeIntrinsic(RuntimeOp.TaskIsCompleted, Binds = "instance bool System.Threading.Tasks.Task::get_IsCompleted()",
        DifferentialCase = "AsyncExt.TaskStates")]
    public static bool TaskIsCompleted(object? task) => JsRuntime.GetBoolean(EnsureNotNull(task), "$settled");

    [RuntimeIntrinsic(RuntimeOp.TaskIsCanceled, Binds = "instance bool System.Threading.Tasks.Task::get_IsCanceled()",
        DifferentialCase = "AsyncExt.TaskStates")]
    public static bool TaskIsCanceled(object? task) => SharpJs.Web.String.Equal(JsRuntime.GetText(EnsureNotNull(task), "$status"), "canceled");

    [RuntimeIntrinsic(RuntimeOp.TaskIsFaulted, Binds = "instance bool System.Threading.Tasks.Task::get_IsFaulted()",
        DifferentialCase = "AsyncExt.TaskStates")]
    public static bool TaskIsFaulted(object? task) => SharpJs.Web.String.Equal(JsRuntime.GetText(EnsureNotNull(task), "$status"), "rejected");

    [RuntimeIntrinsic(RuntimeOp.TaskIsCompletedSuccessfully, Binds = "instance bool System.Threading.Tasks.Task::get_IsCompletedSuccessfully()",
        DifferentialCase = "AsyncExt.TaskStates")]
    public static bool TaskSucceeded(object? task) => SharpJs.Web.String.Equal(JsRuntime.GetText(EnsureNotNull(task), "$status"), "fulfilled");

    [RuntimeIntrinsic(RuntimeOp.TaskCompleted, Binds = "System.Threading.Tasks.Task System.Threading.Tasks.Task::get_CompletedTask()",
        DifferentialCase = "AsyncCases.VoidCompleted")]
    [RuntimeIntrinsic(RuntimeOp.TaskCompleted, Binds = "System.Threading.Tasks.ValueTask System.Threading.Tasks.ValueTask::get_CompletedTask()",
        DifferentialCase = "AsyncCases.ValueTaskCompleted")]
    [RuntimeIntrinsic(RuntimeOp.TaskCompleted, DefaultValueFor = "System.Threading.Tasks.ValueTask")]
    public static object? CreateCompletedTask()
    {
        var task = CreateTask();
        ResolveTask(task, JsRuntime.Undefined());
        return task;
    }

    [RuntimeIntrinsic(RuntimeOp.TaskFromResult, Binds = "generic<1> System.Threading.Tasks.Task<TResult> System.Threading.Tasks.Task::FromResult(TResult)",
        DifferentialCase = "AsyncCases.SyncCompleted")]
    [RuntimeIntrinsic(RuntimeOp.TaskFromResult, Binds = "generic<1> System.Threading.Tasks.ValueTask<TResult> System.Threading.Tasks.ValueTask::FromResult(TResult)",
        DifferentialCase = "AsyncExt.ConfigureValueTask")]
    [RuntimeIntrinsic(RuntimeOp.TaskFromResult, DefaultValueFor = "System.Threading.Tasks.ValueTask`1", DefaultArgumentIndex = 0,
        Binds = "instance void System.Threading.Tasks.ValueTask<TResult>::.ctor(TResult)",
        DifferentialCase = "AsyncExt.ValueTaskSync")]
    public static object? TaskFromResult(object? value)
    {
        var task = CreateTask();
        ResolveTask(task, value);
        return task;
    }

    [RuntimeIntrinsic(RuntimeOp.TaskDelay, Binds = "System.Threading.Tasks.Task System.Threading.Tasks.Task::Delay(int32)",
        DifferentialCase = "AsyncCases.DelayAndResume")]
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

    [RuntimeIntrinsic(RuntimeOp.TaskYield, Binds = "System.Runtime.CompilerServices.YieldAwaitable System.Threading.Tasks.Task::Yield()",
        DifferentialCase = "AsyncCases.YieldAndResume")]
    public static object? Yield()
    {
        var value = JsRuntime.NewObject();
        JsRuntime.SetBoolean(value, "$isYield", true);
        return value;
    }

    [RuntimeIntrinsic(RuntimeOp.AsyncBuilderCreate, Binds = "System.Runtime.CompilerServices.AsyncTaskMethodBuilder System.Runtime.CompilerServices.AsyncTaskMethodBuilder::Create()",
        DifferentialCase = "AsyncCases.VoidCompleted")]
    [RuntimeIntrinsic(RuntimeOp.AsyncBuilderCreate, Binds = "System.Runtime.CompilerServices.AsyncTaskMethodBuilder<TResult> System.Runtime.CompilerServices.AsyncTaskMethodBuilder<TResult>::Create()",
        DifferentialCase = "AsyncCases.YieldAndResume")]
    [RuntimeIntrinsic(RuntimeOp.AsyncBuilderCreate, Binds = "System.Runtime.CompilerServices.AsyncValueTaskMethodBuilder System.Runtime.CompilerServices.AsyncValueTaskMethodBuilder::Create()",
        DifferentialCase = "AsyncExt.ValueTaskVoid")]
    [RuntimeIntrinsic(RuntimeOp.AsyncBuilderCreate, Binds = "System.Runtime.CompilerServices.AsyncValueTaskMethodBuilder<TResult> System.Runtime.CompilerServices.AsyncValueTaskMethodBuilder<TResult>::Create()",
        DifferentialCase = "AsyncExt.ValueTaskYield")]
    public static object? CreateAsyncBuilder()
    {
        var builder = JsRuntime.NewObject();
        JsRuntime.Set(builder, "$task", CreateTask());
        return builder;
    }

    [RuntimeIntrinsic(RuntimeOp.AsyncBuilderStart, Binds = "generic<1> instance void System.Runtime.CompilerServices.AsyncTaskMethodBuilder::Start(TStateMachine&)",
        DifferentialCase = "AsyncCases.VoidCompleted")]
    [RuntimeIntrinsic(RuntimeOp.AsyncBuilderStart, Binds = "generic<1> instance void System.Runtime.CompilerServices.AsyncTaskMethodBuilder<TResult>::Start(TStateMachine&)",
        DifferentialCase = "AsyncCases.YieldAndResume")]
    [RuntimeIntrinsic(RuntimeOp.AsyncBuilderStart, Binds = "generic<1> instance void System.Runtime.CompilerServices.AsyncValueTaskMethodBuilder::Start(TStateMachine&)",
        DifferentialCase = "AsyncExt.ValueTaskVoid")]
    [RuntimeIntrinsic(RuntimeOp.AsyncBuilderStart, Binds = "generic<1> instance void System.Runtime.CompilerServices.AsyncValueTaskMethodBuilder<TResult>::Start(TStateMachine&)",
        DifferentialCase = "AsyncExt.ValueTaskYield")]
    public static object? StartAsyncBuilder(object? builder, object? stateMachine)
    {
        var sm = EnsureNotNull(Deref(stateMachine));
        JsRuntime.InvokeMethod0(sm, "MoveNext__");
        return JsRuntime.Undefined();
    }

    [RuntimeIntrinsic(RuntimeOp.AsyncBuilderTask, Binds = "instance System.Threading.Tasks.Task System.Runtime.CompilerServices.AsyncTaskMethodBuilder::get_Task()",
        DifferentialCase = "AsyncCases.VoidCompleted")]
    [RuntimeIntrinsic(RuntimeOp.AsyncBuilderTask, Binds = "instance System.Threading.Tasks.Task<TResult> System.Runtime.CompilerServices.AsyncTaskMethodBuilder<TResult>::get_Task()",
        DifferentialCase = "AsyncCases.YieldAndResume")]
    [RuntimeIntrinsic(RuntimeOp.AsyncBuilderTask, Binds = "instance System.Threading.Tasks.ValueTask System.Runtime.CompilerServices.AsyncValueTaskMethodBuilder::get_Task()",
        DifferentialCase = "AsyncExt.ValueTaskVoid")]
    [RuntimeIntrinsic(RuntimeOp.AsyncBuilderTask, Binds = "instance System.Threading.Tasks.ValueTask<TResult> System.Runtime.CompilerServices.AsyncValueTaskMethodBuilder<TResult>::get_Task()",
        DifferentialCase = "AsyncExt.ValueTaskYield")]
    public static object? GetAsyncTask(object? builder)
    {
        var b = EnsureNotNull(Deref(builder));
        return JsRuntime.Get(b, "$task");
    }

    [RuntimeIntrinsic(RuntimeOp.AsyncBuilderSetResult, Binds = "instance void System.Runtime.CompilerServices.AsyncTaskMethodBuilder::SetResult()",
        DifferentialCase = "AsyncCases.VoidCompleted")]
    [RuntimeIntrinsic(RuntimeOp.AsyncBuilderSetResult, Binds = "instance void System.Runtime.CompilerServices.AsyncTaskMethodBuilder<TResult>::SetResult(TResult)",
        DifferentialCase = "AsyncCases.YieldAndResume")]
    [RuntimeIntrinsic(RuntimeOp.AsyncBuilderSetResult, Binds = "instance void System.Runtime.CompilerServices.AsyncValueTaskMethodBuilder::SetResult()",
        DifferentialCase = "AsyncExt.ValueTaskVoid")]
    [RuntimeIntrinsic(RuntimeOp.AsyncBuilderSetResult, Binds = "instance void System.Runtime.CompilerServices.AsyncValueTaskMethodBuilder<TResult>::SetResult(TResult)",
        DifferentialCase = "AsyncExt.ValueTaskYield")]
    public static object? SetAsyncResult(object? builder, object? value)
    {
        var b = EnsureNotNull(Deref(builder));
        ResolveTask(JsRuntime.Get(b, "$task"), value);
        return JsRuntime.Undefined();
    }

    [RuntimeIntrinsic(RuntimeOp.AsyncBuilderSetException, Binds = "instance void System.Runtime.CompilerServices.AsyncTaskMethodBuilder::SetException(System.Exception)",
        DifferentialCase = "AsyncCases.TryCatchAcrossAwait")]
    [RuntimeIntrinsic(RuntimeOp.AsyncBuilderSetException, Binds = "instance void System.Runtime.CompilerServices.AsyncTaskMethodBuilder<TResult>::SetException(System.Exception)",
        DifferentialCase = "AsyncCases.UnhandledAsyncThrows")]
    [RuntimeIntrinsic(RuntimeOp.AsyncBuilderSetException, Binds = "instance void System.Runtime.CompilerServices.AsyncValueTaskMethodBuilder::SetException(System.Exception)",
        DifferentialCase = "AsyncExt.FailVoidValueTask")]
    [RuntimeIntrinsic(RuntimeOp.AsyncBuilderSetException, Binds = "instance void System.Runtime.CompilerServices.AsyncValueTaskMethodBuilder<TResult>::SetException(System.Exception)",
        DifferentialCase = "AsyncExt.FailValueTask")]
    public static object? SetAsyncException(object? builder, object? error)
    {
        var b = EnsureNotNull(Deref(builder));
        FailTask(JsRuntime.Get(b, "$task"), error, IsInstance(error, "System.OperationCanceledException") is not null);
        return JsRuntime.Undefined();
    }

    [RuntimeIntrinsic(RuntimeOp.AsyncBuilderSetStateMachine, Binds = "instance void System.Runtime.CompilerServices.AsyncTaskMethodBuilder::SetStateMachine(System.Runtime.CompilerServices.IAsyncStateMachine)",
        DifferentialCase = "TaskProbes.ManualResume")]
    [RuntimeIntrinsic(RuntimeOp.AsyncBuilderSetStateMachine, Binds = "instance void System.Runtime.CompilerServices.AsyncTaskMethodBuilder<TResult>::SetStateMachine(System.Runtime.CompilerServices.IAsyncStateMachine)",
        DifferentialCase = "TaskProbes.ManualResume")]
    [RuntimeIntrinsic(RuntimeOp.AsyncBuilderSetStateMachine, Binds = "instance void System.Runtime.CompilerServices.AsyncValueTaskMethodBuilder::SetStateMachine(System.Runtime.CompilerServices.IAsyncStateMachine)",
        DifferentialCase = "TaskProbes.ManualResume")]
    [RuntimeIntrinsic(RuntimeOp.AsyncBuilderSetStateMachine, Binds = "instance void System.Runtime.CompilerServices.AsyncValueTaskMethodBuilder<TResult>::SetStateMachine(System.Runtime.CompilerServices.IAsyncStateMachine)",
        DifferentialCase = "TaskProbes.ManualResume")]
    public static void SetAsyncStateMachine(object? builder, object? stateMachine)
    {
        // JS continuations capture the state machine directly and need no boxed copy.
        if (JsRuntime.IsNullish(stateMachine)) throw new ArgumentNullException("stateMachine");
    }

    [RuntimeIntrinsic(RuntimeOp.AsyncBuilderAwait, Binds = "generic<2> instance void System.Runtime.CompilerServices.AsyncTaskMethodBuilder::AwaitOnCompleted(TAwaiter&, TStateMachine&)",
        DifferentialCase = "TaskProbes.ManualResume")]
    [RuntimeIntrinsic(RuntimeOp.AsyncBuilderAwait, Binds = "generic<2> instance void System.Runtime.CompilerServices.AsyncTaskMethodBuilder<TResult>::AwaitOnCompleted(TAwaiter&, TStateMachine&)",
        DifferentialCase = "TaskProbes.ManualResume")]
    [RuntimeIntrinsic(RuntimeOp.AsyncBuilderAwait, Binds = "generic<2> instance void System.Runtime.CompilerServices.AsyncValueTaskMethodBuilder::AwaitOnCompleted(TAwaiter&, TStateMachine&)",
        DifferentialCase = "TaskProbes.ManualResume")]
    [RuntimeIntrinsic(RuntimeOp.AsyncBuilderAwait, Binds = "generic<2> instance void System.Runtime.CompilerServices.AsyncValueTaskMethodBuilder<TResult>::AwaitOnCompleted(TAwaiter&, TStateMachine&)",
        DifferentialCase = "TaskProbes.ManualResume")]
    [RuntimeIntrinsic(RuntimeOp.AsyncBuilderAwait, Binds = "generic<2> instance void System.Runtime.CompilerServices.AsyncTaskMethodBuilder::AwaitUnsafeOnCompleted(TAwaiter&, TStateMachine&)",
        DifferentialCase = "AsyncCases.VoidCompleted")]
    [RuntimeIntrinsic(RuntimeOp.AsyncBuilderAwait, Binds = "generic<2> instance void System.Runtime.CompilerServices.AsyncTaskMethodBuilder<TResult>::AwaitUnsafeOnCompleted(TAwaiter&, TStateMachine&)",
        DifferentialCase = "AsyncCases.YieldAndResume")]
    [RuntimeIntrinsic(RuntimeOp.AsyncBuilderAwait, Binds = "generic<2> instance void System.Runtime.CompilerServices.AsyncValueTaskMethodBuilder::AwaitUnsafeOnCompleted(TAwaiter&, TStateMachine&)",
        DifferentialCase = "AsyncExt.ValueTaskVoid")]
    [RuntimeIntrinsic(RuntimeOp.AsyncBuilderAwait, Binds = "generic<2> instance void System.Runtime.CompilerServices.AsyncValueTaskMethodBuilder<TResult>::AwaitUnsafeOnCompleted(TAwaiter&, TStateMachine&)",
        DifferentialCase = "AsyncExt.ValueTaskYield")]
    public static object? AwaitAsync(object? builder, object? awaiter, object? stateMachine)
    {
        var aw = EnsureNotNull(Deref(awaiter));
        var sm = EnsureNotNull(Deref(stateMachine));
        var resume = JsRuntime.BindReceiver(new Action<object?>(ResumeStateMachine), sm);
        if (JsRuntime.Truthy(JsRuntime.Get(aw, "$isYield")))
        {
            JsRuntime.QueueMicrotask(resume);
            return JsRuntime.Undefined();
        }

        JsRuntime.PromiseThen(JsRuntime.PromiseResolve(JsRuntime.Get(aw, "$task")), resume, resume);
        return JsRuntime.Undefined();
    }

    private static void ResumeStateMachine(object? sm) => JsRuntime.InvokeMethod0(sm, "MoveNext__");

    [RuntimeIntrinsic(RuntimeOp.TaskGetAwaiter, Binds = "instance System.Runtime.CompilerServices.TaskAwaiter System.Threading.Tasks.Task::GetAwaiter()",
        DifferentialCase = "AsyncCases.DelayAndResume")]
    [RuntimeIntrinsic(RuntimeOp.TaskGetAwaiter, Binds = "instance System.Runtime.CompilerServices.ConfiguredTaskAwaitable/ConfiguredTaskAwaiter System.Runtime.CompilerServices.ConfiguredTaskAwaitable::GetAwaiter()",
        DifferentialCase = "AsyncExt.ConfigureAwaitFalse")]
    [RuntimeIntrinsic(RuntimeOp.TaskGetAwaiter, Binds = "instance System.Runtime.CompilerServices.TaskAwaiter<TResult> System.Threading.Tasks.Task<TResult>::GetAwaiter()",
        DifferentialCase = "AsyncCases.SyncCompleted")]
    [RuntimeIntrinsic(RuntimeOp.TaskGetAwaiter, Binds = "instance System.Runtime.CompilerServices.ConfiguredTaskAwaitable`1/ConfiguredTaskAwaiter<TResult> System.Runtime.CompilerServices.ConfiguredTaskAwaitable<TResult>::GetAwaiter()",
        DifferentialCase = "AsyncExt.ConfigureAwaitFalse")]
    [RuntimeIntrinsic(RuntimeOp.TaskGetAwaiter, Binds = "instance System.Runtime.CompilerServices.ValueTaskAwaiter System.Threading.Tasks.ValueTask::GetAwaiter()",
        DifferentialCase = "AsyncCases.ValueTaskCompleted")]
    [RuntimeIntrinsic(RuntimeOp.TaskGetAwaiter, Binds = "instance System.Runtime.CompilerServices.ConfiguredValueTaskAwaitable/ConfiguredValueTaskAwaiter System.Runtime.CompilerServices.ConfiguredValueTaskAwaitable::GetAwaiter()",
        DifferentialCase = "AsyncExt.ConfigureValueTask")]
    [RuntimeIntrinsic(RuntimeOp.TaskGetAwaiter, Binds = "instance System.Runtime.CompilerServices.ValueTaskAwaiter<TResult> System.Threading.Tasks.ValueTask<TResult>::GetAwaiter()",
        DifferentialCase = "AsyncExt.ValueTaskSync")]
    [RuntimeIntrinsic(RuntimeOp.TaskGetAwaiter, Binds = "instance System.Runtime.CompilerServices.ConfiguredValueTaskAwaitable`1/ConfiguredValueTaskAwaiter<TResult> System.Runtime.CompilerServices.ConfiguredValueTaskAwaitable<TResult>::GetAwaiter()",
        DifferentialCase = "AsyncExt.ConfigureValueTask")]
    [RuntimeIntrinsic(RuntimeOp.TaskGetAwaiter, Binds = "instance System.Runtime.CompilerServices.YieldAwaitable/YieldAwaiter System.Runtime.CompilerServices.YieldAwaitable::GetAwaiter()",
        DifferentialCase = "AsyncCases.YieldAndResume")]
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

    [RuntimeIntrinsic(RuntimeOp.AwaiterIsCompleted, Binds = "instance bool System.Runtime.CompilerServices.TaskAwaiter::get_IsCompleted()",
        DifferentialCase = "AsyncCases.DelayAndResume")]
    [RuntimeIntrinsic(RuntimeOp.AwaiterIsCompleted, Binds = "instance bool System.Runtime.CompilerServices.ConfiguredTaskAwaitable/ConfiguredTaskAwaiter::get_IsCompleted()",
        DifferentialCase = "AsyncExt.ConfigureAwaitFalse")]
    [RuntimeIntrinsic(RuntimeOp.AwaiterIsCompleted, Binds = "instance bool System.Runtime.CompilerServices.TaskAwaiter<TResult>::get_IsCompleted()",
        DifferentialCase = "AsyncCases.SyncCompleted")]
    [RuntimeIntrinsic(RuntimeOp.AwaiterIsCompleted, Binds = "instance bool System.Runtime.CompilerServices.ConfiguredTaskAwaitable`1/ConfiguredTaskAwaiter<TResult>::get_IsCompleted()",
        DifferentialCase = "AsyncExt.ConfigureAwaitFalse")]
    [RuntimeIntrinsic(RuntimeOp.AwaiterIsCompleted, Binds = "instance bool System.Runtime.CompilerServices.ValueTaskAwaiter::get_IsCompleted()",
        DifferentialCase = "AsyncCases.ValueTaskCompleted")]
    [RuntimeIntrinsic(RuntimeOp.AwaiterIsCompleted, Binds = "instance bool System.Runtime.CompilerServices.ConfiguredValueTaskAwaitable/ConfiguredValueTaskAwaiter::get_IsCompleted()",
        DifferentialCase = "AsyncExt.ConfigureValueTask")]
    [RuntimeIntrinsic(RuntimeOp.AwaiterIsCompleted, Binds = "instance bool System.Runtime.CompilerServices.ValueTaskAwaiter<TResult>::get_IsCompleted()",
        DifferentialCase = "AsyncExt.ValueTaskSync")]
    [RuntimeIntrinsic(RuntimeOp.AwaiterIsCompleted, Binds = "instance bool System.Runtime.CompilerServices.ConfiguredValueTaskAwaitable`1/ConfiguredValueTaskAwaiter<TResult>::get_IsCompleted()",
        DifferentialCase = "AsyncExt.ConfigureValueTask")]
    [RuntimeIntrinsic(RuntimeOp.AwaiterIsCompleted, Binds = "instance bool System.Runtime.CompilerServices.YieldAwaitable/YieldAwaiter::get_IsCompleted()",
        DifferentialCase = "AsyncCases.YieldAndResume")]
    public static bool IsAwaiterCompleted(object? awaiter)
    {
        var a = EnsureNotNull(Deref(awaiter));
        if (JsRuntime.Truthy(JsRuntime.Get(a, "$isYield"))) return false;
        var task = EnsureNotNull(JsRuntime.Get(a, "$task"));
        return !SharpJs.Web.String.Equal(JsRuntime.GetText(task, "$status"), "pending");
    }

    [RuntimeIntrinsic(RuntimeOp.AwaiterGetResult, Binds = "instance void System.Runtime.CompilerServices.TaskAwaiter::GetResult()",
        DifferentialCase = "AsyncCases.DelayAndResume")]
    [RuntimeIntrinsic(RuntimeOp.AwaiterGetResult, Binds = "instance void System.Runtime.CompilerServices.ConfiguredTaskAwaitable/ConfiguredTaskAwaiter::GetResult()",
        DifferentialCase = "AsyncExt.ConfigureAwaitFalse")]
    [RuntimeIntrinsic(RuntimeOp.AwaiterGetResult, Binds = "instance TResult System.Runtime.CompilerServices.TaskAwaiter<TResult>::GetResult()",
        DifferentialCase = "AsyncCases.SyncCompleted")]
    [RuntimeIntrinsic(RuntimeOp.AwaiterGetResult, Binds = "instance TResult System.Runtime.CompilerServices.ConfiguredTaskAwaitable`1/ConfiguredTaskAwaiter<TResult>::GetResult()",
        DifferentialCase = "AsyncExt.ConfigureAwaitFalse")]
    [RuntimeIntrinsic(RuntimeOp.AwaiterGetResult, Binds = "instance void System.Runtime.CompilerServices.ValueTaskAwaiter::GetResult()",
        DifferentialCase = "AsyncCases.ValueTaskCompleted")]
    [RuntimeIntrinsic(RuntimeOp.AwaiterGetResult, Binds = "instance void System.Runtime.CompilerServices.ConfiguredValueTaskAwaitable/ConfiguredValueTaskAwaiter::GetResult()",
        DifferentialCase = "AsyncExt.ConfigureValueTask")]
    [RuntimeIntrinsic(RuntimeOp.AwaiterGetResult, Binds = "instance TResult System.Runtime.CompilerServices.ValueTaskAwaiter<TResult>::GetResult()",
        DifferentialCase = "AsyncExt.ValueTaskSync")]
    [RuntimeIntrinsic(RuntimeOp.AwaiterGetResult, Binds = "instance TResult System.Runtime.CompilerServices.ConfiguredValueTaskAwaitable`1/ConfiguredValueTaskAwaiter<TResult>::GetResult()",
        DifferentialCase = "AsyncExt.ConfigureValueTask")]
    [RuntimeIntrinsic(RuntimeOp.AwaiterGetResult, Binds = "instance void System.Runtime.CompilerServices.YieldAwaitable/YieldAwaiter::GetResult()",
        DifferentialCase = "AsyncCases.YieldAndResume")]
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

    [RuntimeIntrinsic(RuntimeOp.TaskWhenAll, Binds = "System.Threading.Tasks.Task System.Threading.Tasks.Task::WhenAll(System.Threading.Tasks.Task[])",
        DifferentialCase = "AsyncExt.WhenAllVoidTasks")]
    [RuntimeIntrinsic(RuntimeOp.TaskWhenAll, Binds = "generic<1> System.Threading.Tasks.Task<TResult[]> System.Threading.Tasks.Task::WhenAll(System.Threading.Tasks.Task<TResult>[])",
        DifferentialCase = "AsyncExt.WhenAllSum")]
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

    [RuntimeIntrinsic(RuntimeOp.TaskConfigureAwait, Binds = "instance System.Runtime.CompilerServices.ConfiguredTaskAwaitable System.Threading.Tasks.Task::ConfigureAwait(bool)",
        DifferentialCase = "AsyncExt.ConfigureAwaitFalse")]
    [RuntimeIntrinsic(RuntimeOp.TaskConfigureAwait, Binds = "instance System.Runtime.CompilerServices.ConfiguredTaskAwaitable<TResult> System.Threading.Tasks.Task<TResult>::ConfigureAwait(bool)",
        DifferentialCase = "AsyncExt.ConfigureAwaitFalse")]
    [RuntimeIntrinsic(RuntimeOp.TaskConfigureAwait, Binds = "instance System.Runtime.CompilerServices.ConfiguredValueTaskAwaitable System.Threading.Tasks.ValueTask::ConfigureAwait(bool)",
        DifferentialCase = "AsyncExt.ConfigureValueTask")]
    [RuntimeIntrinsic(RuntimeOp.TaskConfigureAwait, Binds = "instance System.Runtime.CompilerServices.ConfiguredValueTaskAwaitable<TResult> System.Threading.Tasks.ValueTask<TResult>::ConfigureAwait(bool)",
        DifferentialCase = "AsyncExt.ConfigureValueTask")]
    public static object? ConfigureAwait(object? task, bool continueOnCapturedContext) => EnsureNotNull(Deref(task));

    [RuntimeIntrinsic(RuntimeOp.ValueTaskWrap, Binds = "instance void System.Threading.Tasks.ValueTask<TResult>::.ctor(System.Threading.Tasks.Task<TResult>)",
        DifferentialCase = "AsyncExt.ValueTaskFromTask")]
    [RuntimeIntrinsic(RuntimeOp.ValueTaskWrap, Binds = "instance void System.Threading.Tasks.ValueTask::.ctor(System.Threading.Tasks.Task)",
        DifferentialCase = "AsyncExt.ConfigureValueTask")]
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
