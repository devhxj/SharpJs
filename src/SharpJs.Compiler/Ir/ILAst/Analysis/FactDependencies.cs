namespace SharpJs.Compiler.Ir.ILAst;

/// <summary>收集“所有依赖都成立”才能传递的事实。调用结果沿调用图反向传播，参数表示沿调用图正向传播。</summary>
/// <remarks>同一个结论登记一次，依赖按身份去重。未知输入与没有独立依据的循环不能自行建立证明。</remarks>
internal sealed class FactDependencies<T> where T : notnull
{
    private readonly Dictionary<T, int> pending = [];
    private readonly Dictionary<T, List<T>> users = [];
    private readonly Queue<T> ready = [];

    internal void Add(T key, HashSet<T> requirements)
    {
        if (requirements.Count == 0)
        {
            ready.Enqueue(key);
            return;
        }
        pending.Add(key, requirements.Count);
        foreach (var dependency in requirements)
        {
            if (!users.TryGetValue(dependency, out var targets)) users[dependency] = targets = [];
            targets.Add(key);
        }
    }

    /// <summary>每条边至多处理一次。使用队列避免长转发链递归，不依赖方法或调用点的登记顺序。</summary>
    internal HashSet<T> Resolve()
    {
        var proven = new HashSet<T>();
        while (ready.TryDequeue(out var dependency))
            if (proven.Add(dependency) && users.TryGetValue(dependency, out var targets))
                foreach (var target in targets)
                    if (--pending[target] == 0) ready.Enqueue(target);
        return proven;
    }
}
