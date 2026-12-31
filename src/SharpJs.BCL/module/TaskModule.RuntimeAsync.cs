using SharpJs.BCL.Contracts;
using SharpJs.Web;

namespace SharpJs.BCL;

/// <summary>一次 runtime-async 调用的完成记录。生成器保存局部变量和异常区域，只有实际挂起才登记回调。</summary>
internal sealed class AsyncInvocation(object iterator, object task, BoundaryProjection? projection) : IShapeObject
{
    public object Iterator { get; } = iterator;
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

    /// <summary>托管调用可立即检查完成状态。第一次推进同步执行，环境恢复后再把原任务交给调用方。</summary>
    [Jazor(Op.Import, RuntimeOp.StartAsync)]
    public static unsafe object StartAsync(object iterator, string? type = null, BoundaryProjection? projection = null)
    {
        var task = CreateTask();
        if (type != null) TagTask(task, type);
        var invocation = new AsyncInvocation(iterator, task, projection);
        var move = JsRuntime.Function<AsyncInvocation>(&ResumeAsync);
        JsRuntime.Invoke1(ContextModule.CaptureCallback(move, CallbackDispatch.Caller), invocation);
        return task;
    }

    // yield 只交出尚未完成的等待器。无论成功还是失败都调用 next()，让 GetResult 在原有
    // try 块里抛出异常。只有离开全部用户 finally 后才能完成外层任务。
    private static unsafe void ResumeAsync(AsyncInvocation invocation, object? ignored)
    {
        try
        {
            var step = JsRuntime.Next(invocation.Iterator);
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
            FailTask(invocation.Task, error, RuntimeModule.IsInstance(error, "System.OperationCanceledException") != null);
        }
    }
}
