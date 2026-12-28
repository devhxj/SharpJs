using System.Collections.Immutable;
using SharpJs.Compiler.Bindings;

namespace SharpJs.Compiler.Modules;

/// <summary>一次编译中由声明或共享类型引入的依赖路径。用户入口不在此集合中。</summary>
public sealed record GeneratedModules
{
    internal static GeneratedModules Defaults { get; } = new(WhiteList.RuntimePath, []);
    internal GeneratedModules(string runtime, IEnumerable<string> dependencies)
    {
        Runtime = runtime;
        Paths = dependencies.ToImmutableSortedSet(StringComparer.Ordinal);
    }

    /// <summary>运行时声明的位置。只有存在实际引用时才输出。</summary>
    public string Runtime { get; }
    /// <summary>依赖模块的规范化相对路径，按序号排列。</summary>
    public ImmutableSortedSet<string> Paths { get; }
    public bool Contains(string path) => Paths.Contains(path);
    public bool Equals(GeneratedModules? other) => other != null && Runtime == other.Runtime && Paths.SetEquals(other.Paths);
    public override int GetHashCode() => HashCode.Combine(Runtime, Paths.Count);
}
