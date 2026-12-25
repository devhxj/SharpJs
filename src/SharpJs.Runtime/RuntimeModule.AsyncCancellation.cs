using SharpJs.Web;

namespace SharpJs.Runtime;

[ESBindingType("System.Threading.CancellationTokenSource")]
[ESBindingType("System.Threading.CancellationTokenRegistration")]
public static partial class RuntimeModule
{
    [RuntimeIntrinsic(RuntimeOp.CancellationTokenNone,
        DefaultValueFor = "System.Threading.CancellationToken")]
    [RuntimeIntrinsic(RuntimeOp.CancellationTokenNone, CilCall = "System.Threading.CancellationToken System.Threading.CancellationToken::get_None()")]
    public static object? GetCancellationTokenNone() => CreateCancellationToken(null);

    [RuntimeIntrinsic(RuntimeOp.CancellationTokenIsCancellationRequested, CilCall = "instance bool System.Threading.CancellationToken::get_IsCancellationRequested()")]
    public static bool IsCancellationRequested(object? token) => IsTokenCancelled(token);

    [RuntimeIntrinsic(RuntimeOp.CancellationTokenCanBeCanceled, CilCall = "instance bool System.Threading.CancellationToken::get_CanBeCanceled()")]
    public static bool CanBeCanceled(object? token)
    {
        var t = Deref(token);
        if (JsRuntime.IsNullish(t)) return false;
        var source = JsRuntime.Get(t, "$source");
        return JsRuntime.IsNotNullish(source);
    }

    [RuntimeIntrinsic(RuntimeOp.CancellationTokenThrowIfCancellationRequested, CilCall = "instance void System.Threading.CancellationToken::ThrowIfCancellationRequested()")]
    public static object? ThrowIfCancellationRequested(object? token)
    {
        if (IsTokenCancelled(token)) ThrowCanceled(false, "The operation was canceled.");
        return JsRuntime.Undefined();
    }

    [RuntimeIntrinsic(RuntimeOp.CancellationTokenRegister, CilCall = "instance System.Threading.CancellationTokenRegistration System.Threading.CancellationToken::Register(System.Action)")]
    public static object? RegisterTokenCallback(object? token, object? callback)
        => RegisterTokenCallbackCore(token, callback, null);

    [RuntimeIntrinsic(RuntimeOp.CancellationTokenRegisterState, CilCall = "instance System.Threading.CancellationTokenRegistration System.Threading.CancellationToken::Register(System.Action<object>, object)")]
    public static object? RegisterTokenCallbackState(object? token, object? callback, object? state)
        => RegisterTokenCallbackCore(token, callback, state);

    private static object? RegisterTokenCallbackCore(object? token, object? callback, object? state)
    {
        if (JsRuntime.IsNullish(callback)) throw new ArgumentNullException("callback");
        var t = Deref(token);
        if (JsRuntime.IsNullish(t)) return CreateTokenRegistration(null, null);
        var source = JsRuntime.Get(t, "$source");
        if (JsRuntime.IsNullish(source)) return CreateTokenRegistration(null, null);
        if (JsRuntime.GetBoolean(source, "$disposed") && !JsRuntime.GetBoolean(source, "$cancelled"))
            return CreateTokenRegistration(null, null);
        var entry = JsRuntime.NewObject();
        JsRuntime.SetBoolean(entry, "$active", true);
        JsRuntime.Set(entry, "$kind", "callback");
        JsRuntime.Set(entry, "$callback", callback);
        JsRuntime.Set(entry, "$state", state);
        if (JsRuntime.GetBoolean(source, "$cancelled"))
        {
            JsRuntime.SetBoolean(entry, "$active", false);
            if (JsRuntime.IsNotNullish(callback)) JsRuntime.Invoke1(callback, state);
            return CreateTokenRegistration(null, null);
        }
        var callbacks = JsRuntime.Get(source, "$callbacks");
        JsRuntime.SetIndex(callbacks, JsRuntime.Length(callbacks), entry);
        return CreateTokenRegistration(source, entry);
    }

