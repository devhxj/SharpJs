using SharpJs.Bindings;
using SharpJs.Web;

namespace SharpJs.Runtime;

public static partial class RuntimeModule
{
    // 令牌的等价关系只取决于来源。每个 source 只创建一个不可变载体，
    // 默认值和 bool 构造器也分别复用未取消与已取消的两个来源。
    private static object? _noneToken;
    private static object? _canceledToken;
    private static object? _emptyRegistration;

    public static object GetCancellationTokenNone() => _noneToken ??= CreateCancellationToken(null);

    public static object NewCancellationToken(bool canceled)
    {
        if (!canceled) return GetCancellationTokenNone();
        if (_canceledToken is not null) return _canceledToken;
        var source = JsRuntime.NewObject();
        JsRuntime.SetBoolean(source, "$cancelled", true);
        return _canceledToken = CreateCancellationToken(source);
    }

    public static object? CancellationErrorToken(object? error) =>
        JsRuntime.Get(EnsureNotNull(error), "$cancellationToken") ?? GetCancellationTokenNone();

    public static int TokenHash(object? token) => IdentityHash(Deref(token)!);

    private static object? TokenSource(object? value) =>
        JsRuntime.IsNullish(value) ? null : JsRuntime.Get(value, "$source");

    private static bool Requested(object? source) =>
        JsRuntime.IsNotNullish(source) && JsRuntime.GetBoolean(source, "$cancelled");

    public static bool IsCancellationRequested(object? token) => Requested(TokenSource(Deref(token)));

    public static bool CanBeCanceled(object? token) => JsRuntime.IsNotNullish(TokenSource(Deref(token)));

    public static object? ThrowIfCancellationRequested(object? token)
    {
        var value = Deref(token);
        if (Requested(TokenSource(value)))
            throw JsRuntime.AsException(CreateCancellationError(false, "The operation was canceled.", value));
        return JsRuntime.Undefined();
    }

    /// <summary>令牌注册和延时任务共享同一条回调队列。已取消时在注册点同步执行，随后返回空注册。</summary>
    public static object? RegisterTokenCallback(object? token, object? callback, object? state)
    {
        if (JsRuntime.IsNullish(callback)) throw new ArgumentNullException("callback");
        var source = TokenSource(Deref(token));
        if (JsRuntime.IsNullish(source)) return DefaultCancellationTokenRegistration();
        // Dispose 不使先前取得的令牌失效。已取消再释放的源仍然会同步运行新注册的回调。
        if (JsRuntime.GetBoolean(source, "$cancelled"))
        {
            JsRuntime.Invoke1(callback, state);
            return DefaultCancellationTokenRegistration();
        }
        if (JsRuntime.GetBoolean(source, "$disposed")) return DefaultCancellationTokenRegistration();
        return AddTokenCallback(source, callback, state);
    }

    private static object AddTokenCallback(object? source, object? callback, object? state)
    {
        var callbacks = JsRuntime.Get(source, "$callbacks");
        if (JsRuntime.IsNullish(callbacks))
        {
            callbacks = new Set<object?>();
            JsRuntime.Set(source, "$callbacks", callbacks);
        }
        var entry = JsRuntime.NewObject();
        JsRuntime.Set(entry, "$source", source);
        JsRuntime.Set(entry, "$callback", callback);
        JsRuntime.Set(entry, "$state", state);
        JsRuntime.SetAdd(callbacks, entry);
        return entry;
    }

    /// <summary>注册值的所有副本共享注销状态。解除捕获的回调和参数后仍能取得原始令牌。</summary>
    public static bool UnregisterTokenCallback(object? registration)
    {
        var r = Deref(registration);
        if (JsRuntime.IsNullish(r) || JsRuntime.IsNullish(JsRuntime.Get(r, "$callback"))) return false;
        var callbacks = JsRuntime.Get(JsRuntime.Get(r, "$source"), "$callbacks");
        if (JsRuntime.IsNotNullish(callbacks)) JsRuntime.SetDelete(callbacks, r);
        ReleaseCallback(r);
        return true;
    }

