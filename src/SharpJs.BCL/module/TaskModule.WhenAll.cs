using System.Threading.Tasks.Sources;
using SharpJs.BCL.Contracts;
using SharpJs.Web;

namespace SharpJs.BCL;

/// <summary>一次 WhenAll 的独立状态。订阅方只在任务完成前持有该对象，输出任务不回指输入。</summary>
internal sealed class TaskGroup(object task, object? inputs, object? values, BoundaryProjection? projection, int count) : IShapeObject
{
    public object Task { get; } = task;
    public object? Inputs { get; } = inputs;
    public object? Values { get; } = values;
    public BoundaryProjection? Projection { get; } = projection;
    public int Remaining { get; set; } = count;
}

internal static partial class TaskModule
{
    internal const string FailureCase = "language:audit/async/WhenAllFailures.cs";

    private static unsafe object WhenAllCore(object? tasks, object? factory, BoundaryProjection? projection)
    {
        if (JsRuntime.IsNullish(tasks)) throw new ArgumentNullException("tasks");
        var count = JsRuntime.Length(tasks);
        bool pending = false, host = false;
        for (int i = 0; i < count; i++)
        {
            var item = JsRuntime.GetIndex(tasks, i);
            if (JsRuntime.IsNullish(item)) throw new ArgumentException("The tasks argument included a null value.", "tasks");
            var completion = MetadataModule.Read(item).Task;
            if (completion == null) host = true;
            else if (completion.Status == ValueTaskSourceStatus.Pending) pending = true;
        }

        var task = CreateTask();
        var values = factory == null ? null : JsRuntime.AllocateVector(factory, count);
        if (!pending && !host)
        {
            SettleAll(new TaskGroup(task, tasks, values, projection, count), null);
            return task;
        }

        // 宿主 Promise 只能异步观察，allSettled 保证拒绝不提前结束。泛型结果和异常按输入顺序。
        // 调用方可以立即改写传入数组，恢复时必须读取快照。
        if (host || factory != null) tasks = JsRuntime.ArraySlice(tasks, 0, count);
        var group = new TaskGroup(task, host || factory != null ? tasks : JsRuntime.NewArray(), values, projection, count);
        if (host)
        {
            var finish = JsRuntime.BindReceiver(JsRuntime.Function<TaskGroup>(&CompleteWhenAll), group);
            var reject = JsRuntime.BindReceiver(JsRuntime.Function(&RejectTask), task);
            JsRuntime.PromiseThen(JsRuntime.PromiseAllSettled(tasks), finish, reject);
            return task;
        }

        // 托管任务在最后一次 SetResult / SetException 返回之前即可观察终态。
        // 无结果重载只收集非成功任务，按完成顺序保留每次出现（包括重复任务）。
        var observe = JsRuntime.BindReceiver(JsRuntime.Function<TaskGroup>(&ObserveGroup), group);
        for (int i = 0; i < count; i++) ObserveCompletion(JsRuntime.GetIndex(tasks, i), observe);
        return task;
    }

    private static void ObserveGroup(TaskGroup group, object? input)
    {
        if (group.Values == null && !TaskSucceeded(input)) JsRuntime.Push(group.Inputs, input);
        if (--group.Remaining == 0) SettleAll(group, null);
    }

    private static void CompleteWhenAll(TaskGroup group, object? outcomes) => SettleAll(group, outcomes);

    private static void SettleAll(TaskGroup group, object? outcomes)
    {
        object? cancellation = null, errors = null;
        for (int i = 0; i < JsRuntime.Length(group.Inputs); i++)
        {
            var input = JsRuntime.GetIndex(group.Inputs, i);
            var completion = MetadataModule.Read(input).Task;
            if (completion == null)
            {
                var outcome = JsRuntime.GetIndex(outcomes, i);
                if (JsRuntime.Equal(JsRuntime.GetText(outcome, "status"), "rejected"))
                    JsRuntime.Push(errors ??= JsRuntime.NewArray(), Rejection(JsRuntime.Get(outcome, "reason")));
                else if (group.Values != null) JsRuntime.SetIndex(group.Values, i, JsRuntime.Get(outcome, "value"));
            }
            else if (completion.Status == ValueTaskSourceStatus.Faulted)
            {
                errors ??= JsRuntime.NewArray();
                if (completion.Errors is { } inner)
                {
                    for (int j = 0; j < JsRuntime.Length(inner); j++)
                        JsRuntime.Push(errors, JsRuntime.GetIndex(inner, j));
                }
                else JsRuntime.Push(errors, Rejection(completion.Error));
            }
            else if (completion.Status == ValueTaskSourceStatus.Canceled) cancellation ??= completion.Error;
            else if (group.Values != null) JsRuntime.SetIndex(group.Values, i, completion.Result);
        }

        if (errors != null) FailTask(group.Task, JsRuntime.GetIndex(errors, 0), false, errors);
        else if (cancellation != null) FailTask(group.Task, cancellation, true);
        else CompleteTask(group.Task, group.Values ?? JsRuntime.Undefined(), group.Projection);
    }
}
