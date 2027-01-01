using System.Collections.Immutable;
using SharpJs.Compiler.Dispatching;
using SharpJs.Compiler.Ir;
using SharpJs.Compiler.Metadata;
using SharpJs.Compiler.Reachability;

namespace SharpJs.Compiler.Bindings;

/// <summary>默认值工厂的一项实参，指定子值的闭合类型或协议常量。</summary>
internal readonly record struct DefaultArgument(TypeInfo? Type = null, object? Constant = null);

/// <summary>按声明确定默认值工厂和参数顺序。可达性、显式 initobj、隐式字段初始化共用相同的构造规则。</summary>
/// <remarks>元组逐项初始化，内联数组只构造一次元素，运行时工厂由声明指定实参。
/// 普通引用和 Nullable 的默认值为 null，不能递归初始化它们的泛型实参。</remarks>
internal readonly record struct DefaultValuePlan(ImmutableArray<DefaultArgument> Arguments,
    BindingEntry? Factory = null, RuntimeOp? Operation = null, MethodDispatch.Owner? Layout = null, string? Error = null)
{
    /// <summary>需要调用自举方法、运行时操作或创建托管实例的默认值只能在依赖就绪后构造。</summary>
    internal bool RequiresConstruction => Factory != null || Operation != null || Layout != null;

    internal static DefaultValuePlan Resolve(AssemblySet set, TypeNameFormatter formatter, BindingTable bindings, TypeInfo type)
    {
        if (bindings.TryGetDefaultValue(set, type, out var factory))
        {
            if (!type.Args.IsEmpty && factory.DefaultValueFor == type.DefinitionName)
                return new([.. type.Args.Select(static item => new DefaultArgument(item))], Factory: factory);
            return new([], Factory: factory);
        }
        // 已接管的值类型游标没有可实例化的 CLR 布局。通过实际 IEnumerator<T>
        // 契约取 Current 类型，字典枚举器返回的可能是键、值或键值对。
        if (BindingTable.IsCollectionCursor(type.DefinitionName) && type.Owner is { } source &&
            TypeFacts.TryResolve(set, source, type, out var image, out var cursor) && FrameworkAssembly.IsFramework(image) &&
            TypeFacts.IsValueTypeDefinition(set, image, cursor, formatter))
        {
            var elements = TypeFacts.AssignableTypes(set, image, cursor, formatter, type.Args, interfacesOnly: true)
                .Where(t => t.Args.Length == 1 && FrameworkTypeInfo.IsCoreIdentity(set, image, t, typeof(IEnumerator<>).FullName!))
                .Select(t => t.Args[0]).ToArray();
            return elements is [var current] ? new([new(current)], Operation: RuntimeOp.CollectionDefault)
                : new([], Error: $"无法确认集合枚举器的元素类型：{type.Display}。");
        }
        if (FrameworkTypeInfo.IsValueTuple(type))
        {
            var arguments = ImmutableArray.CreateBuilder<DefaultArgument>(2 + type.Args.Length);
            arguments.Add(new(Constant: TypeFacts.RuntimeTypeTag(type)));
            arguments.Add(new(Constant: TypeFacts.TupleLayoutMask(set, type, formatter)));
            foreach (var item in type.Args) arguments.Add(new(item));
            return new(arguments.MoveToImmutable(), Operation: RuntimeOp.TupleCreate);
        }
        if (TryGetRuntime(set, type, out var runtime))
        {
            var index = runtime.ArgumentIndex;
            if (index < 0) return new([], Operation: runtime.Operation);
            return index < type.Args.Length ? new([new(type.Args[index])], Operation: runtime.Operation)
                : new([], Error: $"默认值工厂缺少类型参数：{type.Display}。");
        }
        if (TypeFacts.InlineArrayLayout(set, type, formatter) is { } layout)
        {
            if (layout.Element is not { } element) return new([], Error: $"无法读取内联数组元素类型：{type.Display}。");
            return new([new(Constant: layout.Length), new(element),
                new(Constant: TypeFacts.NeedsValueCopy(set, element, formatter))], Operation: RuntimeOp.InlineArrayCreate);
        }
        // 默认分配不运行用户的无参 .ctor。能构造布局的类型需要类声明，即使唯一的使用点是嵌套字段。
        if (type.Owner is { } owner && TypeFacts.NeedsValueCopy(set, type, formatter) &&
            TypeFacts.TryResolve(set, owner, type, out var assembly, out var definition))
        {
            var inst = new Instantiation(type.Args, []);
            if (!FrameworkAssembly.IsFramework(assembly) ||
                FrameworkBodies.TryDescribeLayout(set, bindings, assembly, definition, inst, formatter, out _))
                return new([], Layout: new(assembly, definition, inst));
        }
        return new([]);
    }

    internal static bool TryGetRuntime(AssemblySet set, TypeInfo type, out RuntimeDefault runtime) =>
        WhiteList.Bcl.Defaults.TryGetValue(type.DefinitionName, out runtime) && FrameworkAssembly.IsFramework(set, type);
}
