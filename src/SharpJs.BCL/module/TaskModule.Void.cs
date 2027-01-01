using SharpJs.BCL.Contracts;
using SharpJs.Web;

namespace SharpJs.BCL;

[Jazor(Op.Allowed, "System.Runtime.CompilerServices.AsyncVoidMethodBuilder")]
internal static partial class TaskModule
{
    private const string VoidCase = "Scheduling.VoidCallbacks";

    private sealed class VoidOperation(SynchronizationContext? context) : IShapeObject
    {
        public SynchronizationContext? Context { get; } = context;
    }

    /// <summary>async void 没有可观察的返回 Task。开始和完成必须通知同一个调度器，即使恢复点更换了上下文。</summary>
    [Jazor(Op.Import, "System.Runtime.CompilerServices.AsyncVoidMethodBuilder System.Runtime.CompilerServices.AsyncVoidMethodBuilder::Create()",
        DifferentialCase = VoidCase)]
    public static object CreateVoidBuilder()
    {
        var context = ContextModule.Current();
        context?.OperationStarted();
        return new VoidOperation(context);
    }

    [Snippet("__arg1")]
    private static extern VoidOperation AsOperation(object? value);

    [Jazor(Op.Import, "instance void System.Runtime.CompilerServices.AsyncVoidMethodBuilder::SetResult()", DifferentialCase = VoidCase)]
    public static void CompleteVoid(object? builder) => NotifyCompletion(AsOperation(RuntimeModule.Deref(builder)).Context);

    [Jazor(Op.Import, "instance void System.Runtime.CompilerServices.AsyncVoidMethodBuilder::SetException(System.Exception)", DifferentialCase = VoidCase)]
    public static void FailVoid(object? builder, System.Exception? exception)
    {
        if (exception == null) throw new ArgumentNullException("exception");
        var context = AsOperation(RuntimeModule.Deref(builder)).Context;
        try
        {
            if (context == null) PostException(exception);
            else
            {
                try { context.Post(Rethrow, exception); }
                catch (System.Exception posting) { PostException(new AggregateException(exception, posting)); }
            }
        }
        finally { NotifyCompletion(context); }
    }

    private static void NotifyCompletion(SynchronizationContext? context)
    {
        try { context?.OperationCompleted(); }
        catch (System.Exception error) { PostException(error); }
    }

    // 无调度器时让宿主的未捕获异常处理器观察错误，不能把错误写入永远没人等待的 Promise。
    private static unsafe void PostException(System.Exception error) => ContextModule.Queue(JsRuntime.Function(&Rethrow), error, null);
    private static void Rethrow(object? state) => throw JsRuntime.AsException(state);
}