    private static void ReleaseCallback(object? registration)
    {
        JsRuntime.Set(registration, "$callback", null);
        JsRuntime.Set(registration, "$state", null);
    }

    public static object? RegistrationToken(object? registration)
    {
        var entry = Deref(registration);
        var source = JsRuntime.IsNullish(entry) ? null : JsRuntime.Get(entry, "$source");
        return JsRuntime.IsNullish(source) ? GetCancellationTokenNone() : JsRuntime.Get(source, "$token");
    }

    public static object DefaultCancellationTokenRegistration() => _emptyRegistration ??= JsRuntime.NewObject();

    public static object? CreateCancellationTokenSource()
    {
        var source = JsRuntime.NewObject();
        JsRuntime.Set(source, "$kind", "CancellationTokenSource");
        JsRuntime.SetBoolean(source, "$cancelled", false);
        JsRuntime.SetBoolean(source, "$disposed", false);
        JsRuntime.Set(source, "$timerId", null);
        JsRuntime.Set(source, "$callbacks", null);
        JsRuntime.Set(source, "$token", CreateCancellationToken(source));
        return source;
    }

    public static object? CreateCancellationTokenSourceWithDelay(int milliseconds)
    {
        var source = CreateCancellationTokenSource();
        // 零延时构造立即取消，CancelAfter(0) 则保留计时器调度语义。
        if (milliseconds == 0) JsRuntime.SetBoolean(source, "$cancelled", true);
        else CancelAfterSource(source, milliseconds);
        return source;
    }

    public static object? GetCancellationTokenSourceToken(object? source)
    {
        var s = EnsureNotNull(Deref(source));
        if (JsRuntime.GetBoolean(s, "$disposed")) ThrowDisposed();
        return JsRuntime.Get(s, "$token");
    }

    public static object? CancelCancellationTokenSource(object? source)
        => CancelSource(source, false);

    public static object? CancelCancellationTokenSourceWithException(object? source, bool throwOnFirstException)
        => CancelSource(source, throwOnFirstException);

    public static object? CancelAfterCancellationTokenSource(object? source, int milliseconds)
        => CancelAfterSource(source, milliseconds);

    public static object? DisposeCancellationTokenSource(object? source)
    {
        var s = EnsureNotNull(Deref(source));
        ClearTimer(s);
        JsRuntime.SetBoolean(s, "$disposed", true);
        JsRuntime.Set(s, "$callbacks", null);
        return JsRuntime.Undefined();
    }

    public static bool IsCancellationTokenSourceCancellationRequested(object? source)
    {
        var s = EnsureNotNull(Deref(source));
        return JsRuntime.GetBoolean(s, "$cancelled");
    }

    public static unsafe object? CancelCancellationTokenSourceAsync(object? source)
    {
        var s = EnsureNotNull(Deref(source));
        if (JsRuntime.GetBoolean(s, "$disposed")) return RejectedTask(CreateDisposedError(), false);
        // 请求状态在返回前可见。只有第一次调用等待已登记的回调，异常由它的任务传递。
        var callbacks = BeginCancellation(s);
        if (JsRuntime.IsNullish(callbacks)) return CreateCompletedTask();
        var task = CreateTask();
        JsRuntime.Set(task, "$callbacks", callbacks);
        JsRuntime.QueueMicrotask(JsRuntime.BindReceiver(JsRuntime.Function(&CompleteCancellation), task));
        return task;
    }

    private static void CompleteCancellation(object? task)
    {
        var callbacks = JsRuntime.Get(task, "$callbacks");
        JsRuntime.Set(task, "$callbacks", null);
        try
        {
            InvokeCancellationCallbacks(callbacks, false);
            ResolveTask(task, JsRuntime.Undefined());
        }
        catch (Exception error) { RejectTask(task, error); }
    }

