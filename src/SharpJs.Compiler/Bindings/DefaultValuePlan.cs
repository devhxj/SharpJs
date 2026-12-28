using System.Collections.Immutable;
using SharpJs.Compiler.Metadata;

namespace SharpJs.Compiler.Bindings;

/// <summary>确定构造闭合默认值时真正需要初始化的子值。扫描器展开依赖，栈验证器按同一顺序生成操作数。</summary>
/// <remarks>元组逐项初始化，内联数组只构造一次元素，运行时工厂由声明指定实参。
/// 普通引用和 Nullable 的默认值为 null，不能递归初始化它们的泛型实参。</remarks>
internal readonly record struct DefaultValuePlan(ImmutableArray<TypeInfo> Inputs,
    BindingEntry? Factory = null, bool IsTuple = false, RuntimeDefault? Runtime = null, int? InlineArrayLength = null)
{
    internal static DefaultValuePlan Resolve(AssemblySet set, TypeNameFormatter formatter, BindingTable bindings, TypeInfo type)
    {
        if (bindings.TryGetDefaultValue(set, type, out var factory)) return new([], Factory: factory);
        if (FrameworkTypeInfo.IsValueTuple(type)) return new(type.Args, IsTuple: true);
        if (TryGetRuntime(set, type, out var runtime))
        {
            var index = runtime.ArgumentIndex;
            return new((uint)index < (uint)type.Args.Length ? [type.Args[index]] : [], Runtime: runtime);
        }
        if (TypeFacts.InlineArrayLayout(set, type, formatter) is { } layout)
            return new(layout.Element is { } element ? [element] : [], InlineArrayLength: layout.Length);
        return new([]);
    }

    internal static bool TryGetRuntime(AssemblySet set, TypeInfo type, out RuntimeDefault runtime) =>
        WhiteList.Runtime.Defaults.TryGetValue(type.DefinitionName, out runtime) && FrameworkAssembly.IsFramework(set, type);
}
