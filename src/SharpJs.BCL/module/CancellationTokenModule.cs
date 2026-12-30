using SharpJs.BCL.Contracts;
using SharpJs.Web;

namespace SharpJs.BCL;

/// <summary>System.Threading.CancellationToken / CancellationTokenSource / CancellationTokenRegistration 绑定。</summary>
[Jazor(Op.Allowed, "System.Threading.CancellationToken")]
[Jazor(Op.Allowed, "System.Threading.CancellationTokenSource")]
[Jazor(Op.Allowed, "System.Threading.CancellationTokenRegistration")]
[SharpJs.Web.Chunk("bcl/CancellationTokenModule.js")]
internal static class CancellationTokenModule
{
    private const string IdentityCase = "language:async-iterators/TokenIdentity.cs";
    private const string CallbackCase = "language:async-iterators/TokenCallbacks.cs";
    private const string LinkCase = "language:async-iterators/LinkedTokens.cs";

    // 同一来源的所有令牌复用不可变载体。object 重载还需核实装箱类型。
    [Jazor(Op.Import, "bool System.Threading.CancellationToken::op_Equality(System.Threading.CancellationToken, System.Threading.CancellationToken)", DifferentialCase = IdentityCase)]
    [Jazor(Op.Import, "instance bool System.Threading.CancellationToken::Equals(System.Threading.CancellationToken)", DifferentialCase = IdentityCase)]
    public static bool TokenEquals(object? token, object? other) => RuntimeModule.ScalarEquals(token, other);

    [Jazor(Op.Import, "bool System.Threading.CancellationToken::op_Inequality(System.Threading.CancellationToken, System.Threading.CancellationToken)", DifferentialCase = IdentityCase)]
    public static bool TokenNotEquals(object? token, object? other) => !TokenEquals(token, other);

    [Jazor(Op.Import, "instance bool System.Threading.CancellationToken::Equals(object)", DifferentialCase = IdentityCase)]
    public static bool TokenEqualsObject(object? token, object? other) =>
        RuntimeModule.ScalarEqualsObject(token, other, "System.Threading.CancellationToken");

    [Jazor(Op.Import, "instance System.Threading.CancellationTokenRegistration System.Threading.CancellationToken::Register(System.Action)",
        DifferentialCase = "language:async-iterators/Cancellation.cs")]
    public static object? Register(object? token, object? callback) => RegisterState(token, callback, null);

    [Jazor(Op.Import, "instance void System.Threading.CancellationTokenRegistration::Dispose()",
        DifferentialCase = "language:async-iterators/Cancellation.cs")]
    public static void DisposeRegistration(object? registration) => Unregister(registration);

    [Jazor(Op.Import, "instance void System.Threading.CancellationTokenSource::Cancel()",
        DifferentialCase = "language:async-iterators/Cancellation.cs")]
    public static void Cancel(object? source) => CancelWithException(source, false);

    // 令牌的等价关系只取决于来源。每个 source 只创建一个不可变载体，
    // 默认值和 bool 构造器也分别复用未取消与已取消的两个来源。
    private static object? _noneToken;

    private static object? _canceledToken;

    private static object? _emptyRegistration;

    [Jazor(Op.Import, "System.Threading.CancellationToken System.Threading.CancellationToken::get_None()",
        DefaultValueFor = "System.Threading.CancellationToken",
        DifferentialCase = "language:async-iterators/Cancellation.cs")]
    public static object GetNone() => _noneToken ??= CreateCancellationToken(null);

    [Jazor(Op.Import, "instance void System.Threading.CancellationToken::.ctor(bool)", DifferentialCase = IdentityCase)]
    public static object CreateToken(bool canceled)
    {
        if (!canceled) return GetNone();
        if (_canceledToken is not null) return _canceledToken;
        var source = JsRuntime.NewObject();
        JsRuntime.SetBoolean(source, "$cancelled", true);
        return _canceledToken = CreateCancellationToken(source);
    }

