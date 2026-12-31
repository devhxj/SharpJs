using System.Threading.Tasks.Sources;
using SharpJs.BCL.Contracts;
using SharpJs.Web;

namespace SharpJs.BCL;

/// <summary>保存一次 ValueTask 构造时的令牌和闭合接口槽。源对象可复用，不能把令牌挂到源上。</summary>
internal sealed class ValueTaskSourceBinding(object instance, int token, string status, string register, string result,
    int flags, BoundaryProjection? projection) : IShapeObject
{
    public object Instance { get; } = instance;
    public int Token { get; } = token;
    public string Status { get; } = status;
    public string Register { get; } = register;
    public string Result { get; } = result;
    public int Flags { get; } = flags;
    public BoundaryProjection? Projection { get; } = projection;
}

internal static partial class TaskModule
{
    /// <summary>构造和复制均不访问源。只有真实挂起时才按本次等待的调度标志同步注册。</summary>
    [Jazor(Op.Import, "instance void System.Threading.Tasks.ValueTask<TResult>::.ctor(System.Threading.Tasks.Sources.IValueTaskSource<TResult>, int16)",
        Context = ImportContext.ValueTaskSource, DifferentialCase = GenericSourceCase)]
    [Jazor(Op.Import, "instance void System.Threading.Tasks.ValueTask::.ctor(System.Threading.Tasks.Sources.IValueTaskSource, int16)",
        Context = ImportContext.ValueTaskSource, DifferentialCase = VoidSourceCase)]
    public static object FromSource(object? source, int token, string status, string register, string result,
        BoundaryProjection? projection = null)
    {
        if (JsRuntime.IsNullish(source)) throw new ArgumentNullException("source");
        return BindSource(source!, token, status, register, result, (int)ValueTaskSourceOnCompletedFlags.UseSchedulingContext, projection);
    }

    private static unsafe object BindSource(object instance, int token, string status, string register, string result, int flags,
        BoundaryProjection? projection)
    {
        var binding = new ValueTaskSourceBinding(instance, token, status, register, result, flags, projection);
        var task = SourceAwaiter(JsRuntime.BindReceiver(JsRuntime.Function<ValueTaskSourceBinding>(&Subscribe), binding));
        MetadataModule.Define(task).TaskSource = binding;
        return task;
    }

    // 原生 await 在 IsCompleted 为假时才读取 $task。Promise 只负责通知，结果或异常
    // 交由恢复后的 GetResult 取一次，不能在通知回调里把结果当成 thenable 解析。
    [Snippet("Object.defineProperty({}, '$task', { get: __arg1 })")]
    private static extern object SourceAwaiter(object subscribe);

    private static unsafe object Subscribe(ValueTaskSourceBinding binding) =>
        JsRuntime.PromiseNew(JsRuntime.BindReceiver(JsRuntime.Function<ValueTaskSourceBinding>(&Listen), binding));

    private static void Listen(ValueTaskSourceBinding binding, object? resolve) =>
        RegisterSource(binding, resolve!, null, binding.Flags);

    // 只有接口槽是动态的。绑定字段由相同的 Shape 布局读写，令牌无须装箱。
    private static ValueTaskSourceStatus SourceStatus(ValueTaskSourceBinding binding) =>
        InvokeWithToken<ValueTaskSourceStatus>(binding.Instance, binding.Status, binding.Token);

    private static object? SourceResult(ValueTaskSourceBinding binding) =>
        InvokeWithToken<object?>(binding.Instance, binding.Result, binding.Token);

    [Snippet("__arg1[__arg2](__arg3)")]
    private static extern TResult InvokeWithToken<TResult>(object instance, string slot, int token);

    private static void RegisterSource(ValueTaskSourceBinding binding, object continuation, object? state, int flags) =>
        InvokeRegistration(binding.Instance, binding.Register, continuation, state, binding.Token, flags);

    [Snippet("__arg1[__arg2](__arg3, __arg4, __arg5, __arg6)")]
    private static extern void InvokeRegistration(object instance, string slot, object continuation, object? state, int token, int flags);

    private const string GenericSourceCase = "language:audit/boundary/ValueTaskSource.cs";
    private const string VoidSourceCase = "language:audit/boundary/VoidValueTaskSource.cs";

    private const string AwaiterCase = "language:audit/async/AwaiterFlow.cs";

    [Jazor(Op.Import, "instance void System.Runtime.CompilerServices.TaskAwaiter::OnCompleted(System.Action)", DifferentialCase = AwaiterCase)]
    [Jazor(Op.Import, "instance void System.Runtime.CompilerServices.TaskAwaiter<TResult>::OnCompleted(System.Action)", DifferentialCase = AwaiterCase)]
    [Jazor(Op.Import, "instance void System.Runtime.CompilerServices.ConfiguredTaskAwaitable/ConfiguredTaskAwaiter::OnCompleted(System.Action)", DifferentialCase = AwaiterCase)]
    [Jazor(Op.Import, "instance void System.Runtime.CompilerServices.ConfiguredTaskAwaitable`1/ConfiguredTaskAwaiter<TResult>::OnCompleted(System.Action)", DifferentialCase = AwaiterCase)]
    [Jazor(Op.Import, "instance void System.Runtime.CompilerServices.YieldAwaitable/YieldAwaiter::OnCompleted(System.Action)", DifferentialCase = AwaiterCase)]
    [Jazor(Op.Import, "instance void System.Runtime.CompilerServices.ValueTaskAwaiter::OnCompleted(System.Action)", DifferentialCase = VoidSourceCase)]
    [Jazor(Op.Import, "instance void System.Runtime.CompilerServices.ValueTaskAwaiter<TResult>::OnCompleted(System.Action)", DifferentialCase = GenericSourceCase)]
    [Jazor(Op.Import, "instance void System.Runtime.CompilerServices.ConfiguredValueTaskAwaitable/ConfiguredValueTaskAwaiter::OnCompleted(System.Action)", DifferentialCase = VoidSourceCase)]
    [Jazor(Op.Import, "instance void System.Runtime.CompilerServices.ConfiguredValueTaskAwaitable`1/ConfiguredValueTaskAwaiter<TResult>::OnCompleted(System.Action)", DifferentialCase = GenericSourceCase)]
    public static void OnCompleted(object? awaiter, object? continuation) =>
        RegisterContinuation(awaiter, continuation, ValueTaskSourceOnCompletedFlags.FlowExecutionContext);

