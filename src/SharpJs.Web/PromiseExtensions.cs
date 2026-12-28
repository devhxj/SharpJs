using System.Runtime.CompilerServices;

namespace SharpJs.Web;

/// <summary>将 WebIDL 的原生 Promise 交给现有 Task 等待协议，拒绝原因由等待点传播。</summary>
public static partial class Global
{
    [ESInline("__arg1")]
    private static extern Task AsTask(PromiseResult promise);

    [ESInline("__arg1")]
    private static extern Task<T> AsTask<T>(PromiseResult<T> promise);

    /// <summary>等待不产生结果的 Promise。</summary>
    public static TaskAwaiter GetAwaiter(this PromiseResult promise) => AsTask(promise).GetAwaiter();

    /// <summary>等待 Promise 并读取它的结果。</summary>
    public static TaskAwaiter<T> GetAwaiter<T>(this PromiseResult<T> promise) => AsTask(promise).GetAwaiter();
}

/// <summary>为 await foreach 保存独立的异步游标。提前离开循环时等待原生 return 完成。</summary>
[ESHost]
public sealed class AsyncIterator<T>
{
    private AsyncIterator() { }

    /// <summary>最近一次成功取得的元素。</summary>
    public extern T Current { [ESInline("__arg1.value")] get; }

    /// <summary>等待下一项。遍历自然结束后不再调用 return。</summary>
    [ESInline("__arg1.iterator.next().then(item => (__arg1.value = item.value, __arg1.done = item.done, !item.done))")]
    public extern Task<bool> MoveNextAsync();

    /// <summary>释放仍未遍历完的流或目录迭代器。</summary>
    [ESInline("__arg1.done ? Promise.resolve() : Promise.resolve(__arg1.iterator.return?.())")]
    public extern Task DisposeAsync();
}