    [Jazor(Op.Import, "instance System.Threading.CancellationToken System.OperationCanceledException::get_CancellationToken()", DifferentialCase = IdentityCase)]
    public static object? ExceptionToken(object? error) =>
        JsRuntime.Get(RuntimeModule.EnsureNotNull(error), "$cancellationToken") ?? GetNone();

    [Jazor(Op.Import, "instance int32 System.Threading.CancellationToken::GetHashCode()", DifferentialCase = IdentityCase)]
    public static int TokenHash(object? token) => RuntimeModule.IdentityHash(RuntimeModule.Deref(token)!);

    internal static object? TokenSource(object? value) =>
        JsRuntime.IsNullish(value) ? null : JsRuntime.Get(value, "$source");

    internal static bool Requested(object? source) =>
        JsRuntime.IsNotNullish(source) && JsRuntime.GetBoolean(source, "$cancelled");

    [Jazor(Op.Import, "instance bool System.Threading.CancellationToken::get_IsCancellationRequested()",
        DifferentialCase = "language:async-iterators/Cancellation.cs")]
    public static bool IsCancellationRequested(object? token) => Requested(TokenSource(RuntimeModule.Deref(token)));

    [Jazor(Op.Import, "instance bool System.Threading.CancellationToken::get_CanBeCanceled()",
        DifferentialCase = "language:async-iterators/Cancellation.cs")]
    public static bool CanBeCanceled(object? token) => JsRuntime.IsNotNullish(TokenSource(RuntimeModule.Deref(token)));

    [Jazor(Op.Import, "instance void System.Threading.CancellationToken::ThrowIfCancellationRequested()",
        DifferentialCase = "language:audit/async/CancellationThrow.cs")]
    public static void ThrowIfCancellationRequested(object? token)
    {
        var value = RuntimeModule.Deref(token);
        if (Requested(TokenSource(value)))
            throw JsRuntime.AsException(CreateCancellationError(false, "The operation was canceled.", value));
    }

    /// <summary>令牌注册和延时任务共享同一条回调队列。已取消时在注册点同步执行，随后返回空注册。</summary>
    [Jazor(Op.Import, "instance System.Threading.CancellationTokenRegistration System.Threading.CancellationToken::Register(System.Action<object>, object)",
        DifferentialCase = "language:async-iterators/Cancellation.cs")]
    public static object? RegisterState(object? token, object? callback, object? state)
    {
        if (JsRuntime.IsNullish(callback)) throw new ArgumentNullException("callback");
        var source = TokenSource(RuntimeModule.Deref(token));
        if (JsRuntime.IsNullish(source)) return DefaultRegistration();
        // Dispose 不使先前取得的令牌失效。已取消再释放的源仍然会同步运行新注册的回调。
        if (JsRuntime.GetBoolean(source, "$cancelled"))
        {
            JsRuntime.Invoke1(callback, state);
            return DefaultRegistration();
        }
        if (JsRuntime.GetBoolean(source, "$disposed")) return DefaultRegistration();
        return AddTokenCallback(source, callback, state);
    }