    [Jazor(Op.Import, "System.Threading.Tasks.Task System.Threading.Tasks.Task::Delay(int32, System.Threading.CancellationToken)", DifferentialCase = "language:async-iterators/TokenCallbacks.cs")]
    public static unsafe object? DelayTaskWithCancellation(int milliseconds, object? token)
    {
        ValidateDelay(milliseconds);
        var value = Deref(token);
        var source = TokenSource(value);
        if (Requested(source)) return RejectedTask(CreateCancellationError(true, "A task was canceled.", value), true);
        if (JsRuntime.IsNullish(source) || JsRuntime.GetBoolean(source, "$disposed")) return StartDelay(milliseconds);
        if (milliseconds == 0) return CreateCompletedTask();
        var task = CreateTask();
        var registration = AddTokenCallback(source, JsRuntime.Function(&CancelDelay), task);
        JsRuntime.Set(task, "$registration", registration);
        if (milliseconds != -1)
            JsRuntime.Set(task, "$timerId", JsRuntime.SetTimeoutId(
                JsRuntime.BindReceiver(JsRuntime.Function(&CompleteDelay), task), milliseconds));
        return task;
    }

    // 延时与取消只有一方完成。到期后源不能继续持有任务，取消后宿主计时器也不能保活任务。
    private static void CompleteDelay(object? task)
    {
        UnregisterTokenCallback(JsRuntime.Get(task, "$registration"));
        JsRuntime.Set(task, "$registration", null);
        JsRuntime.Set(task, "$timerId", null);
        ResolveTask(task, JsRuntime.Undefined());
    }

    private static void CancelDelay(object? task)
    {
        var token = RegistrationToken(JsRuntime.Get(task, "$registration"));
        JsRuntime.Set(task, "$registration", null);
        ClearTimer(task);
        FailTask(task, CreateCancellationError(true, "A task was canceled.", token), true);
    }

    [Jazor(Op.Import, "System.Threading.Tasks.Task System.Threading.Tasks.Task::WhenAll(System.ReadOnlySpan<System.Threading.Tasks.Task>)", DifferentialCase = "language:async-iterators/TaskWhenAll.cs")]
    [Jazor(Op.Import, "generic<1> System.Threading.Tasks.Task<TResult[]> System.Threading.Tasks.Task::WhenAll(System.ReadOnlySpan<System.Threading.Tasks.Task<TResult>>)", DifferentialCase = "language:async-iterators/TaskWhenAll.cs")]
    public static object? WhenAllSpan(object? span) => WhenAllCore(SpanTasks(span));

    [Jazor(Op.Import, "System.Threading.Tasks.Task System.Threading.Tasks.Task::WhenAll(System.Collections.Generic.IEnumerable<System.Threading.Tasks.Task>)", DifferentialCase = "language:async-iterators/TaskWhenAll.cs")]
    [Jazor(Op.Import, "generic<1> System.Threading.Tasks.Task<TResult[]> System.Threading.Tasks.Task::WhenAll(System.Collections.Generic.IEnumerable<System.Threading.Tasks.Task<TResult>>)", DifferentialCase = "language:async-iterators/TaskWhenAll.cs")]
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
        if (JsRuntime.IsNullish(source)) throw new ArgumentNullException("tasks");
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

    private static object? CancelSource(object? source, bool throwOnFirstException)
    {
        var s = EnsureNotNull(Deref(source));
        if (JsRuntime.GetBoolean(s, "$disposed")) ThrowDisposed();
        var callbacks = BeginCancellation(s);
        if (JsRuntime.IsNotNullish(callbacks)) InvokeCancellationCallbacks(callbacks, throwOnFirstException);
        return JsRuntime.Undefined();
    }

    private static void ClearTimer(object? owner)
    {
        var timer = JsRuntime.Get(owner, "$timerId");
        if (JsRuntime.IsNotNullish(timer)) JsRuntime.ClearTimeout(timer);
        JsRuntime.Set(owner, "$timerId", null);
    }

    private static object? BeginCancellation(object? source)
    {
        if (JsRuntime.GetBoolean(source, "$cancelled")) return null;
        JsRuntime.SetBoolean(source, "$cancelled", true);
        ClearTimer(source);
        var callbacks = JsRuntime.Get(source, "$callbacks");
        JsRuntime.Set(source, "$callbacks", null);
        return JsRuntime.IsNullish(callbacks) || JsRuntime.SetSize(callbacks) == 0 ? null : JsRuntime.SnapshotIterable(callbacks);
    }

