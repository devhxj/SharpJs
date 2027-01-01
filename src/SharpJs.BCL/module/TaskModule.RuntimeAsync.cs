using SharpJs.BCL.Contracts;
using SharpJs.Web;

namespace SharpJs.BCL;

/// <summary>托管异步调用保留任务和边界投影。正文可以是生成器游标，或一次入口挂起后的同步回调。</summary>
internal sealed class AsyncInvocation(object body, object task, BoundaryProjection? projection) : IShapeObject
{
    public object Body { get; } = body;
    public object Task { get; } = task;
    public BoundaryProjection? Projection { get; } = projection;
}

internal static partial class TaskModule
{
    /// <summary>自定义等待器自行决定何时调用续体。绑定接收者时保留本次调用的值副本。</summary>
    [Jazor(Op.Compile, RuntimeOp.SuspendAwaiter, "generic<1> void System.Runtime.CompilerServices.AsyncHelpers::UnsafeAwaitAwaiter(TAwaiter)", DifferentialCase = "RuntimeAsync.Yield")]
    [Jazor(Op.Compile, RuntimeOp.SuspendSafeAwaiter, "generic<1> void System.Runtime.CompilerServices.AsyncHelpers::AwaitAwaiter(TAwaiter)", DifferentialCase = "RuntimeAsync.Custom")]
    public static object BindAwaiter(object awaiter, string slot) => BindNotification(awaiter, slot);

    [Snippet("__arg1[__arg2].bind(__arg1)")]
    private static extern object BindNotification(object awaiter, string slot);

    /// <summary>托管调用可立即检查完成状态。生成器的第一次推进同步执行，环境恢复后再交付原任务。</summary>
    /// <remarks>仅当 ILAst 证明首步为唯一的 Task.Yield 且不需要捕获环境，才传入普通函数。
    /// 直接投递一次微任务，值、异常和取消仍写入与生成器相同的完成记录。</remarks>
    [Jazor(Op.Import, RuntimeOp.StartAsync)]
    public static unsafe object StartAsync(object body, string? type = null, BoundaryProjection? projection = null)
    {
        var task = CreateTask();
        if (type != null) TagTask(task, type);
        var invocation = new AsyncInvocation(body, task, projection);
        if (CollectionModule.IsFunction(body))
        {
            var callback = JsRuntime.Function<AsyncInvocation>(&AfterYield);
            JsRuntime.QueueMicrotask(JsRuntime.BindReceiver(callback, invocation));
            return task;
        }
        var move = JsRuntime.Function<AsyncInvocation>(&ResumeAsync);
        JsRuntime.Invoke1(ContextModule.CaptureCallback(move, CallbackDispatch.Start), invocation);
        return task;
    }

    private static void AfterYield(AsyncInvocation invocation, object? ignored)
    {
        try
        {
            CompleteTask(invocation.Task, JsRuntime.Invoke1(invocation.Body, null), invocation.Projection);
        }
        catch (System.Exception error)
        {
            FailAsync(invocation, error);
        }
    }

    private static void FailAsync(AsyncInvocation invocation, System.Exception error) =>
        FailTask(invocation.Task, error, RuntimeModule.IsInstance(error, "System.OperationCanceledException") != null);

    // yield 只交出尚未完成的等待器。无论成功还是失败都调用 next()，让 GetResult 在原有
    // try 块里抛出异常。只有离开全部用户 finally 后才能完成外层任务。
    private static unsafe void ResumeAsync(AsyncInvocation invocation, object? ignored)
    {
        try
        {
            var step = JsRuntime.Next(invocation.Body);
            var value = JsRuntime.Get(step, "value");
            if (JsRuntime.GetBoolean(step, "done"))
                CompleteTask(invocation.Task, value, invocation.Projection);
            else
            {
                var resume = JsRuntime.BindReceiver(JsRuntime.Function<AsyncInvocation>(&ResumeAsync), invocation);
                // 生成器只交付内建等待器对象或已绑定的注册函数。后者负责调度，运行时只恢复逻辑环境。
                if (CollectionModule.IsFunction(value))
                    JsRuntime.Invoke1(value, ContextModule.CaptureCallback(resume, CallbackDispatch.Caller));
                else RegisterAwaiter(value, resume);
            }
        }
        catch (System.Exception error)
        {
            FailAsync(invocation, error);
        }
    }
}
