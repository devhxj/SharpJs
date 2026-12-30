using System.Collections.Immutable;

namespace SharpJs.Compiler.Modules;

/// <summary>一次编译中由声明或共享类型引入的依赖路径。用户入口不在此集合中。</summary>
public sealed record GeneratedModules
{
    internal static GeneratedModules Empty { get; } = new([]);
    internal GeneratedModules(IEnumerable<string> dependencies) =>
        Paths = dependencies.ToImmutableSortedSet(ModuleOutputPath.Comparer);

    /// <summary>依赖模块的规范化相对路径，与输出目录使用同一比较规则。</summary>
    public ImmutableSortedSet<string> Paths { get; }
    public bool Contains(string path) => Paths.Contains(path);
    public bool Equals(GeneratedModules? other) => other != null && Paths.SetEquals(other.Paths);
    public override int GetHashCode() => Paths.Count;
}