    [RuntimeIntrinsic(RuntimeOp.CancellationTokenRegistrationDispose, CilCall = "instance void System.Threading.CancellationTokenRegistration::Dispose()")]
    public static object? DisposeTokenRegistration(object? registration)
    {
        var r = Deref(registration);
        if (JsRuntime.IsNullish(r)) return JsRuntime.Undefined();
        var entry = JsRuntime.Get(r, "$entry");
        if (JsRuntime.IsNotNullish(entry)) JsRuntime.SetBoolean(entry, "$active", false);
        JsRuntime.Set(r, "$entry", null);
        return JsRuntime.Undefined();
    }

    [RuntimeIntrinsic(RuntimeOp.CancellationTokenRegistrationDefault,
        DefaultValueFor = "System.Threading.CancellationTokenRegistration")]
    public static object? DefaultCancellationTokenRegistration() => CreateTokenRegistration(null, null);

    [RuntimeIntrinsic(RuntimeOp.CancellationTokenSourceCreate, CilCall = "instance void System.Threading.CancellationTokenSource::.ctor()")]
    public static object? CreateCancellationTokenSource()
    {
        var source = JsRuntime.NewObject();
        JsRuntime.Set(source, "$kind", "CancellationTokenSource");
        JsRuntime.SetBoolean(source, "$cancelled", false);
        JsRuntime.SetBoolean(source, "$disposed", false);
        JsRuntime.Set(source, "$timerId", null);
        JsRuntime.Set(source, "$callbacks", JsRuntime.NewArray());
        JsRuntime.Set(source, "$token", CreateCancellationToken(source));
        return source;
    }

    [RuntimeIntrinsic(RuntimeOp.CancellationTokenSourceCreateDelay, CilCall = "instance void System.Threading.CancellationTokenSource::.ctor(int32)")]
    public static object? CreateCancellationTokenSourceWithDelay(int milliseconds)
    {
        var source = CreateCancellationTokenSource();
        CancelAfterSource(source, milliseconds);
        return source;
    }

    [RuntimeIntrinsic(RuntimeOp.CancellationTokenSourceToken, CilCall = "instance System.Threading.CancellationToken System.Threading.CancellationTokenSource::get_Token()")]
    public static object? GetCancellationTokenSourceToken(object? source)
    {
        var s = EnsureNotNull(Deref(source));
        if (JsRuntime.GetBoolean(s, "$disposed")) ThrowDisposed();
        return JsRuntime.Get(s, "$token");
    }

    [RuntimeIntrinsic(RuntimeOp.CancellationTokenSourceCancel, CilCall = "instance void System.Threading.CancellationTokenSource::Cancel()")]
    public static object? CancelCancellationTokenSource(object? source)
        => CancelSource(source, false);

    [RuntimeIntrinsic(RuntimeOp.CancellationTokenSourceCancelWithException, CilCall = "instance void System.Threading.CancellationTokenSource::Cancel(bool)")]
    public static object? CancelCancellationTokenSourceWithException(object? source, bool throwOnFirstException)
        => CancelSource(source, throwOnFirstException);

    [RuntimeIntrinsic(RuntimeOp.CancellationTokenSourceCancelAfter, CilCall = "instance void System.Threading.CancellationTokenSource::CancelAfter(int32)")]
    public static object? CancelAfterCancellationTokenSource(object? source, int milliseconds)
        => CancelAfterSource(source, milliseconds);

    [RuntimeIntrinsic(RuntimeOp.CancellationTokenSourceDispose, CilCall = "instance void System.Threading.CancellationTokenSource::Dispose()")]
    public static object? DisposeCancellationTokenSource(object? source)
    {
        var s = EnsureNotNull(Deref(source));
        var timerId = JsRuntime.Get(s, "$timerId");
        if (JsRuntime.IsNotNullish(timerId)) JsRuntime.ClearTimeout(timerId);
        JsRuntime.Set(s, "$timerId", null);
        JsRuntime.SetBoolean(s, "$disposed", true);
        JsRuntime.Set(s, "$callbacks", JsRuntime.NewArray());
        return JsRuntime.Undefined();
    }

    [RuntimeIntrinsic(RuntimeOp.CancellationTokenSourceIsCancellationRequested, CilCall = "instance bool System.Threading.CancellationTokenSource::get_IsCancellationRequested()")]
    public static bool IsCancellationTokenSourceCancellationRequested(object? source)
    {
        var s = EnsureNotNull(Deref(source));
        return JsRuntime.GetBoolean(s, "$cancelled");
    }

