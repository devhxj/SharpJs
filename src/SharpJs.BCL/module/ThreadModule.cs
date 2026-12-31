using System.Threading;
using SharpJs.BCL.Contracts;
using SharpJs.Web;

namespace SharpJs.BCL;

/// <summary>Thread 的本地状态。未启动时只保留委托和已分配的身份，Start 成功后才持有 Worker 句柄。</summary>
internal sealed class ThreadBinding(int id) : IShapeObject
{
    public int Id { get; } = id;
    public object? Prepared { get; set; }
    public object? Entry { get; set; }
    public object? Handle { get; set; }
    public bool Parameterized { get; set; }
}

/// <summary>在已安装的线程宿主上调度独立 ESM 入口。普通 Task 调度与此模块无关。</summary>
[Jazor(Op.Allowed, "System.Threading.Thread")]
[Chunk("bcl/ThreadModule.js")]
internal static class ThreadModule
{
    internal const string Probe = "threading:Probe.cs";
    private static ThreadBinding? _current;

    private static ThreadBinding Bind(int id)
    {
        var thread = new ThreadBinding(id);
        MetadataModule.Define(thread).TypeName = "System.Threading.Thread";
        return thread;
    }

    [Jazor(Op.Import, "System.Threading.Thread System.Threading.Thread::get_CurrentThread()", DifferentialCase = Probe)]
    public static ThreadBinding Current() => _current ??= Bind(ThreadingRuntime.Current?.Id ?? 1);

    [Jazor(Op.Import, "instance int32 System.Threading.Thread::get_ManagedThreadId()", DifferentialCase = Probe)]
    public static int ManagedThreadId(ThreadBinding thread) => thread.Id;

    [Jazor(Op.Import, "int32 System.Environment::get_CurrentManagedThreadId()", DifferentialCase = Probe)]
    public static int CurrentManagedThreadId() => Current().Id;

    [Jazor(Op.Import, "instance void System.Threading.Thread::.ctor(System.Threading.ThreadStart)", DifferentialCase = Probe)]
    public static ThreadBinding Create(object? start) => Prepare(start, false);

    [Jazor(Op.Import, "instance void System.Threading.Thread::.ctor(System.Threading.ParameterizedThreadStart)", DifferentialCase = Probe)]
    public static ThreadBinding CreateParameterized(object? start) => Prepare(start, true);

    private static ThreadBinding Prepare(object? start, bool parameterized)
    {
        if (start == null) throw new ArgumentNullException("start");
        var host = ThreadingRuntime.Current ?? throw new NotSupportedException("Install SharpJs.Threading.Wasm before creating a Thread.");
        var prepared = JsRuntime.PrepareThread(host);
        var thread = Bind(JsRuntime.GetInt32(prepared, "id"));
        thread.Prepared = prepared;
        thread.Entry = start;
        thread.Parameterized = parameterized;
        return thread;
    }

    [Jazor(Op.Import, "instance void System.Threading.Thread::Start()", DifferentialCase = Probe)]
    public static void Start(ThreadBinding thread) => Launch(thread, null);

    [Jazor(Op.Import, "instance void System.Threading.Thread::Start(object)", DifferentialCase = Probe)]
    public static void StartWithState(ThreadBinding thread, object? state)
    {
        if (!thread.Parameterized) throw new InvalidOperationException("This thread has no state parameter.");
        // 字符串保持原值。结构化克隆会丢失装箱身份和托管原型，不能把副本伪装成共享的 CLR 引用。
        if (state != null && !JsRuntime.Equal(JsRuntime.TypeOf(state), "string"))
            throw new NotSupportedException("Thread state must be a string or null. Use shared slots for mutable data.");
        Launch(thread, state);
    }

    private static void Launch(ThreadBinding thread, object? state)
    {
        if (thread.Prepared == null) throw new ThreadStateException();
        var entry = DelegateModule.StaticEntry(thread.Entry);
        if (entry == null || !JsRuntime.AcceptsThreadEntry(thread.Prepared, entry))
            throw new NotSupportedException("A Thread requires a single static module export loaded by the installed runtime.");
        thread.Handle = JsRuntime.StartThread(thread.Prepared, entry, state);
        thread.Prepared = null;
        thread.Entry = null;
    }

    [Jazor(Op.Import, "instance bool System.Threading.Thread::get_IsAlive()", DifferentialCase = Probe)]
    public static bool IsAlive(ThreadBinding thread) =>
        thread == _current || thread.Handle != null && !JsRuntime.JoinThread(thread.Handle, 0);

    [Jazor(Op.Import, "instance void System.Threading.Thread::Join()", DifferentialCase = Probe)]
    public static void Join(ThreadBinding thread) => JoinTimeout(thread, -1);

    [Jazor(Op.Import, "instance bool System.Threading.Thread::Join(System.TimeSpan)", DifferentialCase = Probe)]
    public static bool JoinInterval(ThreadBinding thread, TimeSpan timeout) => JoinTimeout(thread, Milliseconds(timeout));

    internal static int Milliseconds(TimeSpan timeout)
    {
        var ms = timeout.Ticks / TimeSpan.TicksPerMillisecond;
        if (ms < -1 || ms > int.MaxValue) throw new ArgumentOutOfRangeException("timeout");
        return (int)ms;
    }

    [Jazor(Op.Import, "instance bool System.Threading.Thread::Join(int32)", DifferentialCase = Probe)]
    public static bool JoinTimeout(ThreadBinding thread, int millisecondsTimeout)
    {
        if (millisecondsTimeout < -1) throw new ArgumentOutOfRangeException("millisecondsTimeout");
        if (thread == _current) throw new NotSupportedException("A Worker cannot join itself.");
        var handle = thread.Handle ?? throw new ThreadStateException();
        // 已完成的句柄由调用方保留，卸载宿主后仍允许重复 Join 和查询 IsAlive。
        if (millisecondsTimeout == 0 || ThreadingRuntime.Current?.CanBlock == true)
            return JsRuntime.JoinThread(handle, millisecondsTimeout);
        if (JsRuntime.JoinThread(handle, 0)) return true;
        throw new NotSupportedException("Thread.Join cannot block the main event loop.");
    }
}
