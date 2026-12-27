using SharpJs.Bindings;
using SharpJs.Web;

namespace SharpJs.Runtime;

[Jazor(Op.Allowed, "System.Runtime.CompilerServices.ConfiguredCancelableAsyncEnumerable")]
[Jazor(Op.Allowed, "System.Runtime.CompilerServices.ConfiguredCancelableAsyncEnumerable`1/Enumerator")]
public static partial class RuntimeModule
{
    [RuntimeIntrinsic(RuntimeOp.TaskFromException)]
    [Jazor(Op.Compile, "System.Threading.Tasks.Task System.Threading.Tasks.Task::FromException(System.Exception)",
        nameof(RuntimeOp.TaskFromException), DifferentialCase = "language:m15-async/M15TaskExceptionKind.cs")]
    [Jazor(Op.Compile, "generic<1> System.Threading.Tasks.Task<TResult> System.Threading.Tasks.Task::FromException(System.Exception)",
        nameof(RuntimeOp.TaskFromException), DifferentialCase = "language:m15-async/M15TaskExceptionKind.cs")]
    [Jazor(Op.Compile, "System.Threading.Tasks.ValueTask System.Threading.Tasks.ValueTask::FromException(System.Exception)",
        nameof(RuntimeOp.TaskFromException), DifferentialCase = "language:m15-async/M15TaskExceptionKind.cs")]
    [Jazor(Op.Compile, "generic<1> System.Threading.Tasks.ValueTask<TResult> System.Threading.Tasks.ValueTask::FromException(System.Exception)",
        nameof(RuntimeOp.TaskFromException), DifferentialCase = "language:m15-async/M15TaskExceptionKind.cs")]
    public static object? TaskFromException(object? exception)
    {
        if (JsRuntime.IsNullish(exception)) ThrowArgumentNull("exception");
        return RejectedTask(exception, false);
    }

    [RuntimeIntrinsic(RuntimeOp.TaskReferenceSpan)]
    public static object? TaskReferenceSpan(object? reference)
    {
        var span = MakeSpan(null, 0, 1, false);
        JsRuntime.Set(span, "$ref", reference);
        return span;
    }

    [RuntimeIntrinsic(RuntimeOp.TaskWhenAnySpan)]
    [Jazor(Op.Compile, "System.Threading.Tasks.Task<System.Threading.Tasks.Task> System.Threading.Tasks.Task::WhenAny(System.ReadOnlySpan<System.Threading.Tasks.Task>)",
        nameof(RuntimeOp.TaskWhenAnySpan), DifferentialCase = "language:audit/async/WhenAny.cs")]
    [Jazor(Op.Compile, "generic<1> System.Threading.Tasks.Task<System.Threading.Tasks.Task<TResult>> System.Threading.Tasks.Task::WhenAny(System.ReadOnlySpan<System.Threading.Tasks.Task<TResult>>)",
        nameof(RuntimeOp.TaskWhenAnySpan), DifferentialCase = "language:audit/async/WhenAny.cs")]
    public static object? WhenAnySpan(object? span) => WhenAny(SpanTasks(span));

    [RuntimeIntrinsic(RuntimeOp.TaskWhenAnyPair)]
    [Jazor(Op.Compile, "System.Threading.Tasks.Task<System.Threading.Tasks.Task> System.Threading.Tasks.Task::WhenAny(System.Threading.Tasks.Task, System.Threading.Tasks.Task)",
        nameof(RuntimeOp.TaskWhenAnyPair), DifferentialCase = "language:m13-async/M13WinnerIdentity.cs")]
    [Jazor(Op.Compile, "generic<1> System.Threading.Tasks.Task<System.Threading.Tasks.Task<TResult>> System.Threading.Tasks.Task::WhenAny(System.Threading.Tasks.Task<TResult>, System.Threading.Tasks.Task<TResult>)",
        nameof(RuntimeOp.TaskWhenAnyPair), DifferentialCase = "language:m13-async/M13WinnerIdentity.cs")]
    public static object? WhenAnyPair(object? first, object? second)
    {
        if (JsRuntime.IsNullish(first)) ThrowArgumentNull("task1");
        if (JsRuntime.IsNullish(second)) ThrowArgumentNull("task2");
        var tasks = JsRuntime.NewArray();
        JsRuntime.SetIndex(tasks, 0, first);
        JsRuntime.SetIndex(tasks, 1, second);
        return WhenAny(tasks);
    }