    [RuntimeIntrinsic(RuntimeOp.CancellationTokenSourceThrowIfCancellationRequested)]
    public static object? ThrowIfCancellationTokenSourceCancellationRequested(object? source)
    {
        var s = EnsureNotNull(Deref(source));
        if (JsRuntime.GetBoolean(s, "$cancelled")) ThrowCanceled(false, "The operation was canceled.");
        return JsRuntime.Undefined();
    }

    [RuntimeIntrinsic(RuntimeOp.CancellationTokenSourceCancelAsync, CilCall = "instance System.Threading.Tasks.Task System.Threading.CancellationTokenSource::CancelAsync()")]
    public static object? CancelCancellationTokenSourceAsync(object? source)
    {
        var s = EnsureNotNull(Deref(source));
        CancelSource(s, false);
        var task = CreateCompletedTask();
        // CancelAsync completes after cancellation callbacks have run. Callbacks are
        // synchronous here, so the settled task already reflects that contract.
        return task;
    }

    [RuntimeIntrinsic(RuntimeOp.TaskDelayWithToken, CilCall = "System.Threading.Tasks.Task System.Threading.Tasks.Task::Delay(int32, System.Threading.CancellationToken)")]
    public static object? DelayTaskWithCancellation(int milliseconds, object? token)
    {
        if (milliseconds < -1) ThrowArgument("millisecondsDelay");
        if (IsTokenCancelled(token)) return RejectedTask(CreateCancellationError(true, "A task was canceled.", token), true);
        if (milliseconds == 0) return CreateCompletedTask();
        var task = CreateTask();
        if (milliseconds == -1)
        {
            RegisterTaskCancellation(token, task);
            return task;
        }
        var timerId = JsRuntime.SetTimeoutId(JsRuntime.BindReceiver(new Func<object?, object?, object?>(ResolveTask), task), milliseconds);
        JsRuntime.Set(task, "$timerId", timerId);
        RegisterTaskCancellation(token, task);
        return task;
    }

    [RuntimeIntrinsic(RuntimeOp.TaskWhenAllSpan, CilCall = "System.Threading.Tasks.Task System.Threading.Tasks.Task::WhenAll(System.ReadOnlySpan<System.Threading.Tasks.Task>)")]
    [RuntimeIntrinsic(RuntimeOp.TaskWhenAllSpan, CilCall = "generic<1> System.Threading.Tasks.Task<!!0[]> System.Threading.Tasks.Task::WhenAll(System.ReadOnlySpan<System.Threading.Tasks.Task<!!0>>)")]
    public static object? WhenAllSpan(object? span) => WhenAllCore(SpanTasks(span));

    [RuntimeIntrinsic(RuntimeOp.TaskWhenAllEnumerable, CilCall = "System.Threading.Tasks.Task System.Threading.Tasks.Task::WhenAll(System.Collections.Generic.IEnumerable<System.Threading.Tasks.Task>)")]
    [RuntimeIntrinsic(RuntimeOp.TaskWhenAllEnumerable, CilCall = "generic<1> System.Threading.Tasks.Task<!!0[]> System.Threading.Tasks.Task::WhenAll(System.Collections.Generic.IEnumerable<System.Threading.Tasks.Task<!!0>>)")]
    public static object? WhenAllEnumerable(object? tasks) => WhenAllCore(MaterializeTasks(tasks));


    private static object? SpanTasks(object? span)
    {
        var s = Deref(span);
        if (JsRuntime.IsNullish(s)) return JsRuntime.NewArray();
        if (JsRuntime.IsNotNullish(JsRuntime.Get(s, "$ref")))
        {
            var single = JsRuntime.NewArray();
            JsRuntime.SetIndex(single, 0, Deref(JsRuntime.Get(s, "$ref")));
            return single;
        }
        var source = JsRuntime.Get(s, "$arr");
        var length = JsRuntime.GetInt32(s, "$len");
        if (JsRuntime.IsNullish(source) || length <= 0) return JsRuntime.NewArray();
        var start = JsRuntime.GetInt32(s, "$start");
        var result = JsRuntime.NewArray();
        for (var i = 0; i < length; i++)
            JsRuntime.SetIndex(result, i, JsRuntime.GetIndex(source, start + i));
        return result;
    }

