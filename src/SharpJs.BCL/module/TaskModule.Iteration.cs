using SharpJs.BCL.Contracts;
using SharpJs.Web;

namespace SharpJs.BCL;

[Jazor(Op.Allowed, "System.Runtime.CompilerServices.ConfiguredCancelableAsyncEnumerable<T>")]
[Jazor(Op.Allowed, "System.Runtime.CompilerServices.ConfiguredCancelableAsyncEnumerable`1/Enumerator")]
internal static partial class TaskModule
{
    [Jazor(Op.Import, RuntimeOp.TaskFromException, "System.Threading.Tasks.Task System.Threading.Tasks.Task::FromException(System.Exception)", DifferentialCase = "language:m15-async/M15TaskExceptionKind.cs")]
    [Jazor(Op.Import, RuntimeOp.TaskFromException, "generic<1> System.Threading.Tasks.Task<TResult> System.Threading.Tasks.Task::FromException(System.Exception)", DifferentialCase = "language:m15-async/M15TaskExceptionKind.cs")]
    [Jazor(Op.Import, "System.Threading.Tasks.ValueTask System.Threading.Tasks.ValueTask::FromException(System.Exception)", DifferentialCase = "language:m15-async/M15TaskExceptionKind.cs")]
    [Jazor(Op.Import, "generic<1> System.Threading.Tasks.ValueTask<TResult> System.Threading.Tasks.ValueTask::FromException(System.Exception)", DifferentialCase = "language:m15-async/M15TaskExceptionKind.cs")]
    public static object? TaskFromException(object? exception)
    {
        if (JsRuntime.IsNullish(exception)) throw new ArgumentNullException("exception");
        return RejectedTask(exception, false);
    }

    [Jazor(Op.Import, RuntimeOp.TaskReferenceSpan)]
    public static object? TaskReferenceSpan(object? reference)
    {
        var span = SpanModule.MakeSpan(null, 0, 1, false);
        JsRuntime.Set(span, "$ref", reference);
        return span;
    }

    [Jazor(Op.Import, "System.Threading.Tasks.Task<System.Threading.Tasks.Task> System.Threading.Tasks.Task::WhenAny(System.ReadOnlySpan<System.Threading.Tasks.Task>)", DifferentialCase = "language:audit/async/WhenAny.cs")]
    [Jazor(Op.Import, "generic<1> System.Threading.Tasks.Task<System.Threading.Tasks.Task<TResult>> System.Threading.Tasks.Task::WhenAny(System.ReadOnlySpan<System.Threading.Tasks.Task<TResult>>)", DifferentialCase = "language:audit/async/WhenAny.cs")]
    public static object? WhenAnySpan(object? span) => WhenAny(SpanTasks(span));

    [Jazor(Op.Import, "System.Threading.Tasks.Task<System.Threading.Tasks.Task> System.Threading.Tasks.Task::WhenAny(System.Threading.Tasks.Task, System.Threading.Tasks.Task)", DifferentialCase = "language:m13-async/M13WinnerIdentity.cs")]
    [Jazor(Op.Import, "generic<1> System.Threading.Tasks.Task<System.Threading.Tasks.Task<TResult>> System.Threading.Tasks.Task::WhenAny(System.Threading.Tasks.Task<TResult>, System.Threading.Tasks.Task<TResult>)", DifferentialCase = "language:m13-async/M13WinnerIdentity.cs")]
    public static object? WhenAnyPair(object? first, object? second)
    {
        if (JsRuntime.IsNullish(first)) throw new ArgumentNullException("task1");
        if (JsRuntime.IsNullish(second)) throw new ArgumentNullException("task2");
        var result = CreateTask();
        if (TaskIsCompleted(first)) return ResolveWinner(result, first);
        if (TaskIsCompleted(second)) return ResolveWinner(result, second);
        ObserveWinner(result, first);
        ObserveWinner(result, second);
        return result;
    }

    [Jazor(Op.Import, "System.Threading.Tasks.Task<System.Threading.Tasks.Task> System.Threading.Tasks.Task::WhenAny(System.Threading.Tasks.Task[])", DifferentialCase = "language:audit/async/WhenAnyArray.cs")]
    [Jazor(Op.Import, "generic<1> System.Threading.Tasks.Task<System.Threading.Tasks.Task<TResult>> System.Threading.Tasks.Task::WhenAny(System.Threading.Tasks.Task<TResult>[])", DifferentialCase = "language:audit/async/WhenAnyArray.cs")]
    [Jazor(Op.Import, "System.Threading.Tasks.Task<System.Threading.Tasks.Task> System.Threading.Tasks.Task::WhenAny(System.Collections.Generic.IEnumerable<System.Threading.Tasks.Task>)", DifferentialCase = "language:audit/async/WhenAnyArray.cs")]
    [Jazor(Op.Import, "generic<1> System.Threading.Tasks.Task<System.Threading.Tasks.Task<TResult>> System.Threading.Tasks.Task::WhenAny(System.Collections.Generic.IEnumerable<System.Threading.Tasks.Task<TResult>>)", DifferentialCase = "language:audit/async/WhenAnyArray.cs")]
    public static object? WhenAny(object? source)
    {
        var tasks = MaterializeTasks(source);
        var count = JsRuntime.Length(tasks);
        // 数组、List 及 Span 走连续存储的二元重载，参数名可观察。普通枚举器即使
        // 恰好产生两项，空元素仍针对整个 tasks 报错，不能按物化后的长度一概分派。
        if (count == 2 && JsRuntime.IsArray(source))
            return WhenAnyPair(JsRuntime.GetIndex(tasks, 0), JsRuntime.GetIndex(tasks, 1));
        if (count == 0) throw new ArgumentException("The tasks argument contains no tasks.", "tasks");
        object? first = null;
        for (var i = 0; i < count; i++)
        {
            var task = JsRuntime.GetIndex(tasks, i);
            if (JsRuntime.IsNullish(task)) throw new ArgumentException("The tasks argument included a null value.", "tasks");
            if (JsRuntime.IsNullish(first) && TaskIsCompleted(task)) first = task;
        }
        var result = CreateTask();
        if (JsRuntime.IsNotNullish(first)) return ResolveWinner(result, first);
        for (var i = 0; i < count; i++) ObserveWinner(result, JsRuntime.GetIndex(tasks, i));
        return result;
    }

