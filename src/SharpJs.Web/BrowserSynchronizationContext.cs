using System.Threading;

namespace SharpJs;

/// <summary>在当前浏览器事件循环异步投递回调。主页面与各个 Worker 分别安装各自的上下文。</summary>
/// <remarks>继承的同步 Send 直接调用回调。Post 使用 SharpJs 对 SynchronizationContext.Post 的
/// 微任务映射，不负责 UI 帧、渲染合并或跨 Worker 通信。</remarks>
public sealed class BrowserSynchronizationContext : SynchronizationContext
{
    /// <summary>返回使用同一事件循环的新上下文。</summary>
    public override SynchronizationContext CreateCopy() => new BrowserSynchronizationContext();

    /// <summary>在回调的同步执行期间安装当前实例，即使回调抛出异常也恢复原上下文。</summary>
    public override void Post(SendOrPostCallback d, object? state)
    {
        ArgumentNullException.ThrowIfNull(d);
        base.Post(_ =>
        {
            var previous = Current;
            SetSynchronizationContext(this);
            try { d(state); }
            finally { SetSynchronizationContext(previous); }
        }, null);
    }
}