    private static object? MaterializeTasks(object? source)
    {
        if (JsRuntime.IsNullish(source)) ThrowArgumentNull("tasks");
        if (JsRuntime.IsArray(source)) return source;
        var iterator = JsRuntime.Iterator(source);
        var result = JsRuntime.NewArray();
        var count = 0;
        try
        {
            while (true)
            {
                var step = JsRuntime.Next(iterator);
                if (JsRuntime.GetBoolean(step, "done")) break;
                JsRuntime.SetIndex(result, count, JsRuntime.Get(step, "value"));
                count = count + 1;
            }
        }
        finally
        {
            JsRuntime.CloseIterator(iterator);
        }
        return result;
    }

    private static object CreateCancellationToken(object? source)
    {
        var token = JsRuntime.NewObject();
        JsRuntime.Set(token, "$source", source);
        return token;
    }

    private static object CreateTokenRegistration(object? source, object? entry)
    {
        var registration = JsRuntime.NewObject();
        JsRuntime.Set(registration, "$source", source);
        JsRuntime.Set(registration, "$entry", entry);
        return registration;
    }

    private static bool IsTokenCancelled(object? token)
    {
        var t = Deref(token);
        if (JsRuntime.IsNullish(t)) return false;
        var source = JsRuntime.Get(t, "$source");
        return JsRuntime.IsNotNullish(source) && JsRuntime.GetBoolean(source, "$cancelled");
    }

    private static object? CancelSource(object? source, bool throwOnFirstException)
    {
        var s = EnsureNotNull(Deref(source));
        if (JsRuntime.GetBoolean(s, "$disposed")) ThrowDisposed();
        if (JsRuntime.GetBoolean(s, "$cancelled")) return JsRuntime.Undefined();
        JsRuntime.SetBoolean(s, "$cancelled", true);
        var timer = JsRuntime.Get(s, "$timerId");
        if (JsRuntime.IsNotNullish(timer)) JsRuntime.ClearTimeout(timer);
        JsRuntime.Set(s, "$timerId", null);
        var callbacks = JsRuntime.Get(s, "$callbacks");
        JsRuntime.Set(s, "$callbacks", JsRuntime.NewArray());
        if (JsRuntime.IsNullish(callbacks)) return JsRuntime.Undefined();
        var count = JsRuntime.Length(callbacks);
        var errors = JsRuntime.NewArray();
        for (var i = count - 1; i >= 0; i--)
        {
            var entry = JsRuntime.GetIndex(callbacks, i);
            if (JsRuntime.IsNullish(entry) || !JsRuntime.GetBoolean(entry, "$active")) continue;
            JsRuntime.SetBoolean(entry, "$active", false);
            var kind = JsRuntime.Get(entry, "$kind");
            if (JsRuntime.IsNotNullish(kind) && SharpJs.Web.String.Equal(JsRuntime.GetText(entry, "$kind"), "task"))
            {
                var pending = JsRuntime.Get(entry, "$task");
                var timerId = JsRuntime.Get(pending, "$timerId");
                if (JsRuntime.IsNotNullish(timerId)) JsRuntime.ClearTimeout(timerId);
                FailTask(pending, CreateCancellationError(true, "A task was canceled.", JsRuntime.Get(entry, "$token")), true);
                continue;
            }
            var callback = JsRuntime.Get(entry, "$callback");
            if (JsRuntime.IsNullish(callback)) continue;
            try
            {
                JsRuntime.Invoke1(callback, JsRuntime.Get(entry, "$state"));
            }
            catch (Exception error)
            {
                if (throwOnFirstException) throw;
                JsRuntime.SetIndex(errors, JsRuntime.Length(errors), error);
            }
        }
        if (JsRuntime.Length(errors) != 0)
        {
            var types = new SharpJs.Web.Array<string>();
            types.Push("System.AggregateException");
            types.Push("System.Exception");
            types.Push("System.Object");
            var aggregate = CreateException(types, "One or more errors occurred.", JsRuntime.GetIndex(errors, 0), null);
            JsRuntime.Set(aggregate, "$innerExceptions", errors);
            throw JsRuntime.AsException(aggregate);
        }
        return JsRuntime.Undefined();
    }