    private static unsafe void ObserveWinner(object? result, object? task)
    {
        var pair = JsRuntime.NewObject();
        JsRuntime.Set(pair, "$outer", result);
        JsRuntime.Set(pair, "$inner", task);
        var complete = JsRuntime.BindReceiver(JsRuntime.Function(&CompleteWinner), pair);
        JsRuntime.PromiseThen(task, complete, complete);
    }

    private static object? CompleteWinner(object? pair, object? ignored)
    {
        ResolveWinner(JsRuntime.Get(pair, "$outer"), JsRuntime.Get(pair, "$inner"));
        return JsRuntime.Undefined();
    }

    private static object? ResolveWinner(object? outer, object? winner)
    {
        ResolveTask(outer, winner);
        return outer;
    }

    [Jazor(Op.Import, "generic<1> System.Runtime.CompilerServices.ConfiguredCancelableAsyncEnumerable<T> System.Threading.Tasks.TaskAsyncEnumerableExtensions::WithCancellation(System.Collections.Generic.IAsyncEnumerable<T>, System.Threading.CancellationToken)", DifferentialCase = "language:m13-async/M13ConfiguredToken.cs")]
    public static object? WithCancellation(object? source, object? token)
    {
        var configured = JsRuntime.NewObject();
        JsRuntime.Set(configured, "$source", source);
        JsRuntime.Set(configured, "$token", token);
        return configured;
    }

    [Jazor(Op.Import, RuntimeOp.ConfiguredEnumerator)]
    public static object? ConfiguredEnumerator(object? value, string slot)
    {
        var configured = RuntimeModule.Deref(value);
        return JsRuntime.InvokeSlot(RuntimeModule.EnsureNotNull(JsRuntime.Get(configured, "$source")), slot,
            JsRuntime.Get(configured, "$token"));
    }

    [Jazor(Op.Import, RuntimeOp.ConfiguredEnumeratorCall)]
    public static object? ConfiguredEnumeratorCall(object? value, string slot) =>
        JsRuntime.InvokeMethod0(RuntimeModule.EnsureNotNull(RuntimeModule.Deref(value)), slot);

    [Jazor(Op.Import, RuntimeOp.AsyncIterable)]
    public static unsafe object? AsyncIterable(object? source, string open, string move, string current, string dispose, object? restore = null)
    {
        var slots = JsRuntime.NewObject();
        JsRuntime.Set(slots, "$source", source);
        JsRuntime.Set(slots, "$restore", restore);
        JsRuntime.Set(slots, "$move", move);
        JsRuntime.Set(slots, "$current", current);
        JsRuntime.Set(slots, "$dispose", dispose);
        JsRuntime.Set(source, open, JsRuntime.BindReceiver(JsRuntime.Function(&OpenAsyncCursor), slots));
        return source;
    }

    private static unsafe object? OpenAsyncCursor(object? slots, object? token)
    {
        var cursor = JsRuntime.AsyncIterator(JsRuntime.Get(slots, "$source"));
        JsRuntime.Set(cursor, "$restore", JsRuntime.Get(slots, "$restore"));
        JsRuntime.Set(cursor, JsRuntime.GetText(slots, "$move"),
            JsRuntime.BindReceiver(JsRuntime.Function(&MoveAsyncCursor), cursor));
        JsRuntime.Set(cursor, JsRuntime.GetText(slots, "$current"),
            JsRuntime.BindReceiver(JsRuntime.Function(&ReadAsyncCursor), cursor));
        JsRuntime.Set(cursor, JsRuntime.GetText(slots, "$dispose"),
            JsRuntime.BindReceiver(JsRuntime.Function(&CloseAsyncCursor), cursor));
        return cursor;
    }

    private static unsafe object? MoveAsyncCursor(object? cursor)
    {
        var task = CreateTask();
        JsRuntime.Set(task, "$cursor", cursor);
        JsRuntime.PromiseThen(JsRuntime.Next(cursor),
            JsRuntime.BindReceiver(JsRuntime.Function(&CompleteAsyncMove), task),
            JsRuntime.BindReceiver(JsRuntime.Function(&RejectTask), task));
        return task;
    }

    private static object? CompleteAsyncMove(object? task, object? step)
    {
        var cursor = JsRuntime.Get(task, "$cursor");
        if (!JsRuntime.GetBoolean(step, "done"))
        {
            var value = JsRuntime.Get(step, "value");
            var restore = JsRuntime.Get(cursor, "$restore");
            JsRuntime.Set(cursor, "$current", JsRuntime.IsNullish(restore) ? value : JsRuntime.Invoke1(restore, value));
        }
        return ResolveTask(task, JsRuntime.LiftBool(!JsRuntime.GetBoolean(step, "done")));
    }

    private static object? ReadAsyncCursor(object? cursor) => JsRuntime.Get(cursor, "$current");

    private static object? CloseAsyncCursor(object? cursor)
    {
        var task = CreateTask();
        ForwardPromise(JsRuntime.InvokeMethod0(cursor, "return"), task);
        return task;
    }
}
