using System.Threading;
using System.Threading.Tasks.Sources;
using SharpJs.BCL.Contracts;
using SharpJs.Web;

namespace SharpJs.BCL;

/// <summary>同一 JS 执行环境的逻辑状态。快照发布后不可修改，只有 AsyncLocal 写入才复制索引。</summary>
internal sealed class LogicalContext(Map<object, object?>? entries, bool suppressed = false) : IShapeObject
{
    public Map<object, object?>? Entries { get; } = entries;
    public bool Suppressed { get; } = suppressed;
}

/// <summary>逻辑环境在注册处捕获。调用地点分别由同步调用方、默认调度器或等待器决定。</summary>
internal enum CallbackDispatch { Caller, Default, Awaiter, Start }

/// <summary>一次注册独占的回调。调度器可为空，逻辑环境独立流动。</summary>
internal sealed class ResumeContext(LogicalContext? execution, SynchronizationContext? dispatcher, object callback) : IShapeObject
{
    public LogicalContext? Execution { get; } = execution;
    public SynchronizationContext? Dispatcher { get; } = dispatcher;
    public object Callback { get; } = callback;
}

/// <summary>同步上下文决定回调的投递地点，执行上下文保存 AsyncLocal 的值。两者可分别捕获。</summary>
/// <remarks>环境的动态作用域仅覆盖一次同步调用。不得跨 Promise 挂起点保留全局的当前值，
/// 否则另一条同时挂起的调用链会读到前一条链写入的值。</remarks>
[Jazor(Op.Allowed, "System.Threading.AsyncLocal<T>")]
[Jazor(Op.Allowed, "System.Threading.ExecutionContext")]
[Chunk("bcl/ContextModule.js")]
internal static partial class ContextModule
{
    private const string FlowCase = "language:audit/async/ExecutionFlow.cs";
    private const string DispatchCase = "language:audit/async/DispatchContext.cs";

    private static LogicalContext? Execution;
    private static SynchronizationContext? Dispatcher;
    private static LogicalContext? _empty;

    [Jazor(Op.Import, "instance void System.Threading.AsyncLocal<T>::.ctor()", DifferentialCase = FlowCase)]
    public static object NewLocal() => JsRuntime.NewObject();

    [Jazor(Op.Import, "instance T System.Threading.AsyncLocal<T>::get_Value()",
        Context = ImportContext.ResultDefault, DifferentialCase = FlowCase)]
    public static object? Read(object local, object? missing, int copy)
    {
        RuntimeModule.EnsureNotNull(local);
        var entries = Execution?.Entries;
        return entries != null && JsRuntime.HasKey(entries, local) ? entries[local] : missing;
    }

    [Jazor(Op.Import, RuntimeOp.SetAsyncLocal, "instance void System.Threading.AsyncLocal<T>::set_Value(T)", DifferentialCase = FlowCase)]
    public static void Write(object local, object? value)
    {
        RuntimeModule.EnsureNotNull(local);
        var entries = JsRuntime.CopyIndex(Execution?.Entries);
        JsRuntime.SetIdentity(entries, local, value);
        Execution = new LogicalContext(entries, IsFlowSuppressed());
    }

    [Jazor(Op.Import, "System.Threading.ExecutionContext System.Threading.ExecutionContext::Capture()", DifferentialCase = FlowCase)]
    public static LogicalContext? Capture() => IsFlowSuppressed() ? null : Execution ?? (_empty ??= new LogicalContext(null));

    /// <summary>一个工作项的逻辑作用域。复用 Worker 时不能把上个回调安装的调度器或 AsyncLocal 带给下个回调。</summary>
    internal static object? RunWorker(Map<object, object?>? entries, object? callback, object? state)
    {
        ThreadModule.EnterWorker(entries);
        return Invoke(entries == null ? null : new LogicalContext(entries), null, callback!, state, null);
    }

    [Jazor(Op.Import, "instance System.Threading.ExecutionContext System.Threading.ExecutionContext::CreateCopy()", DifferentialCase = FlowCase)]
    public static LogicalContext Copy(LogicalContext captured) => captured;

    [Jazor(Op.Import, "instance void System.Threading.ExecutionContext::Dispose()", DifferentialCase = FlowCase)]
    public static void Dispose(LogicalContext captured) { }

    [Jazor(Op.Import, "void System.Threading.ExecutionContext::Run(System.Threading.ExecutionContext, System.Threading.ContextCallback, object)",
        DifferentialCase = FlowCase)]
    public static void Run(LogicalContext captured, ContextCallback callback, object? state)
    {
        if (captured == null) throw new InvalidOperationException();
        Invoke(captured, Dispatcher, callback, state, null);
    }

    /// <summary>同步覆盖一次调用。即使回调更换了调度器、写入局部值或抛错，都须恢复调用方。</summary>
    private static object? Invoke(LogicalContext? execution, SynchronizationContext? dispatcher,
        object callback, object? state, object? argument)
    {
        var saved = Execution;
        var previous = Dispatcher;
        Execution = execution;
        Dispatcher = dispatcher;
        try { return JsRuntime.Invoke2(callback, state, argument); }
        finally
        {
            Execution = saved;
            Dispatcher = previous;
        }
    }

