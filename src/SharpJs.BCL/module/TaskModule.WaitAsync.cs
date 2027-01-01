using SharpJs.BCL.Contracts;
using SharpJs.Web;

namespace SharpJs.BCL;

internal static partial class TaskModule
{
    /// <summary>一次可取消等待的订阅。源任务与取消令牌中先完成的一方解除另一方的注册。</summary>
    private sealed class WaitSubscription(object input, object output, object? token, BoundaryProjection? projection) : IShapeObject
    {
        public object Input { get; } = input;
        public object Output { get; } = output;
        public object? Token { get; } = token;
        public BoundaryProjection? Projection { get; } = projection;
        public object? Registration { get; set; }
        public object? Observer { get; set; }
    }

    [Jazor(Op.Import, "instance System.Threading.Tasks.Task System.Threading.Tasks.Task::WaitAsync(System.Threading.CancellationToken)",
        DifferentialCase = "TaskWaiting.Identity")]
    public static object WaitAsync(object task, object? token) => WaitResult(task, token);

    [Jazor(Op.Import, "instance System.Threading.Tasks.Task<TResult> System.Threading.Tasks.Task<TResult>::WaitAsync(System.Threading.CancellationToken)",
        Context = ImportContext.TaskResult, DifferentialCase = "TaskWaiting.Result")]
    public static unsafe object WaitResult(object task, object? token, BoundaryProjection? projection = null)
    {
        // 即使令牌已经取消，完成的任务仍有优先权。两条快速路径均保留原对象身份。
        if (TaskIsCompleted(task) || !CancellationTokenModule.CanBeCanceled(token)) return task;
        var input = TrackTask(task);
        var output = CreateTask();
        var wait = new WaitSubscription(input, output, token, projection);
        var registration = CancellationTokenModule.RegisterState(token, JsRuntime.Function<WaitSubscription>(&CancelWait), wait);
        if (TaskIsCanceled(output)) return output;
        wait.Registration = registration;
        wait.Observer = JsRuntime.BindReceiver(JsRuntime.Function<WaitSubscription>(&EndWait), wait);
        ObserveCompletion(input, wait.Observer);
        return output;
    }

    private static object? CancelWait(WaitSubscription wait)
    {
        // 取消只结束本次等待。源任务可以永不完成，不能在其回调表中保留令牌和输出任务。
        if (wait.Observer != null && Completion(wait.Input).Observers is { } observers)
        {
            for (int i = 0; i < JsRuntime.Length(observers); i++)
            {
                if (!JsRuntime.StrictEquals(JsRuntime.GetIndex(observers, i), wait.Observer)) continue;
                JsRuntime.SpliceRemove(observers, i, 1);
                break;
            }
        }
        return FailTask(wait.Output, CancellationTokenModule.CreateCancellationError(true, "A task was canceled.", wait.Token), true);
    }

    private static void EndWait(WaitSubscription wait, object? input)
    {
        CancellationTokenModule.Unregister(wait.Registration);
        ForwardCompletion(input, wait.Output, wait.Projection);
    }
}