    internal static object AddTokenCallback(object? source, object? callback, object? state)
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
    [Jazor(Op.Import, "instance bool System.Threading.CancellationTokenRegistration::Unregister()", DifferentialCase = CallbackCase)]
    public static bool Unregister(object? registration)
    {
        var r = RuntimeModule.Deref(registration);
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

    [Jazor(Op.Import, "instance System.Threading.CancellationToken System.Threading.CancellationTokenRegistration::get_Token()", DifferentialCase = CallbackCase)]
    public static object? RegisteredToken(object? registration)
    {
        var entry = RuntimeModule.Deref(registration);
        var source = JsRuntime.IsNullish(entry) ? null : JsRuntime.Get(entry, "$source");
        return JsRuntime.IsNullish(source) ? GetNone() : JsRuntime.Get(source, "$token");
    }

    // default(CancellationTokenRegistration) 与 new CancellationTokenRegistration() 都编译为 initobj：值类型的隐式
    // 无参构造没有 MethodDef。用它的规范签名声明一条普通成员映射并登记为默认值工厂。空注册是一个合法的
    // “无可撤销回调”值：Register 在已取消或已释放的源上同样返回它，Dispose 对它是无操作。
    [Jazor(Op.Import, "instance void System.Threading.CancellationTokenRegistration::.ctor()",
        DefaultValueFor = "System.Threading.CancellationTokenRegistration",
        DifferentialCase = "AsyncExt.RegistrationDefault")]
    public static object DefaultRegistration() => _emptyRegistration ??= JsRuntime.NewObject();

    [Jazor(Op.Import, "instance void System.Threading.CancellationTokenSource::.ctor()",
        DifferentialCase = "language:async-iterators/Cancellation.cs")]
    public static object? CreateSource()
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

    /// <summary>复用普通注册的同步取消、倒序通知与注销语义。子源有独立令牌，不能反向取消父源。</summary>
    [Jazor(Op.Import, "System.Threading.CancellationTokenSource System.Threading.CancellationTokenSource::CreateLinkedTokenSource(System.Threading.CancellationToken)",
        DifferentialCase = LinkCase)]
    public static unsafe object? LinkToken(object? token)
    {
        var linked = CreateSource();
        JsRuntime.Set(linked, "$firstLink", RegisterState(token, JsRuntime.Function(&Cancel), linked));
        return linked;
    }

    [Jazor(Op.Import, "System.Threading.CancellationTokenSource System.Threading.CancellationTokenSource::CreateLinkedTokenSource(System.Threading.CancellationToken, System.Threading.CancellationToken)",
        DifferentialCase = LinkCase)]
    public static unsafe object? LinkTokens(object? first, object? second)
    {
        var linked = LinkToken(first);
        JsRuntime.Set(linked, "$secondLink", RegisterState(second, JsRuntime.Function(&Cancel), linked));
        return linked;
    }

    [Jazor(Op.Import, "instance void System.Threading.CancellationTokenSource::.ctor(int32)",
        DifferentialCase = "language:async-iterators/Cancellation.cs")]
    public static object? CreateSourceDelay(int milliseconds)
    {
        var source = CreateSource();
        // 零延时构造立即取消，CancelAfter(0) 则保留计时器调度语义。
        if (milliseconds == 0) JsRuntime.SetBoolean(source, "$cancelled", true);
        else CancelAfter(source, milliseconds);
        return source;
    }

    [Jazor(Op.Import, "instance System.Threading.CancellationToken System.Threading.CancellationTokenSource::get_Token()",
        DifferentialCase = "language:async-iterators/Cancellation.cs")]
    public static object? GetSourceToken(object? source)
    {
        var s = RuntimeModule.EnsureNotNull(RuntimeModule.Deref(source));
        if (JsRuntime.GetBoolean(s, "$disposed")) ThrowDisposed();
        return JsRuntime.Get(s, "$token");
    }

    [Jazor(Op.Import, "instance void System.Threading.CancellationTokenSource::Dispose()",
        DifferentialCase = "language:async-iterators/Cancellation.cs")]
    public static void DisposeSource(object? source)
    {
        var s = RuntimeModule.EnsureNotNull(RuntimeModule.Deref(source));
        // 解除父源对已释放子源的持有。正在进行的取消在调用每一个回调前还会核实注册状态。
        Unlink(s, "$firstLink");
        Unlink(s, "$secondLink");
        ClearTimer(s);
        JsRuntime.SetBoolean(s, "$disposed", true);
        JsRuntime.Set(s, "$callbacks", null);
    }

    private static void Unlink(object? source, string key)
    {
        var registration = JsRuntime.Get(source, key);
        if (JsRuntime.IsNullish(registration)) return;
        Unregister(registration);
        JsRuntime.Set(source, key, null);
    }

    [Jazor(Op.Import, "instance bool System.Threading.CancellationTokenSource::get_IsCancellationRequested()",
        DifferentialCase = "language:async-iterators/Cancellation.cs")]
    public static bool IsSourceCancellationRequested(object? source)
    {
        var s = RuntimeModule.EnsureNotNull(RuntimeModule.Deref(source));
        return JsRuntime.GetBoolean(s, "$cancelled");
    }

    [Jazor(Op.Import, "instance System.Threading.Tasks.Task System.Threading.CancellationTokenSource::CancelAsync()",
        DifferentialCase = CallbackCase)]
    public static unsafe object? CancelAsync(object? source)
    {
        var s = RuntimeModule.EnsureNotNull(RuntimeModule.Deref(source));
        if (JsRuntime.GetBoolean(s, "$disposed")) return TaskModule.RejectedTask(CreateDisposedError(), false);
        // 请求状态在返回前可见。只有第一次调用等待已登记的回调，异常由它的任务传递。
        var callbacks = BeginCancellation(s);
        if (JsRuntime.IsNullish(callbacks)) return TaskModule.CreateCompletedTask();
        var task = TaskModule.CreateTask();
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
            TaskModule.ResolveTask(task, JsRuntime.Undefined());
        }
        catch (Exception error) { TaskModule.RejectTask(task, error); }
    }

