namespace SharpJs.Compiler.Metadata;

internal enum StateMachineKind { Async, Iterator, AsyncIterator }

/// <summary>从返回类型识别任务和迭代协议，供状态机恢复、JS 包装和声明生成共用。</summary>
/// <remarks>
/// 返回类型只决定候选协议。能否恢复仍取决于方法体和状态机的验证结果。
/// IEnumerable 每次枚举都需要新的参数环境，IEnumerator 自身就是有状态的游标。
/// 判断时只看最外层定义，避免把 IEnumerator&lt;IEnumerable&lt;T&gt;&gt; 当成可重复枚举的对象。
/// </remarks>
internal readonly record struct SuspensionShape(StateMachineKind? Kind, bool Reusable = false, bool IsTask = false)
{
    /// <summary>任务工厂和异步入口共用同一闭合身份。非泛型 Task 已由运行时登记，ValueTask 为值类型。</summary>
    internal static string? TaskTag(TypeInfo type) =>
        type.Args.Length == 1 && Classify(type).IsTask ? TypeFacts.RuntimeTypeTag(type) : null;

    internal static SuspensionShape Classify(TypeInfo type)
    {
        if (type.IsNamed && !FrameworkAssembly.IsFrameworkScope(type)) return default;
        var definition = type.DefinitionName;
        // Public callers may construct a signature without a metadata handle.
        // Normalize only a complete, single-argument instantiation at this boundary.
        if (!type.IsNamed && type.Args.Length == 1 && definition.EndsWith('>') &&
            definition.IndexOf('<') is > 0 and var start)
            definition = definition[..start] + "`1";
        // 只有 Task 是引用类型，Span 的地址适配与运行时任务标签不能套用到 ValueTask。
        if (definition == typeof(Task).FullName && type.Args.IsEmpty ||
            definition == typeof(Task<>).FullName && type.Args.Length == 1)
            return new(StateMachineKind.Async, IsTask: true);
        if (definition == typeof(ValueTask).FullName && type.Args.IsEmpty ||
            definition == typeof(ValueTask<>).FullName && type.Args.Length == 1)
            return new(StateMachineKind.Async);
        if (definition == typeof(System.Collections.IEnumerable).FullName || definition == typeof(IEnumerable<>).FullName)
            return new(StateMachineKind.Iterator, Reusable: true);
        if (definition == typeof(System.Collections.IEnumerator).FullName || definition == typeof(IEnumerator<>).FullName)
            return new(StateMachineKind.Iterator);
        if (definition == typeof(IAsyncEnumerable<>).FullName) return new(StateMachineKind.AsyncIterator, Reusable: true);
        return definition == typeof(IAsyncEnumerator<>).FullName ? new(StateMachineKind.AsyncIterator) : default;
    }
}