    [RuntimeIntrinsic(RuntimeOp.TaskWhenAny)]
    [Jazor(Op.Compile, "System.Threading.Tasks.Task<System.Threading.Tasks.Task> System.Threading.Tasks.Task::WhenAny(System.Threading.Tasks.Task[])",
        nameof(RuntimeOp.TaskWhenAny), DifferentialCase = "language:audit/async/WhenAnyArray.cs")]
    [Jazor(Op.Compile, "generic<1> System.Threading.Tasks.Task<System.Threading.Tasks.Task<TResult>> System.Threading.Tasks.Task::WhenAny(System.Threading.Tasks.Task<TResult>[])",
        nameof(RuntimeOp.TaskWhenAny), DifferentialCase = "language:audit/async/WhenAnyArray.cs")]
    [Jazor(Op.Compile, "System.Threading.Tasks.Task<System.Threading.Tasks.Task> System.Threading.Tasks.Task::WhenAny(System.Collections.Generic.IEnumerable<System.Threading.Tasks.Task>)",
        nameof(RuntimeOp.TaskWhenAny), DifferentialCase = "language:audit/async/WhenAnyArray.cs")]
    [Jazor(Op.Compile, "generic<1> System.Threading.Tasks.Task<System.Threading.Tasks.Task<TResult>> System.Threading.Tasks.Task::WhenAny(System.Collections.Generic.IEnumerable<System.Threading.Tasks.Task<TResult>>)",
        nameof(RuntimeOp.TaskWhenAny), DifferentialCase = "language:audit/async/WhenAnyArray.cs")]
    public static object? WhenAny(object? source)
    {
        var tasks = MaterializeTasks(source);
        var count = JsRuntime.Length(tasks);
        if (count == 0) throw new ArgumentException("The tasks argument contains no tasks.");
        object? first = null;
        for (var i = 0; i < count; i++)
        {
            var task = JsRuntime.GetIndex(tasks, i);
            if (JsRuntime.IsNullish(task)) throw new ArgumentException("The tasks argument included a null value.");
            if (JsRuntime.IsNullish(first) && JsRuntime.GetBoolean(task, "$settled")) first = task;
        }
        var result = CreateTask();
        if (JsRuntime.IsNotNullish(first)) return ResolveWinner(result, first);
        for (var i = 0; i < count; i++)
        {
            var task = JsRuntime.GetIndex(tasks, i);
            var pair = JsRuntime.NewObject();
            JsRuntime.Set(pair, "$outer", result);
            JsRuntime.Set(pair, "$inner", task);
            var complete = JsRuntime.BindReceiver(new Func<object?, object?, object?>(CompleteWinner), pair);
            JsRuntime.PromiseThen(task, complete, complete);
        }
        return result;
    }

    private static object? CompleteWinner(object? pair, object? ignored)
    {
        ResolveWinner(JsRuntime.Get(pair, "$outer"), JsRuntime.Get(pair, "$inner"));
        return JsRuntime.Undefined();
    }

    private static object? ResolveWinner(object? outer, object? winner)
    {
        // Promise resolution adopts thenables. Keep the winning Task as the CLR
        // result and use the outer Promise solely to resume the continuation.
        if (JsRuntime.GetBoolean(outer, "$settled")) return outer;
        JsRuntime.SetBoolean(outer, "$settled", true);
        JsRuntime.Set(outer, "$status", "fulfilled");
        JsRuntime.Set(outer, "$result", winner);
        JsRuntime.Invoke1(JsRuntime.Get(outer, "$resolve"), JsRuntime.Undefined());
        return outer;
    }

    [RuntimeIntrinsic(RuntimeOp.WithCancellation)]
    [Jazor(Op.Compile, "generic<1> System.Runtime.CompilerServices.ConfiguredCancelableAsyncEnumerable<T> System.Threading.Tasks.TaskAsyncEnumerableExtensions::WithCancellation(System.Collections.Generic.IAsyncEnumerable<T>, System.Threading.CancellationToken)",
        nameof(RuntimeOp.WithCancellation), DifferentialCase = "language:m13-async/M13ConfiguredToken.cs")]
    public static object? WithCancellation(object? source, object? token)
    {
        var configured = JsRuntime.NewObject();
        JsRuntime.Set(configured, "$source", source);
        JsRuntime.Set(configured, "$token", token);
        return configured;
    }

    [RuntimeIntrinsic(RuntimeOp.ConfiguredEnumerator)]
    public static object? ConfiguredEnumerator(object? value, string slot)
    {
        var configured = Deref(value);
        return JsRuntime.InvokeSlot(EnsureNotNull(JsRuntime.Get(configured, "$source")), slot,
            JsRuntime.Get(configured, "$token"));
    }

    [RuntimeIntrinsic(RuntimeOp.ConfiguredEnumeratorCall)]
    public static object? ConfiguredEnumeratorCall(object? value, string slot) =>
        JsRuntime.InvokeMethod0(EnsureNotNull(Deref(value)), slot);

    [RuntimeIntrinsic(RuntimeOp.AsyncIterable)]
    public static object? AsyncIterable(object? source, string open, string move, string current, string dispose)
    {
        var slots = JsRuntime.NewObject();
        JsRuntime.Set(slots, "$source", source);
        JsRuntime.Set(slots, "$move", move);
        JsRuntime.Set(slots, "$current", current);
        JsRuntime.Set(slots, "$dispose", dispose);
        JsRuntime.Set(source, open, JsRuntime.BindReceiver(new Func<object?, object?, object?>(OpenAsyncCursor), slots));
        return source;
    }

    private static object? OpenAsyncCursor(object? slots, object? token)
    {
        var cursor = JsRuntime.AsyncIterator(JsRuntime.Get(slots, "$source"));
        JsRuntime.Set(cursor, JsRuntime.GetText(slots, "$move"),
            JsRuntime.BindReceiver(new Func<object?, object?>(MoveAsyncCursor), cursor));
        JsRuntime.Set(cursor, JsRuntime.GetText(slots, "$current"),
            JsRuntime.BindReceiver(new Func<object?, object?>(ReadAsyncCursor), cursor));
        JsRuntime.Set(cursor, JsRuntime.GetText(slots, "$dispose"),
            JsRuntime.BindReceiver(new Func<object?, object?>(CloseAsyncCursor), cursor));
        return cursor;
    }

    private static object? MoveAsyncCursor(object? cursor)
    {
        var task = CreateTask();
        JsRuntime.Set(task, "$cursor", cursor);
        JsRuntime.PromiseThen(JsRuntime.Next(cursor),
            JsRuntime.BindReceiver(new Func<object?, object?, object?>(CompleteAsyncMove), task),
            JsRuntime.BindReceiver(new Func<object?, object?, object?>(RejectTask), task));
        return task;
    }

    private static object? CompleteAsyncMove(object? task, object? step)
    {
        JsRuntime.Set(JsRuntime.Get(task, "$cursor"), "$current", JsRuntime.Get(step, "value"));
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
