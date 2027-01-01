using System.Threading;
using SharpJs.BCL.Contracts;
using SharpJs.Web;

namespace SharpJs.BCL;

/// <summary>启动线程与 Worker 共享的可变属性。宿主句柄和委托只保存在创建方。</summary>
internal sealed class ThreadProperties : IShapeObject
{
    public string? Name { get; set; }
    public bool Background { get; set; }
}

/// <summary>Thread 的本地状态。未启动时只保留委托和已分配的身份，Start 成功后才持有 Worker 句柄。</summary>
internal sealed class ThreadBinding(int id) : IShapeObject
{
    public int Id { get; } = id;
    public object? Prepared { get; set; }
    public object? Entry { get; set; }
    public object? Handle { get; set; }
    public bool Parameterized { get; set; }
    public bool Pooled { get; set; }
    public ThreadProperties Properties { get; set; } = null!;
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
        var thread = new ThreadBinding(id) { Properties = new ThreadProperties { Name = null, Background = false } };
        MetadataModule.Define(thread).TypeName = "System.Threading.Thread";
        return thread;
    }

    [Jazor(Op.Import, "System.Threading.Thread System.Threading.Thread::get_CurrentThread()", DifferentialCase = Probe)]
    public static ThreadBinding Current()
    {
        if (_current != null) return _current;
        var host = ThreadingRuntime.Current;
        var current = Bind(host?.Id ?? 1);
        current.Pooled = host?.IsThreadPoolThread ?? false;
        current.Properties.Background = current.Pooled;
        return _current = current;
    }

    [Jazor(Op.Import, "instance int32 System.Threading.Thread::get_ManagedThreadId()", DifferentialCase = Probe)]
    public static int ManagedThreadId(ThreadBinding thread) => thread.Id;

    [Jazor(Op.Import, "instance bool System.Threading.Thread::get_IsThreadPoolThread()", DifferentialCase = WorkerModule.Probe)]
    public static bool IsThreadPoolThread(ThreadBinding thread) => thread.Pooled;

    // 线程宿主传输的是按工作项复制的键值对，AsyncLocal 的键始终为对象。字符串键只在入口交接使用，
    // 在建立逻辑上下文前取走，避免 ThreadPool 或后续启动的线程继承调用者的线程身份。
    internal const string PropertiesKey = "System.Threading.Thread";

    [Snippet("__arg1")]
    private static extern ThreadProperties AsProperties(object? value);

    internal static void EnterWorker(Map<object, object?>? entries)
    {
        var thread = Current();
        if (entries != null && entries.Has(PropertiesKey))
        {
            thread.Properties = AsProperties(entries[PropertiesKey]);
            entries.Delete(PropertiesKey);
        }
        else if (thread.Pooled)
            thread.Properties = new ThreadProperties { Name = null, Background = true };
    }

    [Jazor(Op.Import, "instance string System.Threading.Thread::get_Name()", DifferentialCase = "threading:EventProbe.cs")]
    public static string? Name(ThreadBinding thread) => thread.Properties.Name;

    [Jazor(Op.Import, "instance void System.Threading.Thread::set_Name(string)", DifferentialCase = "threading:EventProbe.cs")]
    public static void SetName(ThreadBinding thread, string? name) => thread.Properties.Name = name;

    // 浏览器决定页面和 Worker 的生存期。前后台标志不会延长页面寿命。
    [Jazor(Op.Import, "instance bool System.Threading.Thread::get_IsBackground()", DifferentialCase = "Scheduling.Background")]
    public static bool IsBackground(ThreadBinding thread)
    {
        if (thread.Handle != null && !IsAlive(thread)) throw new ThreadStateException();
        return thread.Properties.Background;
    }

    [Jazor(Op.Import, "instance void System.Threading.Thread::set_IsBackground(bool)", DifferentialCase = "Scheduling.Background")]
    public static void SetBackground(ThreadBinding thread, bool value)
    {
        if (thread.Handle != null && !IsAlive(thread)) throw new ThreadStateException();
        thread.Properties.Background = value;
    }

    // SpinWait 的单位是迭代，不能用毫秒定时器替代。支持 pause 的引擎可在短暂等待时提示处理器。
    [Snippet("globalThis.Atomics?.pause?.()")]
    private static extern void Pause();

    [Jazor(Op.Import, "void System.Threading.Thread::SpinWait(int32)", DifferentialCase = "Scheduling.Counters")]
    public static void SpinWait(int iterations)
    {
        for (int i = 0; i < iterations; i++) Pause();
    }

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
    public static void Start(ThreadBinding thread) => Launch(thread, null, true);

    [Jazor(Op.Import, "instance void System.Threading.Thread::Start(object)", DifferentialCase = Probe)]
    public static void StartWithState(ThreadBinding thread, object? state)
    {
        if (!thread.Parameterized) throw new InvalidOperationException("This thread has no state parameter.");
        Launch(thread, state, true);
    }

    [Jazor(Op.Import, "instance void System.Threading.Thread::UnsafeStart()", DifferentialCase = "threading:EventProbe.cs")]
    public static void UnsafeStart(ThreadBinding thread) => Launch(thread, null, false);

    [Jazor(Op.Import, "instance void System.Threading.Thread::UnsafeStart(object)", DifferentialCase = "threading:EventProbe.cs")]
    public static void UnsafeStartWithState(ThreadBinding thread, object? state)
    {
        if (!thread.Parameterized) throw new InvalidOperationException("This thread has no state parameter.");
        Launch(thread, state, false);
    }

    private static void Launch(ThreadBinding thread, object? state, bool flow)
    {
        if (thread.Prepared == null) throw new ThreadStateException();
        thread.Handle = WorkerModule.Dispatch(thread.Prepared, thread.Entry, state, flow, false, thread.Properties);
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
