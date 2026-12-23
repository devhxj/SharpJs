using SharpJs.Web;

namespace SharpJs.Runtime.Core;

public static partial class RuntimeModule
{
    public static object __sjs_taskNew()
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
        var resolve = new Func<object?, object?, object?>(__sjs_taskResolve);
        var reject = new Func<object?, object?, object?>(__sjs_taskReject);
        JsRuntime.PromiseThen(promise, JsRuntime.BindReceiver(resolve, task), JsRuntime.BindReceiver(reject, task));
    }

    public static object? __sjs_taskResolve(object? task, object? value)
    {
        var t = __sjs_nullCheck(task);
        if (JsRuntime.Truthy(JsRuntime.Get(t, "$settled"))) return JsRuntime.Undefined();
        JsRuntime.SetBoolean(t, "$settled", true);
        JsRuntime.Set(t, "$status", "fulfilled");
        JsRuntime.Set(t, "$result", value);
        JsRuntime.Invoke1(JsRuntime.Get(t, "$resolve"), value);
        return JsRuntime.Undefined();
    }

    public static object? __sjs_taskReject(object? task, object? error)
    {
        var t = __sjs_nullCheck(task);
        if (JsRuntime.Truthy(JsRuntime.Get(t, "$settled"))) return JsRuntime.Undefined();
        JsRuntime.SetBoolean(t, "$settled", true);
        JsRuntime.Set(t, "$status", "rejected");
        JsRuntime.Set(t, "$error", error);
        JsRuntime.Invoke1(JsRuntime.Get(t, "$reject"), error);
        return JsRuntime.Undefined();
    }

    public static object? __sjs_taskCompleted()
    {
        var task = __sjs_taskNew();
        __sjs_taskResolve(task, JsRuntime.Undefined());
        return task;
    }

    public static object? __sjs_taskFromResult(object? value)
    {
        var task = __sjs_taskNew();
        __sjs_taskResolve(task, value);
        return task;
    }

    public static object? __sjs_taskDelay(int milliseconds)
    {
        var task = __sjs_taskNew();
        var resolve = new Func<object?, object?, object?>(__sjs_taskResolve);
        JsRuntime.SetTimeout(JsRuntime.BindReceiver(resolve, task), milliseconds < 0 ? 0 : milliseconds);
        return task;
    }

    public static object? __sjs_yield()
    {
        var value = JsRuntime.NewObject();
        JsRuntime.SetBoolean(value, "$isYield", true);
        return value;
    }

    public static object? __sjs_asyncCreate()
    {
        var builder = JsRuntime.NewObject();
        JsRuntime.Set(builder, "$task", __sjs_taskNew());
        return builder;
    }

    public static object? __sjs_asyncStart(object? builder, object? stateMachine)
    {
        var sm = __sjs_nullCheck(Deref(stateMachine));
        JsRuntime.InvokeMethod0(sm, "MoveNext__");
        return JsRuntime.Undefined();
    }

    public static object? __sjs_asyncGetTask(object? builder)
    {
        var b = __sjs_nullCheck(Deref(builder));
        return JsRuntime.Get(b, "$task");
    }

    public static object? __sjs_asyncSetResult(object? builder, object? value)
    {
        var b = __sjs_nullCheck(Deref(builder));
        __sjs_taskResolve(JsRuntime.Get(b, "$task"), value);
        return JsRuntime.Undefined();
    }

    public static object? __sjs_asyncSetException(object? builder, object? error)
    {
        var b = __sjs_nullCheck(Deref(builder));
        __sjs_taskReject(JsRuntime.Get(b, "$task"), error);
        return JsRuntime.Undefined();
    }

    public static object? __sjs_asyncAwait(object? builder, object? awaiter, object? stateMachine)
    {
        var aw = __sjs_nullCheck(Deref(awaiter));
        var sm = __sjs_nullCheck(Deref(stateMachine));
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

    public static object? __sjs_getAwaiter(object? task)
    {
        var t = __sjs_nullCheck(Deref(task));
        if (JsRuntime.Truthy(JsRuntime.Get(t, "$isYield"))) return t;
        var status = JsRuntime.Get(t, "$status");
        if (SharpJs.Web.String.Equal(JsRuntime.TypeOf(status), "string"))
            return Awaiter(t);

        var wrapper = __sjs_taskNew();
        ForwardPromise(JsRuntime.PromiseResolve(t), wrapper);
        return Awaiter(wrapper);
    }

    public static bool __sjs_awaiterIsCompleted(object? awaiter)
    {
        var a = __sjs_nullCheck(Deref(awaiter));
        if (JsRuntime.Truthy(JsRuntime.Get(a, "$isYield"))) return false;
        var task = __sjs_nullCheck(JsRuntime.Get(a, "$task"));
        return !SharpJs.Web.String.Equal(JsRuntime.GetText(task, "$status"), "pending");
    }

    public static object? __sjs_awaiterGetResult(object? awaiter)
    {
        var a = __sjs_nullCheck(Deref(awaiter));
        if (JsRuntime.Truthy(JsRuntime.Get(a, "$isYield"))) return JsRuntime.Undefined();
        var task = __sjs_nullCheck(JsRuntime.Get(a, "$task"));
        var status = JsRuntime.GetText(task, "$status");
        if (SharpJs.Web.String.Equal(status, "rejected"))
            throw JsRuntime.AsException(JsRuntime.Get(task, "$error"));
        if (SharpJs.Web.String.Equal(status, "fulfilled"))
            return JsRuntime.Get(task, "$result");
        __sjs_throw("System.InvalidOperationException", "Task is not yet completed (blocking-over-async is not supported).", null);
        return JsRuntime.Undefined();
    }

    public static object? __sjs_taskWhenAll(object? tasks)
    {
        var list = __sjs_nullCheck(tasks);
        var task = __sjs_taskNew();
        ForwardPromise(JsRuntime.PromiseAll(list), task);
        return task;
    }

    public static object? __sjs_configureAwait(object? task, bool continueOnCapturedContext) => task;

    public static object? __sjs_valueTaskWrap(object? value)
    {
        if (JsRuntime.IsNullish(value)) return __sjs_taskFromResult(value);
        var status = JsRuntime.Get(value, "$status");
        return SharpJs.Web.String.Equal(JsRuntime.TypeOf(status), "string")
            ? value : __sjs_taskFromResult(value);
    }

    private static object? Awaiter(object? task)
    {
        var awaiter = JsRuntime.NewObject();
        JsRuntime.Set(awaiter, "$task", task);
        return awaiter;
    }
}
