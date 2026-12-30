namespace SharpJs.Compiler.Bindings;

/// <summary>编译器和分析器按基类至派生类的顺序登记值对象属性。展开项没有自己的 JS 键。</summary>
internal sealed class ShapeContract
{
    private readonly HashSet<string> properties = new(StringComparer.Ordinal);
    private readonly HashSet<string> keys = new(StringComparer.Ordinal);

    internal string? Add(string name, string key, bool spread)
    {
        if (!properties.Add(name)) return $"属性 {name} 隐藏了已有属性";
        if (spread) return null;
        if (string.IsNullOrWhiteSpace(key) || !keys.Add(key)) return $"属性 {name} 的键 {key} 为空或重复";
        return null;
    }
}