    // Set 中按插入顺序保存注册。取消时倒序读取快照，每一步仍需核实该项没有被更早的回调注销。
    private static void InvokeCancellationCallbacks(object? callbacks, bool throwOnFirstException)
    {
        var errors = JsRuntime.NewArray();
        for (var i = JsRuntime.Length(callbacks) - 1; i >= 0; i--)
        {
            var entry = JsRuntime.GetIndex(callbacks, i);
            var callback = JsRuntime.Get(entry, "$callback");
            if (JsRuntime.IsNullish(callback)) continue;
            var state = JsRuntime.Get(entry, "$state");
            ReleaseCallback(entry);
            try
            {
                JsRuntime.Invoke1(callback, state);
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
    }

    private static unsafe object? CancelAfterSource(object? source, int milliseconds)
    {
        var s = EnsureNotNull(Deref(source));
        ValidateDelay(milliseconds);
        if (JsRuntime.GetBoolean(s, "$disposed")) ThrowDisposed();
        if (JsRuntime.GetBoolean(s, "$cancelled")) return JsRuntime.Undefined();
        ClearTimer(s);
        if (milliseconds == -1) return JsRuntime.Undefined();
        var timer = JsRuntime.Function(&CancelAfterTimer);
        JsRuntime.Set(s, "$timerId", JsRuntime.SetTimeoutId(JsRuntime.BindReceiver(timer, s), milliseconds));
        return JsRuntime.Undefined();
    }

    private static void CancelAfterTimer(object? source)
    {
        var s = Deref(source);
        if (JsRuntime.IsNullish(s) || JsRuntime.GetBoolean(s, "$disposed") || JsRuntime.GetBoolean(s, "$cancelled")) return;
        CancelSource(s, false);
    }

    /// <summary>四个 FromCanceled 工厂都要求令牌已经取消。异常保留原令牌，完成状态区别于 FromException。</summary>
    [Jazor(Op.Import, "System.Threading.Tasks.Task System.Threading.Tasks.Task::FromCanceled(System.Threading.CancellationToken)", DifferentialCase = "language:async-iterators/ValueTaskStates.cs")]
    [Jazor(Op.Import, "generic<1> System.Threading.Tasks.Task<TResult> System.Threading.Tasks.Task::FromCanceled(System.Threading.CancellationToken)", DifferentialCase = "language:async-iterators/ValueTaskStates.cs")]
    [Jazor(Op.Import, "System.Threading.Tasks.ValueTask System.Threading.Tasks.ValueTask::FromCanceled(System.Threading.CancellationToken)", DifferentialCase = "language:async-iterators/ValueTaskStates.cs")]
    [Jazor(Op.Import, "generic<1> System.Threading.Tasks.ValueTask<TResult> System.Threading.Tasks.ValueTask::FromCanceled(System.Threading.CancellationToken)", DifferentialCase = "language:async-iterators/ValueTaskStates.cs")]
    public static object? TaskFromCanceled(object? token)
    {
        var value = Deref(token);
        if (!Requested(TokenSource(value))) throw new ArgumentOutOfRangeException("cancellationToken");
        return RejectedTask(CreateCancellationError(true, "A task was canceled.", value), true);
    }

    private static object? RejectedTask(object? error, bool canceled)
    {
        var task = CreateTask();
        FailTask(task, error, canceled);
        return task;
    }

    private static object CreateCancellationError(bool taskCanceled, string message, object? token)
    {
        var types = new SharpJs.Web.Array<string>();
        if (taskCanceled) types.Push("System.Threading.Tasks.TaskCanceledException");
        types.Push("System.OperationCanceledException");
        types.Push("System.SystemException");
        types.Push("System.Exception");
        types.Push("System.Object");
        var error = CreateException(types, message, null, null);
        JsRuntime.Set(error, "$cancellationToken", token);
        return error;
    }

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

    private static void ThrowDisposed() => throw JsRuntime.AsException(CreateDisposedError());
}