    private static object CreateCancellationToken(object? source)
    {
        var token = JsRuntime.NewObject();
        JsRuntime.Set(token, "$source", source);
        return token;
    }

    [Jazor(Op.Import, "instance void System.Threading.CancellationTokenSource::Cancel(bool)",
        DifferentialCase = "language:async-iterators/Cancellation.cs")]
    public static void CancelWithException(object? source, bool throwOnFirstException)
    {
        var s = RuntimeModule.EnsureNotNull(RuntimeModule.Deref(source));
        if (JsRuntime.GetBoolean(s, "$disposed")) ThrowDisposed();
        var callbacks = BeginCancellation(s);
        if (JsRuntime.IsNotNullish(callbacks)) InvokeCancellationCallbacks(callbacks, throwOnFirstException);
    }

    internal static void ClearTimer(object? owner)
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
            var aggregate = ExceptionModule.CreateException(types, "One or more errors occurred.", JsRuntime.GetIndex(errors, 0), null);
            JsRuntime.Set(aggregate, "$innerExceptions", errors);
            throw JsRuntime.AsException(aggregate);
        }
    }

    [Jazor(Op.Import, "instance void System.Threading.CancellationTokenSource::CancelAfter(int32)",
        DifferentialCase = "language:async-iterators/Cancellation.cs")]
    public static unsafe void CancelAfter(object? source, int milliseconds)
    {
        var s = RuntimeModule.EnsureNotNull(RuntimeModule.Deref(source));
        TaskModule.ValidateDelay(milliseconds);
        if (JsRuntime.GetBoolean(s, "$disposed")) ThrowDisposed();
        if (JsRuntime.GetBoolean(s, "$cancelled")) return;
        ClearTimer(s);
        if (milliseconds == -1) return;
        var timer = JsRuntime.Function(&CancelAfterTimer);
        JsRuntime.Set(s, "$timerId", JsRuntime.SetTimeoutId(JsRuntime.BindReceiver(timer, s), milliseconds));
    }

    private static void CancelAfterTimer(object? source)
    {
        var s = RuntimeModule.Deref(source);
        if (JsRuntime.IsNullish(s) || JsRuntime.GetBoolean(s, "$disposed") || JsRuntime.GetBoolean(s, "$cancelled")) return;
        Cancel(s);
    }

    internal static object CreateCancellationError(bool taskCanceled, string message, object? token)
    {
        var types = new SharpJs.Web.Array<string>();
        if (taskCanceled) types.Push("System.Threading.Tasks.TaskCanceledException");
        types.Push("System.OperationCanceledException");
        types.Push("System.SystemException");
        types.Push("System.Exception");
        types.Push("System.Object");
        var error = ExceptionModule.CreateException(types, message, null, null);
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
        return ExceptionModule.CreateException(types, "Cannot access a disposed object.", null, null);
    }

    private static void ThrowDisposed() => throw JsRuntime.AsException(CreateDisposedError());
}