    private static object? CancelAfterSource(object? source, int milliseconds)
    {
        var s = EnsureNotNull(Deref(source));
        if (JsRuntime.GetBoolean(s, "$disposed")) ThrowDisposed();
        if (milliseconds < -1) ThrowArgument("millisecondsDelay");
        if (JsRuntime.GetBoolean(s, "$cancelled")) return JsRuntime.Undefined();
        var previous = JsRuntime.Get(s, "$timerId");
        if (JsRuntime.IsNotNullish(previous)) JsRuntime.ClearTimeout(previous);
        JsRuntime.Set(s, "$timerId", null);
        if (milliseconds == -1) return JsRuntime.Undefined();
        var timer = new Action<object?>(CancelAfterTimer);
        JsRuntime.Set(s, "$timerId", JsRuntime.SetTimeoutId(JsRuntime.BindReceiver(timer, s), milliseconds));
        return JsRuntime.Undefined();
    }

    private static void CancelAfterTimer(object? source)
    {
        var s = Deref(source);
        if (JsRuntime.IsNullish(s) || JsRuntime.GetBoolean(s, "$disposed") || JsRuntime.GetBoolean(s, "$cancelled")) return;
        CancelSource(s, false);
    }

    private static void RegisterTaskCancellation(object? token, object? task)
    {
        var t = Deref(token);
        if (JsRuntime.IsNullish(t)) return;
        var source = JsRuntime.Get(t, "$source");
        if (JsRuntime.IsNullish(source)) return;
        if (JsRuntime.GetBoolean(source, "$disposed")) ThrowDisposed();
        var entry = JsRuntime.NewObject();
        JsRuntime.SetBoolean(entry, "$active", true);
        JsRuntime.Set(entry, "$kind", "task");
        JsRuntime.Set(entry, "$task", task);
        JsRuntime.Set(entry, "$token", t);
        if (JsRuntime.GetBoolean(source, "$cancelled"))
        {
            JsRuntime.SetBoolean(entry, "$active", false);
            FailTask(task, CreateCancellationError(true, "A task was canceled.", t), true);
            return;
        }
        var callbacks = JsRuntime.Get(source, "$callbacks");
        JsRuntime.SetIndex(callbacks, JsRuntime.Length(callbacks), entry);
    }

    private static object? RejectedTask(object? error, bool canceled)
    {
        var task = CreateTask();
        FailTask(task, error, canceled);
        return task;
    }

    private static object CreateCancellationError(bool taskCanceled, string message, object? token = null)
    {
        var types = new SharpJs.Web.Array<string>();
        if (taskCanceled) types.Push("System.Threading.Tasks.TaskCanceledException");
        types.Push("System.OperationCanceledException");
        types.Push("System.SystemException");
        types.Push("System.Exception");
        types.Push("System.Object");
        var error = CreateException(types, message, null, null);
        if (token is not null) JsRuntime.Set(error, "$cancellationToken", token);
        return error;
    }

    private static void ThrowCanceled(bool taskCanceled, string message) =>
        throw JsRuntime.AsException(CreateCancellationError(taskCanceled, message));

    private static object CreateDisposedError()
    {
        var types = new SharpJs.Web.Array<string>();
        types.Push("System.ObjectDisposedException");
        types.Push("System.InvalidOperationException");
        types.Push("System.SystemException");
        types.Push("System.Exception");
        types.Push("System.Object");
        return CreateException(types, "Cannot access a disposed object.", null, null);
    }

    private static void ThrowArgument(string parameter)
    {
        var types = new SharpJs.Web.Array<string>();
        types.Push("System.ArgumentOutOfRangeException");
        types.Push("System.ArgumentException");
        types.Push("System.SystemException");
        types.Push("System.Exception");
        types.Push("System.Object");
        throw JsRuntime.AsException(CreateException(types, "Value was invalid.", null, parameter));
    }

    private static void ThrowArgumentNull(string parameter)
    {
        var types = new SharpJs.Web.Array<string>();
        types.Push("System.ArgumentNullException");
        types.Push("System.ArgumentException");
        types.Push("System.SystemException");
        types.Push("System.Exception");
        types.Push("System.Object");
        throw JsRuntime.AsException(CreateException(types, "Value cannot be null.", null, parameter));
    }

    private static void ThrowArgumentValue(string message)
    {
        var types = new SharpJs.Web.Array<string>();
        types.Push("System.ArgumentException");
        types.Push("System.SystemException");
        types.Push("System.Exception");
        types.Push("System.Object");
        throw JsRuntime.AsException(CreateException(types, message, null, null));
    }

    private static void ThrowDisposed() => throw JsRuntime.AsException(CreateDisposedError());
}
