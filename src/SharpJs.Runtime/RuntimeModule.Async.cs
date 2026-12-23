using SharpJs.Web;

namespace SharpJs.Runtime;

public static partial class RuntimeModule
{
    [ESName("__sjs_taskNew")]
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

    [ESName("__sjs_taskResolve")]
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

    [ESName("__sjs_taskReject")]
    public static object? RejectTask(object? task, object? error)
    {
        var t = EnsureNotNull(task);
        if (JsRuntime.Truthy(JsRuntime.Get(t, "$settled"))) return JsRuntime.Undefined();
        JsRuntime.SetBoolean(t, "$settled", true);
        JsRuntime.Set(t, "$status", "rejected");
        JsRuntime.Set(t, "$error", error);
        JsRuntime.Invoke1(JsRuntime.Get(t, "$reject"), error);
        return JsRuntime.Undefined();
    }

    [ESName("__sjs_taskCompleted")]
    public static object? CreateCompletedTask()
    {
        var task = CreateTask();
        ResolveTask(task, JsRuntime.Undefined());
        return task;
    }

    [ESName("__sjs_taskFromResult")]
    public static object? TaskFromResult(object? value)
    {
        var task = CreateTask();
        ResolveTask(task, value);
        return task;
    }

    [ESName("__sjs_taskDelay")]
    public static object? DelayTask(int milliseconds)
    {
        var task = CreateTask();
        var resolve = new Func<object?, object?, object?>(ResolveTask);
        JsRuntime.SetTimeout(JsRuntime.BindReceiver(resolve, task), milliseconds < 0 ? 0 : milliseconds);
        return task;
    }

    [ESName("__sjs_yield")]
    public static object? Yield()
    {
        var value = JsRuntime.NewObject();
        JsRuntime.SetBoolean(value, "$isYield", true);
        return value;
    }

    [ESName("__sjs_asyncCreate")]
    public static object? CreateAsyncBuilder()
    {
        var builder = JsRuntime.NewObject();
        JsRuntime.Set(builder, "$task", CreateTask());
        return builder;
    }

    [ESName("__sjs_asyncStart")]
    public static object? StartAsyncBuilder(object? builder, object? stateMachine)
    {
        var sm = EnsureNotNull(Deref(stateMachine));
        JsRuntime.InvokeMethod0(sm, "MoveNext__");
        return JsRuntime.Undefined();
    }

    [ESName("__sjs_asyncGetTask")]
    public static object? GetAsyncTask(object? builder)
    {
        var b = EnsureNotNull(Deref(builder));
        return JsRuntime.Get(b, "$task");
    }

    [ESName("__sjs_asyncSetResult")]
    public static object? SetAsyncResult(object? builder, object? value)
    {
        var b = EnsureNotNull(Deref(builder));
        ResolveTask(JsRuntime.Get(b, "$task"), value);
        return JsRuntime.Undefined();
    }

    [ESName("__sjs_asyncSetException")]
    public static object? SetAsyncException(object? builder, object? error)
    {
        var b = EnsureNotNull(Deref(builder));
        RejectTask(JsRuntime.Get(b, "$task"), error);
        return JsRuntime.Undefined();
    }

    [ESName("__sjs_asyncAwait")]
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

    [ESName("__sjs_getAwaiter")]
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

    [ESName("__sjs_awaiterIsCompleted")]
    public static bool IsAwaiterCompleted(object? awaiter)
    {
        var a = EnsureNotNull(Deref(awaiter));
        if (JsRuntime.Truthy(JsRuntime.Get(a, "$isYield"))) return false;
        var task = EnsureNotNull(JsRuntime.Get(a, "$task"));
        return !SharpJs.Web.String.Equal(JsRuntime.GetText(task, "$status"), "pending");
    }

    [ESName("__sjs_awaiterGetResult")]
    public static object? GetAwaiterResult(object? awaiter)
    {
        var a = EnsureNotNull(Deref(awaiter));
        if (JsRuntime.Truthy(JsRuntime.Get(a, "$isYield"))) return JsRuntime.Undefined();
        var task = EnsureNotNull(JsRuntime.Get(a, "$task"));
        var status = JsRuntime.GetText(task, "$status");
        if (SharpJs.Web.String.Equal(status, "rejected"))
            throw JsRuntime.AsException(JsRuntime.Get(task, "$error"));
        if (SharpJs.Web.String.Equal(status, "fulfilled"))
            return JsRuntime.Get(task, "$result");
        ThrowException("System.InvalidOperationException", "Task is not yet completed (blocking-over-async is not supported).", null);
        return JsRuntime.Undefined();
    }

    [ESName("__sjs_taskWhenAll")]
    public static object? WhenAll(object? tasks)
    {
        var list = EnsureNotNull(tasks);
        var task = CreateTask();
        ForwardPromise(JsRuntime.PromiseAll(list), task);
        return task;
    }

    [ESName("__sjs_configureAwait")]
    public static object? ConfigureAwait(object? task, bool continueOnCapturedContext) => task;

    [ESName("__sjs_valueTaskWrap")]
    public static object? WrapValueTask(object? value)
    {
        if (JsRuntime.IsNullish(value)) return TaskFromResult(value);
        var status = JsRuntime.Get(value, "$status");
        return SharpJs.Web.String.Equal(JsRuntime.TypeOf(status), "string")
            ? value : TaskFromResult(value);
    }

    private static object? Awaiter(object? task)
    {
        var awaiter = JsRuntime.NewObject();
        JsRuntime.Set(awaiter, "$task", task);
        return awaiter;
    }
}
