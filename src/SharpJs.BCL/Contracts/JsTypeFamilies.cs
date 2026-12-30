namespace SharpJs.BCL.Contracts;

/// <summary>公开重载的 JS 参数分类。类型别名不注册可调用成员，也不替换传值所需的实际载体。</summary>
/// <remarks>框架别名须通过框架身份检查。独立组件还要逐项匹配声明程序集和公钥标记。</remarks>
internal static partial class JsTypeFamilies
{
    internal readonly record struct Alias(string Name, string? Assembly = null, byte[]? PublicKeyToken = null);

    internal static readonly IReadOnlyDictionary<string, Alias> Types = Build();

    private static IReadOnlyDictionary<string, Alias> Build()
    {
        var types = new Dictionary<string, Alias>(StringComparer.Ordinal);
        AddAliases(types);
        // 同一宿主协议的其他 .NET 入口沿用上游类型的映射。原生指针按 SharpJs 的 64 位协议传值。
        Share(typeof(IDictionary<,>), typeof(IReadOnlyDictionary<,>));
        Share(typeof(ISet<>), typeof(IReadOnlySet<>));
        Share(typeof(WeakReference), typeof(WeakReference<>));
        Share(typeof(ValueTask), typeof(ValueTask<>));
        Share(typeof(ReadOnlySpan<>), typeof(Span<>));
        Share(typeof(long), typeof(nint), typeof(nuint));
        return types.AsReadOnly();

        void Share(Type original, params ReadOnlySpan<Type> equivalents)
        {
            var alias = types[original.FullName!];
            foreach (var type in equivalents) types.Add(type.FullName!, alias);
        }
    }
}