    [Jazor(Op.Import, "System.Threading.SynchronizationContext System.Threading.SynchronizationContext::get_Current()", DifferentialCase = DispatchCase)]
    public static SynchronizationContext? Current() => Dispatcher;

    [Jazor(Op.Import, RuntimeOp.SetSynchronizationContext,
        "void System.Threading.SynchronizationContext::SetSynchronizationContext(System.Threading.SynchronizationContext)", DifferentialCase = DispatchCase)]
    public static void Set(SynchronizationContext? dispatcher) => Dispatcher = dispatcher;

    [Jazor(Op.Import, "instance void System.Threading.SynchronizationContext::Send(System.Threading.SendOrPostCallback, object)", DifferentialCase = DispatchCase)]
    public static void Send(SynchronizationContext context, SendOrPostCallback callback, object? state)
    {
        RuntimeModule.EnsureNotNull(context);
        callback(state);
    }

    [Jazor(Op.Import, "instance void System.Threading.SynchronizationContext::Post(System.Threading.SendOrPostCallback, object)", DifferentialCase = DispatchCase)]
    public static void Post(SynchronizationContext context, SendOrPostCallback callback, object? state)
    {
        RuntimeModule.EnsureNotNull(context);
        Queue(callback, state, null);
    }

    [Jazor(Op.Import, "instance System.Threading.SynchronizationContext System.Threading.SynchronizationContext::CreateCopy()", DifferentialCase = DispatchCase)]
    public static SynchronizationContext CopyDispatcher(SynchronizationContext context)
    {
        RuntimeModule.EnsureNotNull(context);
        return new SynchronizationContext();
    }

    internal static unsafe void Queue(object callback, object? state, SynchronizationContext? target)
    {
        var work = new ResumeContext(IsFlowSuppressed() ? null : Execution, target, JsRuntime.BindReceiver(callback, state));
        JsRuntime.QueueMicrotask(JsRuntime.BindReceiver(JsRuntime.Function<ResumeContext>(&Resume), work));
    }

    /// <summary>仅供内部调用点捕获，返回值的函数身份不可对外暴露。未使用环境时直接调用原回调。</summary>
    /// <remarks>ValueTaskSource 自行处理调度标志。构建器只恢复逻辑环境，保留源投递时的
    /// Current，避免额外 Post。ContinueWith 使用默认调度器，取消回调保留取消方的调度器。</remarks>
    [Jazor(Op.Import, RuntimeOp.CaptureCallback)]
    public static unsafe object CaptureCallback(object callback, CallbackDispatch dispatch, ManagedLayout? awaiter = null,
        ValueTaskSourceOnCompletedFlags flags = ValueTaskSourceOnCompletedFlags.FlowExecutionContext)
    {
        var flow = (flags & ValueTaskSourceOnCompletedFlags.FlowExecutionContext) != 0;
        var caller = dispatch is CallbackDispatch.Caller or CallbackDispatch.Start || awaiter?.TaskSource != null;
        var schedule = dispatch == CallbackDispatch.Awaiter && !caller && !awaiter!.SkipContext;
        // 异步方法的同步前缀仍在调用者环境中执行。只有跨越实际挂起点时才应用流动抑制。
        var work = new ResumeContext(flow && (dispatch == CallbackDispatch.Start || !IsFlowSuppressed()) ? Execution : null,
            schedule ? Dispatcher : null, callback);
        if (caller) return JsRuntime.BindReceiver(JsRuntime.Function<ResumeContext>(&InvokeHere), work);
        if (dispatch == CallbackDispatch.Default)
            return JsRuntime.BindReceiver(JsRuntime.Function<ResumeContext>(&InvokeDefault), work);
        var resume = JsRuntime.BindReceiver(JsRuntime.Function<ResumeContext>(&Dispatch), work);
        if (work.Dispatcher != null) MetadataModule.Define(resume).PostsToContext = true;
        return resume;
    }

    private static object? InvokeHere(ResumeContext work, object? state, object? argument) =>
        Invoke(work.Execution, Dispatcher, work.Callback, state, argument);

    private static object? InvokeDefault(ResumeContext work, object? state, object? argument) =>
        Invoke(work.Execution, null, work.Callback, state, argument);

    private static void Dispatch(ResumeContext work, object? ignored)
    {
        if (work.Dispatcher is { } target) target.Post(Posted, work);
        else Resume(work, null);
    }

    private static void Posted(object? state)
    {
        // Post 的实现决定回调执行时的 Current。用户派生类可以像基类一样把工作交给默认队列。
        var work = AsWork(state);
        Invoke(work.Execution, Dispatcher, work.Callback, null, null);
    }

    [Snippet("__arg1")]
    private static extern ResumeContext AsWork(object? state);

    private static void Resume(ResumeContext work, object? ignored) =>
        Invoke(work.Execution, work.Dispatcher, work.Callback, null, null);
}