    [Jazor(Op.Import, "instance void System.Runtime.CompilerServices.TaskAwaiter::UnsafeOnCompleted(System.Action)", DifferentialCase = AwaiterCase)]
    [Jazor(Op.Import, "instance void System.Runtime.CompilerServices.TaskAwaiter<TResult>::UnsafeOnCompleted(System.Action)", DifferentialCase = AwaiterCase)]
    [Jazor(Op.Import, "instance void System.Runtime.CompilerServices.ConfiguredTaskAwaitable/ConfiguredTaskAwaiter::UnsafeOnCompleted(System.Action)", DifferentialCase = AwaiterCase)]
    [Jazor(Op.Import, "instance void System.Runtime.CompilerServices.ConfiguredTaskAwaitable`1/ConfiguredTaskAwaiter<TResult>::UnsafeOnCompleted(System.Action)", DifferentialCase = AwaiterCase)]
    [Jazor(Op.Import, "instance void System.Runtime.CompilerServices.YieldAwaitable/YieldAwaiter::UnsafeOnCompleted(System.Action)", DifferentialCase = AwaiterCase)]
    [Jazor(Op.Import, "instance void System.Runtime.CompilerServices.ValueTaskAwaiter::UnsafeOnCompleted(System.Action)", DifferentialCase = VoidSourceCase)]
    [Jazor(Op.Import, "instance void System.Runtime.CompilerServices.ValueTaskAwaiter<TResult>::UnsafeOnCompleted(System.Action)", DifferentialCase = GenericSourceCase)]
    [Jazor(Op.Import, "instance void System.Runtime.CompilerServices.ConfiguredValueTaskAwaitable/ConfiguredValueTaskAwaiter::UnsafeOnCompleted(System.Action)", DifferentialCase = VoidSourceCase)]
    [Jazor(Op.Import, "instance void System.Runtime.CompilerServices.ConfiguredValueTaskAwaitable`1/ConfiguredValueTaskAwaiter<TResult>::UnsafeOnCompleted(System.Action)", DifferentialCase = GenericSourceCase)]
    public static void UnsafeOnCompleted(object? awaiter, object? continuation) =>
        RegisterContinuation(awaiter, continuation, ValueTaskSourceOnCompletedFlags.None);

    // 显式注册不查询状态，也不消费结果。源能观察到原委托作为 state，且调度和执行上下文标志相互独立。
    private static unsafe void RegisterContinuation(object? awaiter, object? continuation, ValueTaskSourceOnCompletedFlags flags)
    {
        var aw = RuntimeModule.EnsureNotNull(RuntimeModule.Deref(awaiter));
        var layout = MetadataModule.Read(aw);
        if (layout.TaskSource is { } source)
        {
            RegisterSource(source, JsRuntime.Function(&InvokeContinuation), continuation, source.Flags | (int)flags);
            return;
        }
        if (JsRuntime.IsNullish(continuation)) throw new ArgumentNullException("continuation");
        var resume = ContextModule.CaptureCallback(JsRuntime.BindReceiver(JsRuntime.Function(&InvokeContinuation), continuation),
            CallbackDispatch.Awaiter, layout, flags);
        if (JsRuntime.StrictEquals(aw, _yield)) JsRuntime.QueueMicrotask(resume);
        else JsRuntime.PromiseThen(AwaiterPromise(aw), resume, resume);
    }

    private static void InvokeContinuation(object? action) => JsRuntime.Apply0(action, null);

    /// <summary>AsTask 和 Preserve 把一次消费的结果存入普通任务。已完成的源无需注册回调。</summary>
    private static unsafe object PreserveSource(ValueTaskSourceBinding binding)
    {
        var status = SourceStatus(binding);
        var task = CreateTask();
        if (status == ValueTaskSourceStatus.Pending)
            RegisterSource(binding, JsRuntime.BindReceiver(JsRuntime.Function<ValueTaskSourceBinding>(&ResumeSource), binding), task,
                (int)ValueTaskSourceOnCompletedFlags.None);
        else
            CompleteSource(task, binding, status);
        return task;
    }

    private static void ResumeSource(ValueTaskSourceBinding binding, object? task) =>
        CompleteSource(task, binding, SourceStatus(binding));

    private static void CompleteSource(object? task, ValueTaskSourceBinding binding, ValueTaskSourceStatus status)
    {
        try { CompleteTask(task, SourceResult(binding), binding.Projection); }
        catch (System.Exception error)
        {
            // 源声明的状态决定 Faulted 或 Canceled，即使两者抛出同一类型的异常。
            FailTask(task, error, status == ValueTaskSourceStatus.Canceled);
        }
    }
}
