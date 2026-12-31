namespace SharpJs.Web;

/// <summary>访问由 SharpJs.Threading.Wasm 宿主显式安装的共享数据区。</summary>
/// <remarks>线程入口、工作项和捕获的对象使用同一共享存储。页面负责调度，需同步等待的应用入口由 runMain 执行。</remarks>
[Realm]
public sealed class ThreadingRuntime
{
    private ThreadingRuntime() { }

    /// <summary>当前执行环境的线程宿主。没有安装时为 null，读取本身不会加载 WASM。</summary>
    public static extern ThreadingRuntime? Current
    {
        [Snippet("globalThis[Symbol.for('SharpJs.Threading.v2')] ?? null")]
        get;
    }

    /// <summary>共享 Int32Array 的同一视图。并发访问应通过 Interlocked、Volatile 或同一把锁。</summary>
    [Wire("words")]
    public extern int[] Words { get; }

    /// <summary>取得给定槽的锁令牌。同一槽在每个 Worker 内有唯一对象，在各 Worker 间引用同一把锁。</summary>
    [Wire("monitor")]
    public extern object Monitor(int slot);

    /// <summary>当前 Worker 收到协作取消请求。长时间计算应主动检查并退出。</summary>
    [Wire("cancellationRequested")]
    public extern bool IsCancellationRequested { get; }

    /// <summary>当前宿主是否允许同步等待。页面主事件循环只能轮询。</summary>
    [Wire("canBlock")]
    public extern bool CanBlock { get; }

    /// <summary>此执行环境是否为复用的线程池 Worker。</summary>
    [Wire("pooled")]
    public extern bool IsThreadPoolThread { get; }

    /// <summary>当前线程在这次运行时实例内的身份。主线程为 1。</summary>
    [Wire("id")]
    public extern int Id { get; }
}
